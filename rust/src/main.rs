mod pym_license;

use pym_license::LicenseClient;
use std::env;
use std::process;

const KEY_ENV: &str = "LICENSE_KEY";
const VAR_ENV: &str = "SERVER_VAR";
const FILE_ENV: &str = "SERVER_FILE";

fn read_env_trimmed(name: &str) -> String {
    env::var(name).unwrap_or_default().trim().to_string()
}

fn run_protected_flow(client: &mut LicenseClient) -> Result<(), String> {
    let label = if client.label.is_empty() { "none" } else { &client.label };
    let expires = if client.expires_at.is_empty() { "lifetime" } else { &client.expires_at };
    println!("Status: active");
    println!("Label: {}", label);
    println!("Expires: {}", expires);
    println!("HWID: {}", client.hwid);

    let var_name = read_env_trimmed(VAR_ENV);
    if !var_name.is_empty() {
        let val = client.get_var(&var_name).map_err(|e| format!("{}: {}", e.code, e.message))?;
        println!("Var {}: {}", var_name, val);
    }

    let file_name = read_env_trimmed(FILE_ENV);
    if !file_name.is_empty() {
        let raw = client.download_file(&file_name).map_err(|e| format!("{}: {}", e.code, e.message))?;
        println!("File {}: {} bytes", file_name, raw.len());
    }

    println!("Live check: {}", client.check());
    Ok(())
}

fn main() {
    let key = read_env_trimmed(KEY_ENV);
    if key.is_empty() {
        eprintln!("Set LICENSE_KEY before running this example.");
        process::exit(1);
    }

    let mut client = match LicenseClient::new(None) {
        Ok(c) => c,
        Err(e) => {
            eprintln!("Init error: {}: {}", e.code, e.message);
            process::exit(1);
        }
    };

    if !client.auth(&key) {
        eprintln!("Denied: {} {}", client.last_error_code, client.last_error);
        process::exit(1);
    }

    let res = run_protected_flow(&mut client);
    client.logout();
    if let Err(msg) = res {
        eprintln!("Error: {}", msg);
        process::exit(1);
    }
}
