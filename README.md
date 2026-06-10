# EncryptionProviders v20260610

**License:** MIT (unless specified per plugin)
**Last update:** June 10, 2026

## Overview

Encryption providers are supplied as standalone DLLs. The ZOSCII and UNSIGNAL C# NuGets can use them to provide a seamless, extensible way to convert encrypted data to ZOSCII or UNSIGNAL Protocol. You can add new DLLs at any future date without ever changing your application - as long as they follow the interface contract. Drop a new encryption DLL into the plugins folder, add its filename to the probe list, and it appears in the dropdown immediately. No code changes. No recompilation. No configuration files. Amiga-style discovery.  

They are also separate from the NuGet to avoid any encryption export laws, as the NuGet doesn't have any internal encryption.

The core Encryption class source is provided here in case you wish to use these plugins within your own application.

## Available Providers

| DLL | Code | Name | IV Required |
|-----|------|------|-------------|
| XORProvider.dll | `XOR` | XOR | ❌ |
| DESProvider.dll | `DES` | DES | ✅ (8 bytes) |
| TripleDESProvider.dll | `3DES` | 3DES | ✅ (8 bytes) |
| RC2Provider.dll | `RC2` | RC2 | ✅ (8 bytes) |
| AESCBCProvider.dll | `AES256CBC` | AES-256-CBC | ✅ (16 bytes) |
| AESCCMProvider.dll | `AES256CCM` | AES-256-CCM | ✅ (13 bytes) |
| AESGCMProvider.dll | `AES256GCM` | AES-256-GCM | ✅ (12 bytes) |
| ChaCha20Provider.dll | `CHACHA20` | ChaCha20-Poly1305 | ✅ (12 bytes) |
| RSAProvider.dll | `RSA4096` | RSA-4096 | ❌ |
| BRAINLESSProvider.dll | `BRAINLESS` | BRAINLESS Ouroboros | ✅ (1 byte: mode selector) |

## More ZOSCII related

More tools are available within the following GitHub Repos:

MIT Licensed ZOSCII Repo:
https://github.com/PrimalNinja/cyborgzoscii


UNINTELLIGENCE Licensed ZOSCII Repo:
https://github.com/PrimalNinja/cyborgzoscii-u
