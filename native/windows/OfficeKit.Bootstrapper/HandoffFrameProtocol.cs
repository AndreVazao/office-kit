using System.Buffers.Binary;
using System.Text;
using System.Text.Json;

internal sealed record HandoffRequest(
    int SchemaVersion,
    string Operation,
    string Nonce,
    long Sequence,
    Guid InstallationId,
    string Edition,
    string PackageFamilyName);

internal static class HandoffFrameProtocol
{
    internal const int MaximumPayloadBytes = 16 * 1024;
    private static readonly UTF8Encoding StrictUtf8 = new(false, true);
    private static readonly HashSet<string> RequiredProperties = new(StringComparer.Ordinal)
    {
        "schemaVersion", "operation", "nonce", "sequence",
        "installationId", "edition", "packageFamilyName"
    };

    internal static HandoffRequest Decode(
        ReadOnlySpan<byte> frame,
        Guid expectedInstallationId,
        string expectedEdition,
        string expectedPackageFamilyName)
    {
        if (frame.Length < sizeof(uint) + 1)
            throw new InvalidDataException("handoff_frame_truncated");

        var payloadLength = BinaryPrimitives.ReadUInt32LittleEndian(frame[..sizeof(uint)]);
        if (payloadLength == 0 || payloadLength > MaximumPayloadBytes)
            throw new InvalidDataException("handoff_frame_length_invalid");
        if (frame.Length != sizeof(uint) + payloadLength)
            throw new InvalidDataException("handoff_frame_length_mismatch");

        string json;
        try
        {
            json = StrictUtf8.GetString(frame[sizeof(uint)..]);
        }
        catch (DecoderFallbackException)
        {
            throw new InvalidDataException("handoff_frame_utf8_invalid");
        }

        using var document = JsonDocument.Parse(json, new JsonDocumentOptions
        {
            AllowTrailingCommas = false,
            CommentHandling = JsonCommentHandling.Disallow,
            MaxDepth = 4
        });

        var root = document.RootElement;
        if (root.ValueKind != JsonValueKind.Object)
            throw new InvalidDataException("handoff_payload_not_object");

        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var property in root.EnumerateObject())
        {
            if (!RequiredProperties.Contains(property.Name))
                throw new InvalidDataException("handoff_property_unknown");
            if (!seen.Add(property.Name))
                throw new InvalidDataException("handoff_property_duplicate");
        }
        if (!seen.SetEquals(RequiredProperties))
            throw new InvalidDataException("handoff_property_missing");

        var schemaVersion = ReadInt32(root, "schemaVersion");
        var operation = ReadString(root, "operation", 32);
        var nonce = ReadString(root, "nonce", 64);
        var sequence = ReadInt64(root, "sequence");
        var installationText = ReadString(root, "installationId", 36);
        var edition = ReadString(root, "edition", 16);
        var packageFamilyName = ReadString(root, "packageFamilyName", 256);

        if (schemaVersion != 1)
            throw new InvalidDataException("handoff_schema_unsupported");
        if (!string.Equals(operation, "start_host", StringComparison.Ordinal))
            throw new InvalidDataException("handoff_operation_not_allowed");
        if (nonce.Length != 64 || nonce.Any(c => !Uri.IsHexDigit(c)))
            throw new InvalidDataException("handoff_nonce_invalid");
        if (sequence != 0)
            throw new InvalidDataException("handoff_initial_sequence_invalid");
        if (!Guid.TryParseExact(installationText, "D", out var installationId))
            throw new InvalidDataException("handoff_installation_id_invalid");
        if (edition is not ("universal" or "dgmat" or "vst"))
            throw new InvalidDataException("handoff_edition_invalid");
        if (installationId != expectedInstallationId ||
            !string.Equals(edition, expectedEdition, StringComparison.Ordinal) ||
            !string.Equals(packageFamilyName, expectedPackageFamilyName, StringComparison.Ordinal))
            throw new InvalidDataException("handoff_context_mismatch");

        return new HandoffRequest(schemaVersion, operation, nonce, sequence,
            installationId, edition, packageFamilyName);
    }

    internal static int RunSelfTest()
    {
        var installationId = Guid.Parse("a4c02c7a-48a5-4db4-bf12-2a4d76b0d1b3");
        const string family = "OfficeKit.Test_1234567890abc";
        const string nonce = "0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef";
        var valid = $$"""{"schemaVersion":1,"operation":"start_host","nonce":"{{nonce}}","sequence":0,"installationId":"{{installationId:D}}","edition":"universal","packageFamilyName":"{{family}}"}""";
        var checks = new List<(string Name, byte[] Frame, bool Accepted)>
        {
            ("valid", Frame(valid), true),
            ("duplicate-property", Frame(valid.Replace("\"sequence\":0", "\"sequence\":0,\"sequence\":0", StringComparison.Ordinal)), false),
            ("unknown-property", Frame(valid[..^1] + ",\"extra\":true}"), false),
            ("wrong-schema", Frame(valid.Replace("\"schemaVersion\":1", "\"schemaVersion\":2", StringComparison.Ordinal)), false),
            ("wrong-operation", Frame(valid.Replace("start_host", "run_command", StringComparison.Ordinal)), false),
            ("invalid-nonce", Frame(valid.Replace(nonce, "not-a-cryptographic-nonce", StringComparison.Ordinal)), false),
            ("wrong-edition", Frame(valid.Replace("\"universal\"", "\"vst\"", StringComparison.Ordinal)), false),
            ("wrong-installation", Frame(valid.Replace(installationId.ToString("D"), Guid.Parse("d2c4d2a4-6b16-4f3d-8f4a-9e6d0f0b4a11").ToString("D"), StringComparison.Ordinal)), false),
            ("wrong-package-family", Frame(valid.Replace(family, "OtherPackage_1234567890abc", StringComparison.Ordinal)), false),
            ("nonzero-initial-sequence", Frame(valid.Replace("\"sequence\":0", "\"sequence\":1", StringComparison.Ordinal)), false),
            ("trailing-json", Frame(valid + "{}"), false),
            ("trailing-frame-bytes", Frame(valid).Concat(new byte[] { 0 }).ToArray(), false),
            ("truncated-prefix", new byte[] { 1, 2 }, false),
            ("zero-length", Prefix(0, Array.Empty<byte>()), false),
            ("oversized-length", Prefix(MaximumPayloadBytes + 1, new byte[] { 0 }), false),
            ("truncated-payload", Prefix(20, Encoding.UTF8.GetBytes("{}")), false),
            ("invalid-utf8", Prefix(1, new byte[] { 0xff }), false)
        };

        foreach (var check in checks)
        {
            var accepted = true;
            try
            {
                _ = Decode(check.Frame, installationId, "universal", family);
            }
            catch (Exception error) when (error is InvalidDataException or JsonException or DecoderFallbackException)
            {
                accepted = false;
            }

            if (accepted != check.Accepted)
            {
                Console.Error.WriteLine($"FAIL {check.Name}: expected accepted={check.Accepted}, observed={accepted}");
                return 1;
            }
        }

        Console.WriteLine(JsonSerializer.Serialize(new
        {
            test = "strict_handoff_frame_protocol",
            passed = true,
            cases = checks.Count,
            rejectedCases = checks.Count(c => !c.Accepted),
            replayProtectionImplemented = false,
            note = "Frame validation only. The nonce is format-checked, not generated or authenticated; this stateless parser accepts an identical valid frame repeatedly and does not provide replay protection, sender authentication or an IPC transport."
        }));
        return 0;
    }

    private static byte[] Frame(string json)
    {
        var payload = Encoding.UTF8.GetBytes(json);
        return Prefix(checked((uint)payload.Length), payload);
    }

    private static byte[] Prefix(uint length, byte[] payload)
    {
        var frame = new byte[sizeof(uint) + payload.Length];
        BinaryPrimitives.WriteUInt32LittleEndian(frame.AsSpan(0, sizeof(uint)), length);
        payload.CopyTo(frame, sizeof(uint));
        return frame;
    }

    private static int ReadInt32(JsonElement root, string name)
    {
        if (!root.TryGetProperty(name, out var value) ||
            value.ValueKind != JsonValueKind.Number || !value.TryGetInt32(out var result))
            throw new InvalidDataException($"handoff_{name}_invalid");
        return result;
    }

    private static long ReadInt64(JsonElement root, string name)
    {
        if (!root.TryGetProperty(name, out var value) ||
            value.ValueKind != JsonValueKind.Number || !value.TryGetInt64(out var result))
            throw new InvalidDataException($"handoff_{name}_invalid");
        return result;
    }

    private static string ReadString(JsonElement root, string name, int maximumLength)
    {
        if (!root.TryGetProperty(name, out var value) || value.ValueKind != JsonValueKind.String)
            throw new InvalidDataException($"handoff_{name}_invalid");
        var result = value.GetString();
        if (string.IsNullOrWhiteSpace(result) || result.Length > maximumLength)
            throw new InvalidDataException($"handoff_{name}_invalid");
        return result;
    }
}
