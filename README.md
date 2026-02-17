# VAULT-F: Secure Password Manager

VAULT-F is a lightweight, local-first C# console application designed for secure password storage and management. It provides a clean terminal interface backed by modern encryption standards.

## Security Features
- **Master Key Architecture:** Access is restricted via a single Master Password. No passwords or keys are stored in plain text.
- **AES-256 Encryption:** Utilizes robust industry-standard encryption. Even if the storage file is compromised, the data remains unreadable.
- **AppData Persistence:** Data is stored in %AppData%\Roaming\VaultF, keeping your vault safe even if you move or update the executable.
- **Masked Input:** Sensitive data entry is hidden from over-the-shoulder viewing during input.
- **Local Storage:** Your data never leaves your machine. No cloud, no trackers, no third-party servers.

## Technical Stack
- **Language:** C# / .NET
- **UI:** Custom Console Framework
- **Storage:** Flat-file CSV (Encrypted)

## Installation & Usage

### Option 1: Quick Start (Recommended)
1. Download the latest Vault-F_v1.0.0.zip from the Releases page.
2. Extract the ZIP and run VaultF.exe.
3. Set your Master Password and start securing your data.

### Option 2: Build from Source
If you prefer to build it yourself:
1. Clone the repository:
   git clone https://github.com/FrQise/Vault-F.git
2. Build and Run:
   Open the solution in Visual Studio or use the dotnet CLI:
   dotnet run

## Controls
- **Arrow Keys:** Navigate the menu.
- **Enter:** Select an option.
- **Ctrl + G:** Generate a cryptographically strong password (16 characters) while adding a new entry.

## File Structure
Vault-F manages three main files in your local AppData:
- `passwords.csv`: The encrypted database.
- `key.hash`: The hashed master key for authentication.
- `secrets.config`: Machine-specific salts for the encryption engine.

## ⚠️ Important Note
Upon first launch, you will be prompted to create your **Master Password**. 

- **Password Loss:** There is no recovery option for lost Master Passwords. 
- **Data Loss:** Your data is stored locally. If the files `passwords.csv`, `key.hash`, or `secrets.config` are deleted from your AppData\Roaming\VaultF folder, your passwords **cannot** be recovered. We recommend backing up these files to a secure, offline location.
