# Week4_Activity

WinForms student CRUD app backed by SQLite, with the earlier fictional pet appointment manager available through the **Appointments** button. The original appointment console exercise is kept in `reference/console-prototype/`. Student SQL is in `database/setup.sql`; database logic is in `Students/StudentRepository.cs`, separate from `Students/StudentForm.cs`. Audits and the appointment wireframe are in `docs/`.

From this directory on Linux:

```bash
dotnet publish -c Release -r win-x64 --self-contained true
wine bin/Release/net10.0-windows/win-x64/publish/Week4_Activity.exe
```

The published `Week4_Activity.exe` is a standalone Windows x64 app. It includes the SQLite library and the database schema, so you can copy and run that one file. The student database is created in the user's local application data folder as `Week4_Activity/students.db`. Use fictional data only. The app does not require credentials. The appointment list is held in memory for the current session.

Run the SQLite CRUD and validation checks on Linux with:

```bash
dotnet run --project tests/StudentRepositoryChecks/StudentRepositoryChecks.csproj
```

The repository checks use the system `libsqlite3.so.0` on Linux. The Windows publish includes `e_sqlite3` in the single-file executable.
