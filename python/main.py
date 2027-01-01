import os
import sys

from PYMLicense import LicenseClient

KEY_ENV = "LICENSE_KEY"
VAR_ENV = "SERVER_VAR"
FILE_ENV = "SERVER_FILE"


def read_key() -> str:
    val = os.environ.get(KEY_ENV, "").strip()
    if val:
        return val
    return input("License key: ").strip()


def run_protected_flow(client: LicenseClient) -> None:
    print("Status: active")
    print("Label:", client.label or "none")
    print("Expires:", client.expires_at or "lifetime")
    print("HWID:", client.hwid)
    if client.watermark_id:
        print("Watermark:", client.watermark_id)

    var_name = os.environ.get(VAR_ENV, "").strip()
    if var_name:
        print(f"Var {var_name}:", client.get_var(var_name))

    file_name = os.environ.get(FILE_ENV, "").strip()
    if file_name:
        raw = client.download_file(file_name)
        print(f"File {file_name}: {len(raw)} bytes")

    print("Live check:", client.check())


def main() -> int:
    key = read_key()
    if not key:
        print("Missing license key.", file=sys.stderr)
        return 1

    client = LicenseClient(self_check=True)
    if not client.auth(key):
        print("Denied:", client.last_error_code, client.last_error, file=sys.stderr)
        return 1

    try:
        run_protected_flow(client)
    finally:
        client.logout()
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
