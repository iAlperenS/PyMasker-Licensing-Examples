# PyMasker Licensing Examples

Minimal integration examples for the [PyMasker](https://pymasker.com) HWID licensing SDK across Python, JavaScript (Node.js), C# (.NET 8), C++17 (Windows), Go, and Rust.

Every example authenticates a license key with Ed25519-signed server responses, prints session metadata (`label`, `expires_at`, `hwid`), optionally reads a signed server variable or downloads a verified file, runs a live `check`, and closes the session with `logout`.

## Free Tier

You can test these examples without a credit card on [pymasker.com](https://pymasker.com):

- 1 application with its own Ed25519 keypair
- Up to 10 HWID-locked license keys
- Up to 10 unique device HWIDs

Pro plans raise the limits to 10 applications, 500 keys per application, unlimited HWIDs, and multiple concurrent sessions per key.

## Setup

1. Create an account at [pymasker.com](https://pymasker.com) and open the **Licensing** view.
2. Create an application and generate at least one license key.
3. Open the **SDK** tab for your application, select your target language, and download the generated `PYMLicense.*` file.
4. Place the downloaded SDK file into the matching language directory (see the table below). Your App ID and Ed25519 public key are already embedded inside that file.
5. Set `LICENSE_KEY` in your environment and run the example.

`PYMLicense.*` is listed in `.gitignore` so you do not commit your application credentials by accident.

## Examples

| Language | Runtime / Deps | SDK File Path | Run Command |
|---|---|---|---|
| Python | Python 3.9 to 3.14, zero pip deps | `python/PYMLicense.py` | `python python/main.py` |
| JavaScript | Node.js 18+, zero npm deps | `javascript/PYMLicense.js` | `node javascript/index.js` |
| C# | .NET 8+, zero NuGet deps | `csharp/PYMLicense.cs` | `dotnet run --project csharp/PyMaskerExample.csproj` |
| C++ | Windows C++17 (`winhttp.lib`, `bcrypt.lib`, `advapi32.lib`) | `cpp/PYMLicense.hpp` | `cl /std:c++17 /EHsc cpp/main.cpp winhttp.lib bcrypt.lib advapi32.lib && main.exe` |
| Go | Go 1.21+, standard library only | `go/pymlicense/PYMLicense.go` | `cd go && go run .` |
| Rust | Rust 2021 (crates in `rust/Cargo.toml`) | `rust/src/pym_license.rs` | `cd rust && cargo run` |

Note for Rust: rename the downloaded `PYMLicense.rs` to `rust/src/pym_license.rs` so `mod pym_license;` resolves directly.

## Environment Variables

- `LICENSE_KEY` (required): license key generated in your PyMasker dashboard.
- `SERVER_VAR` (optional): name of an encrypted server variable configured on your app.
- `SERVER_FILE` (optional): name of an uploaded file configured on your app.

PowerShell example:

```powershell
$env:LICENSE_KEY = "PM-XXXX-XXXX-XXXX-XXXX"
python python/main.py
```

Bash example:

```bash
export LICENSE_KEY="PM-XXXX-XXXX-XXXX-XXXX"
python3 python/main.py
```

## Links

- Website and Dashboard: https://pymasker.com
- Security Reports: see [SECURITY.md](SECURITY.md)
- License: [MIT](LICENSE)
