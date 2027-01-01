#include "PYMLicense.hpp"

#include <cstdlib>
#include <iostream>
#include <string>

static const char* KEY_ENV = "LICENSE_KEY";
static const char* VAR_ENV = "SERVER_VAR";
static const char* FILE_ENV = "SERVER_FILE";

static std::string readEnv(const char* name) {
    char* raw = nullptr;
    size_t len = 0;
    if (_dupenv_s(&raw, &len, name) != 0 || raw == nullptr) {
        return "";
    }
    std::string val(raw);
    std::free(raw);
    return val;
}

static void runProtectedFlow(pymasker::LicenseClient& client) {
    std::cout << "Status: active\n";
    std::cout << "Label: " << (client.label.empty() ? "none" : client.label) << "\n";
    std::cout << "Expires: " << (client.expires_at.empty() ? "lifetime" : client.expires_at) << "\n";
    std::cout << "HWID: " << client.hwid << "\n";

    std::string varName = readEnv(VAR_ENV);
    if (!varName.empty()) {
        std::cout << "Var " << varName << ": " << client.get_var(varName) << "\n";
    }

    std::string fileName = readEnv(FILE_ENV);
    if (!fileName.empty()) {
        auto raw = client.download_file(fileName);
        std::cout << "File " << fileName << ": " << raw.size() << " bytes\n";
    }

    std::cout << "Live check: " << (client.check() ? "true" : "false") << "\n";
}

int main() {
    std::string key = readEnv(KEY_ENV);
    if (key.empty()) {
        std::cout << "License key: ";
        std::getline(std::cin, key);
    }
    if (key.empty()) {
        std::cerr << "Missing license key.\n";
        return 1;
    }

    pymasker::LicenseClient client;
    if (!client.auth(key)) {
        std::cerr << "Denied: " << client.last_error_code << " " << client.last_error << "\n";
        return 1;
    }

    try {
        runProtectedFlow(client);
    } catch (const std::exception& exc) {
        std::cerr << "Error: " << exc.what() << "\n";
        client.logout();
        return 1;
    }

    client.logout();
    return 0;
}
