# COMP2139 Lab 7 — corrected project

Open COMP2139-ICE12.sln in Rider. The project remains .NET 9 with PostgreSQL. Original appsettings and Git history are preserved. The Lab 6 backup was not supplied; retain your original Lab 6 backup separately.

## Changes
- Corrected area routing, CRUD route parameters, search redirects and duplicate GET/error actions.
- Name and description validation limits are 100 and 500; added multiline and display annotations.
- Preserved four display templates; added summary and status to Project Details.
- Corrected header/footer capitalization and retained asynchronous partial calls.
- Aligned EF snapshot namespaces and validation metadata, keeping original PostgreSQL text columns via explicit mapping. Original migration preserved; removed obsolete Npgsql design package.
- Removed build outputs and IDE/macOS metadata from the working tree. No commit or push performed.

## Run locally
From the outer folder:
```bash
cd COMP2139-ICE12
dotnet restore
dotnet build
dotnet ef migrations has-pending-model-changes
dotnet ef database update
dotnet run
```
EF commands require compatible dotnet-ef 9.x and your configured PostgreSQL database. If pending changes are reported, inspect them before creating/applying a migration. Do not drop the existing database.

## Part 4 — manual tests not yet executed
- Project and task create, list, details, edit, delete.
- Name 100 accepted / 101 rejected; description 500 accepted / 501 rejected.
- Search projects and tasks with matching and nonmatching keywords.
- Confirm formatted dates, blue underlined names, red descriptions, green task titles.
- Confirm summary/status on details and header/footer/navbar across pages.
- Check responsive layout and missing-record pages.
- Review appsettings for credentials before pushing; run git status, git add ., git commit -m "Lab 7 Completed", git push after tests pass.

Static review only: .NET SDK and live PostgreSQL unavailable here. Compilation, migration consistency, runtime tests and remote push remain unverified.
