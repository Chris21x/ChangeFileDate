# ChangeFileDate

Small Windows context-menu utility for changing the **Last Modified** timestamp of a file.

## Version

- Product version: **1.0.0**
- File / assembly version: **1.0.0.0**

## Build

Open `ChangeFileDate.sln` in Visual Studio 2022 and build `Release | Any CPU`.

Target framework: **.NET Framework 4.8**.

Expected `ChangeFileDate\bin\Release` output:

- `ChangeFileDate.exe`
- `ChangeFileDate.pdb`

No application DLL, `runtimeconfig.json`, `deps.json`, external runtime DLLs or external manifest are required.
The application manifest and icon are embedded into `ChangeFileDate.exe`.

## Context menu

Run `ChangeFileDate.exe` without arguments once and confirm registration.
The per-user context-menu entry is:

`Change the File Date...`

No administrator privileges are required.
