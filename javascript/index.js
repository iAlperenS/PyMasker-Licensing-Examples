const { LicenseClient } = require("./PYMLicense");

const KEY_ENV = "LICENSE_KEY";
const VAR_ENV = "SERVER_VAR";
const FILE_ENV = "SERVER_FILE";

async function runProtectedFlow(client) {
  console.log("Status: active");
  console.log("Label:", client.label || "none");
  console.log("Expires:", client.expiresAt || "lifetime");
  console.log("HWID:", client.hwid);

  const varName = (process.env[VAR_ENV] || "").trim();
  if (varName) {
    const val = await client.getVar(varName);
    console.log(`Var ${varName}:`, val);
  }

  const fileName = (process.env[FILE_ENV] || "").trim();
  if (fileName) {
    const raw = await client.downloadFile(fileName);
    console.log(`File ${fileName}: ${raw.length} bytes`);
  }

  const live = await client.check();
  console.log("Live check:", live);
}

async function main() {
  const key = (process.env[KEY_ENV] || "").trim();
  if (!key) {
    console.error("Set LICENSE_KEY before running this example.");
    process.exitCode = 1;
    return;
  }

  const client = new LicenseClient({ selfCheck: true });
  const ok = await client.auth(key);
  if (!ok) {
    console.error("Denied:", client.lastErrorCode, client.lastError);
    process.exitCode = 1;
    return;
  }

  try {
    await runProtectedFlow(client);
  } finally {
    await client.logout();
  }
}

main().catch((err) => {
  console.error("Error:", err.message || err);
  process.exitCode = 1;
});
