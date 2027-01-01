package main

import (
	"fmt"
	"os"
	"strings"

	"pymasker-example/pymlicense"
)

const (
	KEY_ENV  = "LICENSE_KEY"
	VAR_ENV  = "SERVER_VAR"
	FILE_ENV = "SERVER_FILE"
)

func runProtectedFlow(client *pymlicense.Client) error {
	label := client.Label
	if label == "" {
		label = "none"
	}
	expires := client.ExpiresAt
	if expires == "" {
		expires = "lifetime"
	}
	fmt.Println("Status: active")
	fmt.Println("Label:", label)
	fmt.Println("Expires:", expires)
	fmt.Println("HWID:", client.HWID)

	varName := strings.TrimSpace(os.Getenv(VAR_ENV))
	if varName != "" {
		val, err := client.GetVar(varName)
		if err != nil {
			return err
		}
		fmt.Printf("Var %s: %s\n", varName, val)
	}

	fileName := strings.TrimSpace(os.Getenv(FILE_ENV))
	if fileName != "" {
		raw, err := client.DownloadFile(fileName)
		if err != nil {
			return err
		}
		fmt.Printf("File %s: %d bytes\n", fileName, len(raw))
	}

	fmt.Println("Live check:", client.Check())
	return nil
}

func main() {
	key := strings.TrimSpace(os.Getenv(KEY_ENV))
	if key == "" {
		fmt.Fprintln(os.Stderr, "Set LICENSE_KEY before running this example.")
		os.Exit(1)
	}

	client := pymlicense.NewClient("")
	if !client.Auth(key) {
		fmt.Fprintln(os.Stderr, "Denied:", client.LastErrorCode, client.LastError)
		os.Exit(1)
	}
	defer client.Logout()

	if err := runProtectedFlow(client); err != nil {
		fmt.Fprintln(os.Stderr, "Error:", err)
		os.Exit(1)
	}
}
