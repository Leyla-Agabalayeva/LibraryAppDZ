# LibraryAppDZ

A **.NET 8 console application** for tracking a library's book stock using an **append-only text-file ledger** (`records.txt`) instead of a database — every "add" and "borrow" action is logged as a line in the file, and current stock is derived by replaying the full log.

## Tech Stack

- **.NET 8 / C# console app**
- **Plain text file storage** (`records.txt`) — no database
- **Docker** — a `Dockerfile` is included for containerized builds/runs

## How It Works

Every action (adding books to stock, or borrowing copies) is recorded as a pipe-delimited line appended to `records.txt`:

```
BookName|Author|Quantity|Date|Type
```

where `Type` is either `ADD` or `BORROW`. There are no "update" or "delete" operations — the current available quantity for a given book/author pair is always computed by summing all `ADD` entries and subtracting all `BORROW` entries from the log.

## Architecture

- **`Operation`** — abstract base class (`BookName`, `Author`, `Quantity`, `Date`, `Type`, and an abstract `ToFileString()`)
- **`AddOperation`** / **`BorrowOperation`** — concrete operation types that format themselves for the log file
- **`OperationType`** — enum: `ADD`, `BORROW`
- **`FileService`** — reads/appends lines to `records.txt`
- **`Program`** — console menu and all business logic (stock calculation, borrowing flow, history, statistics)

## Features (Console Menu)

1. **Show books** — current computed stock for every book (sum of `ADD` minus `BORROW` from the log)
2. **Add book** — logs an `ADD` entry (name, author, quantity)
3. **Borrow book** — shows only books with available stock, lets you pick one and a quantity (validated against availability), then logs a `BORROW` entry
4. **Show history** — prints every raw log line (the full operation history)
5. **Monthly stats** — total quantity added, total borrowed, total number of operations, and whether the library "grew" or "shrank" overall (added vs. borrowed)
0. **Exit**

## Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

## Getting Started

1. **Clone the repository:**

   ```bash
   git clone https://github.com/Leyla-Agabalayeva/LibraryAppDZ.git
   cd LibraryAppDZ
   ```

2. **Run the app:**

   ```bash
   dotnet run
   ```

3. **(Optional) Run with Docker:**

   ```bash
   docker build -t libraryappdz .
   docker run -it libraryappdz
   ```

4. Use the on-screen numeric menu: add some books first (option `2`), then you can borrow them (option `3`).

## Project Structure

```
LibraryAppDZ/
├── Program.cs           # Console menu and all business logic
├── Operation.cs          # Abstract base class for a logged operation
├── AddOperation.cs       # ADD operation type
├── BorrowOperation.cs    # BORROW operation type
├── OperationType.cs      # ADD/BORROW enum
├── FileService.cs        # Read/append helper for records.txt
├── Dockerfile
└── LibraryApp.sln
```

## Notes

- `records.txt` is created in the app's working directory on first use and grows indefinitely — there's no compaction, so stock is recalculated by replaying the entire history on every read.
- "Statistics" here means totals across the *entire* log, not per calendar month, despite the menu label "Monthly stats".
- A book is matched by exact `Name` + `Author` pair; inconsistent capitalization or spelling between entries will be treated as different books.

## Author

[Leyla Agabalayeva](https://github.com/Leyla-Agabalayeva)
