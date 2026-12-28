# Event Management and Approval System

A desktop system for organizing public events (demonstrations) and getting them approved by the police.
Built as a high school software track project.

## How it works

1. An organizer creates an event request in the management application.
2. The request is sent through a WCF service to a separate approval database.
3. The approval application shows pending requests, and each one is approved or rejected.
4. The management application reads the decision and updates the event status.

## Structure

| Folder | Description |
|---|---|
| `Afgana` | WPF management application for managers, organizers and participants |
| `WcfServiceLibrary1` | WCF service and its host application (`MyHost`) |
| `Police` | WPF approval application |
| `database` | SQL scripts that create the two databases |

## Technologies

C#, .NET Framework, WPF (XAML), WCF, Entity Framework 6, LINQ, SQL Server (LocalDB)

## Main features

- Separate areas for managers, organizers and participants
- Event calendar with filtering by date, city and sector
- Event registration, comments and picture gallery
- Store with a shopping cart

## Running the project

1. Run `database/RozenbergDB.sql` and `database/PoliceDB.sql` on `(LocalDB)\MSSQLLocalDB`.
2. Open `WcfServiceLibrary1/WcfServiceLibrary1.sln` and run `MyHost`.
3. Open and run `Afgana/Afgana.sln` and `Police/Police.sln`.

The databases are created empty. Add at least one city and one sector before registering users.
The payment screen is a demonstration only and does not process payments.
