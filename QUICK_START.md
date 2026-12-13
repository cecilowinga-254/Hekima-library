# Quick start — Hekima Library on Windows

1. Extract this ZIP and open `HekimaLibrarySystem.sln` in Visual Studio.
2. Open Microsoft Access and create a **blank** database named `HekimaLibrary.accdb` inside `Documents\HekimaLibrary` (create the folder).
3. In Access press **Alt+F11 → File → Import File** and select `Database\SetupHekimaLibrary.bas`.
4. Press **Ctrl+G**, enter `BuildHekimaLibrary`, then press Enter to create all tables and fictional demonstration records.
5. Close Access, return to Visual Studio, and open project Properties → Build. Set **Platform target** to **x64** for 64-bit Access or **x86** for 32-bit Access.
6. Restore NuGet packages, choose **Build → Rebuild Solution**, then press **F5**.
7. Click **Create first administrator**, choose a username and password, and sign in.
8. Open **Book catalogue** and **Library members** to confirm the sample records display.
9. Register a loan from **Borrow & return**, then return it; check the dashboard and reports.

**Do not copy the Simba Hotel database.** This is a separate Library Management System with its own Access tables.

**Do not rerun Access setup** after saving real records. See README.md for all details.
