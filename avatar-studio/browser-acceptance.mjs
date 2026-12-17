import { createServer } from "node:http";
import { readFile, mkdir, writeFile } from "node:fs/promises";
import { extname, join, normalize, resolve } from "node:path";
import { fileURLToPath } from "node:url";
import { chromium } from "playwright";

const root = resolve(fileURLToPath(new URL(".", import.meta.url)));
const outputDir = resolve(process.env.AVATAR_ARTIFACT_DIR || "artifacts/avatar-studio");
await mkdir(outputDir, { recursive: true });

const mime = {
  ".html": "text/html; charset=utf-8",
  ".js": "text/javascript; charset=utf-8",
  ".css": "text/css; charset=utf-8",
  ".json": "application/json; charset=utf-8",
  ".png": "image/png",
  ".svg": "image/svg+xml"
};

const server = createServer(async (request, response) => {
  try {
    const pathname = decodeURIComponent(new URL(request.url, "http://127.0.0.1").pathname);
    const relative = normalize(pathname).replace(/^([/\\])+/, "");
    const file = resolve(root, relative || "index.html");
    if (file !== root && !file.startsWith(root + "/")) {
      response.writeHead(403).end("Forbidden");
      return;
    }
    const body = await readFile(file);
    response.writeHead(200, { "content-type": mime[extname(file)] || "application/octet-stream" });
    response.end(body);
  } catch {
    response.writeHead(404).end("Not found");
  }
});
await new Promise((resolveListen) => server.listen(4173, "127.0.0.1", resolveListen));

let browser;
try {
  browser = await chromium.launch({
    headless: true,
    args: ["--no-sandbox", "--enable-webgl", "--enable-unsafe-swiftshader", "--use-gl=angle", "--use-angle=swiftshader"]
  });
  const page = await browser.newPage({ viewport: { width: 1440, height: 1000 }, deviceScaleFactor: 1, acceptDownloads: true });
  const pageErrors = [];
  const browserDialogs = [];
  page.on("dialog", async (dialog) => {
    browserDialogs.push({ type: dialog.type(), message: dialog.message() });
    await dialog.accept();
  });
  page.on("pageerror", (error) => pageErrors.push(error.message));
  page.on("console", (message) => {
    if (message.type() === "error") pageErrors.push(message.text());
  });

  await page.goto("http://127.0.0.1:4173/facial-expression-check.html", { waitUntil: "networkidle", timeout: 90000 });
  await page.waitForFunction(() => {
    const value = document.querySelector("#output")?.textContent || "";
    return value.startsWith("PASS") || value.startsWith("FAIL");
  }, null, { timeout: 60000 });
  const facialRigOutput = await page.locator("#output").innerText();
  await page.screenshot({ path: join(outputDir, "facial-expression-rig-check.png"), fullPage: true });
  if (!facialRigOutput.startsWith("PASS")) throw new Error("Facial expression rig acceptance failed: " + facialRigOutput);

  await page.goto("http://127.0.0.1:4173/quality-variant-check.html", { waitUntil: "networkidle", timeout: 90000 });
  await page.locator("#run").click();
  await page.waitForFunction(() => {
    const value = document.querySelector("#output")?.textContent || "";
    return value.startsWith("PASS") || value.startsWith("FAIL");
  }, null, { timeout: 180000 });
  const harnessOutput = await page.locator("#output").innerText();
  await page.screenshot({ path: join(outputDir, "quality-variant-check.png"), fullPage: true });
  if (!harnessOutput.startsWith("PASS")) throw new Error("Avatar Studio harness failed: " + harnessOutput.slice(0, 1200));

  await page.goto("http://127.0.0.1:4173/index.html", { waitUntil: "networkidle", timeout: 90000 });
  await page.waitForFunction(() => document.querySelector("#viewport canvas")?.width > 0, null, { timeout: 60000 });
  await page.waitForTimeout(2500);

  // Facial expression controls must update the rig live and persist in schema v2 project files.
  for (const [id, value] of [["expression-jaw", "0.65"], ["expression-blink", "0.4"], ["expression-brow", "0.75"]]) {
    await page.locator("#" + id).evaluate((input, nextValue) => {
      input.value = nextValue;
      input.dispatchEvent(new Event("input", { bubbles: true }));
      input.dispatchEvent(new Event("change", { bubbles: true }));
    }, value);
  }
  const expressionValues = await page.evaluate(() => ({
    jaw: Number(document.querySelector("#expression-jaw").value),
    blink: Number(document.querySelector("#expression-blink").value),
    brow: Number(document.querySelector("#expression-brow").value),
    jawLabel: document.querySelector("#expression-jaw-value").textContent,
    blinkLabel: document.querySelector("#expression-blink-value").textContent,
    browLabel: document.querySelector("#expression-brow-value").textContent
  }));
  if (expressionValues.jaw !== 0.65 || expressionValues.blink !== 0.4 || expressionValues.brow !== 0.75 ||
      expressionValues.jawLabel !== "0,65" || expressionValues.blinkLabel !== "0,40" || expressionValues.browLabel !== "0,75") {
    throw new Error("Facial expression controls did not update their live values: " + JSON.stringify(expressionValues));
  }

  // Save/load round-trip: the project file must restore supported controls without carrying private photo data.
  await page.locator("#height").evaluate((input) => {
    input.value = "1.07";
    input.dispatchEvent(new Event("input", { bubbles: true }));
    input.dispatchEvent(new Event("change", { bubbles: true }));
  });
  await page.locator("#face-width").evaluate((input) => {
    input.value = "1.14";
    input.dispatchEvent(new Event("input", { bubbles: true }));
    input.dispatchEvent(new Event("change", { bubbles: true }));
  });
  await page.selectOption("#outfit", "casual");
  const projectDownloadPromise = page.waitForEvent("download");
  await page.locator("#save-project").click();
  const projectDownload = await projectDownloadPromise;
  const projectPath = join(outputDir, "avatar-project-roundtrip.avatar.json");
  await projectDownload.saveAs(projectPath);
  const projectJson = JSON.parse(await readFile(projectPath, "utf8"));
  if (projectJson.format !== "office-kit-avatar-project" || projectJson.schemaVersion !== 2 ||
      projectJson.config.expressionJaw !== 0.65 || projectJson.config.expressionBlink !== 0.4 ||
      projectJson.config.expressionBrow !== 0.75 || projectJson.config.height !== 1.07 || projectJson.config.faceWidth !== 1.14 ||
      projectJson.config.outfit !== "casual" || Object.keys(projectJson.config).some((key) => /photo|landmark|image|credential|token/i.test(key))) {
    throw new Error("Saved Avatar Studio project did not match the versioned privacy-safe schema.");
  }
  await page.locator("#height").evaluate((input) => {
    input.value = "0.9";
    input.dispatchEvent(new Event("input", { bubbles: true }));
    input.dispatchEvent(new Event("change", { bubbles: true }));
  });
  await page.selectOption("#outfit", "suit");
  await page.locator("#project-file").setInputFiles(projectPath);
  await page.waitForFunction(() => document.querySelector("#project-status")?.textContent.startsWith("Projeto carregado:"));
  const restoredProject = await page.evaluate(() => ({
    height: Number(document.querySelector("#height").value),
    faceWidth: Number(document.querySelector("#face-width").value),
    outfit: document.querySelector("#outfit").value,
    expressionJaw: Number(document.querySelector("#expression-jaw").value),
    expressionBlink: Number(document.querySelector("#expression-blink").value),
    expressionBrow: Number(document.querySelector("#expression-brow").value)
  }));
  if (restoredProject.height !== 1.07 || restoredProject.faceWidth !== 1.14 || restoredProject.outfit !== "casual" ||
      restoredProject.expressionJaw !== 0.65 || restoredProject.expressionBlink !== 0.4 || restoredProject.expressionBrow !== 0.75) {
    throw new Error("Avatar Studio did not restore the saved project controls: " + JSON.stringify(restoredProject));
  }

  // Schema v1 remains importable and receives neutral defaults for expression fields added in v2.
  const legacyProjectPath = join(outputDir, "legacy-avatar-project.avatar.json");
  const legacyProject = {
    ...projectJson,
    schemaVersion: 1,
    config: Object.fromEntries(Object.entries(projectJson.config).filter(([key]) =>
      !["expressionJaw", "expressionBlink", "expressionBrow"].includes(key)
    ))
  };
  await writeFile(legacyProjectPath, JSON.stringify(legacyProject));
  await page.locator("#project-file").setInputFiles(legacyProjectPath);
  await page.waitForFunction(() => document.querySelector("#project-status")?.textContent.startsWith("Projeto carregado:"));
  const legacyExpressionDefaults = await page.evaluate(() => ({
    jaw: Number(document.querySelector("#expression-jaw").value),
    blink: Number(document.querySelector("#expression-blink").value),
    brow: Number(document.querySelector("#expression-brow").value)
  }));
  if (legacyExpressionDefaults.jaw !== 0 || legacyExpressionDefaults.blink !== 0 || legacyExpressionDefaults.brow !== 0) {
    throw new Error("Schema v1 project did not restore neutral facial expressions: " + JSON.stringify(legacyExpressionDefaults));
  }

  const invalidProjectPath = join(outputDir, "invalid-avatar-project.json");
  await writeFile(invalidProjectPath, JSON.stringify({ format: "unexpected", schemaVersion: 99, config: {} }));
  await page.locator("#project-file").setInputFiles(invalidProjectPath);
  await page.waitForFunction(() => document.querySelector("#project-status")?.dataset.state === "error");
  const afterRejectedImport = await page.evaluate(() => ({
    height: Number(document.querySelector("#height").value),
    outfit: document.querySelector("#outfit").value
  }));
  if (afterRejectedImport.height !== 1.07 || afterRejectedImport.outfit !== "casual") {
    throw new Error("Invalid project import changed the live avatar configuration.");
  }
  await page.selectOption("#preset", "andre");
  await page.waitForTimeout(900);

  await page.locator("#project-status").evaluate((element) => { element.dataset.state = "ready"; });

  for (const [view, filename] of [
    ["view-front", "andre-front.png"],
    ["view-threeQuarter", "andre-three-quarter.png"],
    ["view-right", "andre-profile.png"]
  ]) {
    await page.locator("#" + view).click();
    await page.waitForTimeout(900);
    await page.locator("#viewport").screenshot({ path: join(outputDir, filename) });
  }

  await page.selectOption("#export-quality", "high");
  const downloadPromise = page.waitForEvent("download", { timeout: 240000 }).catch(() => null);
  await page.locator("#export-glb").click();
  const download = await downloadPromise;
  if (!download) {
    const buttonState = await page.locator("#export-glb").evaluate((button) => ({
      text: button.textContent,
      disabled: button.disabled
    }));
    throw new Error("GLB export did not trigger a browser download. Button state: " +
      JSON.stringify(buttonState) + "; dialogs: " + JSON.stringify(browserDialogs) +
      "; browser errors: " + pageErrors.slice(-12).join(" | "));
  }
  const glbPath = join(outputDir, "andre-high.glb");
  await download.saveAs(glbPath);
  const bytes = await readFile(glbPath);
  if (bytes.length < 1024 || bytes.toString("ascii", 0, 4) !== "glTF") {
    throw new Error("The generated GLB is missing, too small, or has an invalid glTF header.");
  }
  const base64 = bytes.toString("base64");
  const roundTrip = await page.evaluate(async (encoded) => {
    const binary = Uint8Array.from(atob(encoded), (character) => character.charCodeAt(0)).buffer;
    const { GLTFLoader } = await import("three/addons/loaders/GLTFLoader.js");
    const result = await new GLTFLoader().parseAsync(binary, "");
    let skinnedMeshes = 0;
    result.scene.traverse((object) => { if (object.isSkinnedMesh && object.skeleton) skinnedMeshes += 1; });
    return {
      animations: result.animations.map((clip) => ({ name: clip.name, tracks: clip.tracks.length })),
      skinnedMeshes
    };
  }, base64);
  if (roundTrip.animations.length !== 5 || roundTrip.skinnedMeshes < 1 ||
      !["Idle", "Walk", "Sit", "Talk", "Work"].every((name) => roundTrip.animations.some((clip) => clip.name === name && clip.tracks > 0))) {
    throw new Error("Actual André GLB round-trip did not preserve the five animation clips and skinned meshes: " + JSON.stringify(roundTrip));
  }

  const externalPage = await browser.newPage({ viewport: { width: 1280, height: 900 }, deviceScaleFactor: 1 });
  const externalErrors = [];
  externalPage.on("pageerror", (error) => externalErrors.push(error.message));
  externalPage.on("console", (message) => {
    if (message.type() === "error") externalErrors.push(message.text());
  });
  await externalPage.goto("http://127.0.0.1:4173/glb-player.html", { waitUntil: "networkidle", timeout: 90000 });
  await externalPage.locator("#file").setInputFiles(glbPath);
  await externalPage.waitForFunction(() =>
    !document.querySelector("#clip")?.disabled &&
    document.querySelector("#clip")?.options.length === 5,
    null, { timeout: 60000 }
  );
  const externalClipNames = await externalPage.locator("#clip option").evaluateAll((options) => options.map((option) => option.textContent));
  const externalSkinnedCount = await externalPage.locator("#status").innerText();
  const playbackChecks = [];
  for (const clipName of ["Idle", "Walk", "Sit", "Talk", "Work"]) {
    await externalPage.locator("#clip").selectOption({ label: clipName });
    await externalPage.locator("#play").click();
    await externalPage.waitForFunction(
      () => document.querySelector("#play")?.textContent === "Pausar",
      null,
      { timeout: 3000, polling: 100 }
    );
    try {
      await externalPage.waitForFunction(
        () => {
          const timeline = document.querySelector("#timeline");
          return timeline && !timeline.disabled && Number(timeline.value) > 0.001;
        },
        null,
        { timeout: 5000, polling: 100 }
      );
    } catch {
      const diagnostics = await externalPage.evaluate(() => ({
        clip: document.querySelector("#clip")?.value ?? null,
        timelineValue: document.querySelector("#timeline")?.value ?? null,
        timelineDisabled: document.querySelector("#timeline")?.disabled ?? null,
        clipTime: document.querySelector("#clip-time")?.innerText ?? null,
        playText: document.querySelector("#play")?.textContent ?? null,
        status: document.querySelector("#status")?.innerText ?? null
      }));
      throw new Error(
        "External GLB player did not advance the timeline for clip " +
        clipName + ": " + JSON.stringify(diagnostics)
      );
    }
    const progress = await externalPage.locator("#timeline").inputValue();
    await externalPage.locator("#play").click();
    playbackChecks.push({ clip: clipName, timelineAdvanced: true, progress: Number(progress) });
  }
  if (externalErrors.length) {
    throw new Error("External GLB player reported errors: " + externalErrors.slice(0, 10).join(" | "));
  }
  await externalPage.screenshot({ path: join(outputDir, "external-glb-player.png"), fullPage: true });
  await externalPage.close();

  if (pageErrors.length) {
    throw new Error("Browser reported errors: " + pageErrors.slice(0, 10).join(" | "));
  }
  const report = {
    result: "PASS",
    harness: "PASS",
    facialExpressionRig: { result: "PASS", details: facialRigOutput },
    actualAvatarScreenshots: ["andre-front.png", "andre-three-quarter.png", "andre-profile.png"],
    actualAvatarGlb: "andre-high.glb",
    glbBytes: bytes.length,
    glbRoundTrip: roundTrip,
    externalPlayback: {
      result: "PASS",
      importedStatus: externalSkinnedCount,
      animationClips: externalClipNames,
      playbackChecks
    },
    externalPlayerScreenshot: "external-glb-player.png",
    browserErrors: pageErrors.concat(externalErrors),
    browserDialogs
  };
  await (await import("node:fs/promises")).writeFile(join(outputDir, "acceptance-report.json"), JSON.stringify(report, null, 2) + "\n");
  process.stdout.write(JSON.stringify(report, null, 2) + "\n");
} catch (error) {
  process.stderr.write(String(error?.stack || error) + "\n");
  process.exitCode = 1;
} finally {
  await browser?.close();
  await new Promise((resolveClose) => server.close(resolveClose));
}
