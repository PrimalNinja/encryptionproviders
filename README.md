# EncryptionProviders v20260610

**License:** MIT (unless specified per plugin)
**Last update:** June 10, 2026

## Overview

Encryption providers are supplied as standalone DLLs. The ZOSCII and UNSIGNAL C# NuGets can use them to provide a seamless, extensible way to convert encrypted data to ZOSCII or UNSIGNAL Protocol. You can add new DLLs at any future date without ever changing your application - as long as they follow the interface contract. Drop a new encryption DLL into the plugins folder, add its filename to the probe list, and it appears in the dropdown immediately. No code changes. No recompilation. No configuration files. Amiga-style discovery.  

They are also separate from the NuGet to avoid any encryption export laws, as the NuGet doesn't have any internal encryption.

The core ZOSCII Encryption class source is provided here in case you wish to use these plugins within your own application.

More tools are available within the following GitHub Repos:

MIT Licensed ZOSCII Repo:
https://github.com/PrimalNinja/cyborgzoscii


UNINTELLIGENCE Licensed ZOSCII Repo:
https://github.com/PrimalNinja/cyborgzoscii-u
