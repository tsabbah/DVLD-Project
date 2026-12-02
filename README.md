# DVLD — Driver & Vehicle Licensing Department System

A full desktop system for managing a driving licence department, built with **C#, Windows Forms and SQL Server** using a **3-tier architecture**. It covers the whole life of a driving licence: registering people, applying for a licence, scheduling and taking tests, issuing the licence, then renewing, replacing, detaining and releasing it, plus international licences.

## Project in numbers

| | |
|---|---:|
| Screens (Windows Forms) | **29** |
| Reusable User Controls | **10** |
| Business layer classes | **14** |
| Data access layer classes | **15** |
| Database tables | **14** |
| Business + data access methods | **~190** |
| SQL queries (parameterized, ADO.NET) | **~95** |
| Lines of C# written by hand (without designer code) | **~9,400** |
| Total lines of C# (with designer code) | **~21,600** |

## Features

**Login and users**
- Login screen with username and password, with active / inactive users
- Manage users: add, edit, delete, search and filter, plus change password
- Current user info and logout

**People**
- Manage people: add, edit, delete, search by National No or Person ID, filter the list
- Full personal details with nationality and a profile photo (saved to a local images folder)

**Local driving licence (first time)**
- New local driving licence application for one of 7 licence classes
- Three tests in order: **Vision → Written (theory) → Street (practical)**
- Schedule test appointments, take tests (pass/fail with notes) and retake failed tests with a retake application and fee
- Issue the driving licence once all tests are passed

**Licence services**
- Renew an expired licence
- Replace a lost or damaged licence
- Detain a licence with a fine, and release a detained licence
- Issue an international licence based on an active local licence
- Show licence details and a person's full licence history (local and international)

**Applications and settings**
- Manage all applications with their status (New, Cancelled, Completed), filter, cancel, delete and view details
- Manage application types and test types, including their fees
- Manage drivers

## Architecture

```
DVLD (Presentation Layer)  →  BusinessLayer  →  DataLayer  →  SQL Server (DVLD database)
   Windows Forms               business rules     ADO.NET
   29 forms + 10 controls      14 classes         15 classes
```

| Folder | Project | Responsibility |
|---|---|---|
| `DVLD/` | `DVLD.csproj` | Windows Forms UI: forms, reusable user controls, images |
| `BusinessLayer/` | `BussinesLayer.csproj` | Business objects such as `clsBusPerson`, `clsBusLicenses`, `clsBusTestAppointments`: validation, rules, add/update `Save()` |
| `DataLayer/` | `DataLayer.csproj` | Data access with parameterized SQL through `SqlConnection`, `SqlCommand`, `SqlDataReader` |
| `Database/` | `DVLD_Database.sql` | Script that creates the database, all tables and the base data |

The forms never touch the database directly; every call goes through the business layer.

## Database

14 tables: `People`, `Countries`, `Users`, `Applications`, `ApplicationTypes`, `LocalDrivingLicenseApplications`, `LicenseClasses`, `TestTypes`, `TestAppointments`, `Tests`, `Drivers`, `Licenses`, `DetainedLicenses`, `InternationalLicenses`.

## Technologies

- C# / .NET Framework 4.7.2
- Windows Forms (custom user controls, context menus, DataGridView filtering, ErrorProvider validation)
- ADO.NET with SQL Server
- 3-tier architecture

## How to run

1. **Create the database:** open `Database/DVLD_Database.sql` in SQL Server Management Studio and run it. It creates the `DVLD` database, all tables, and the base data: countries, application types, licence classes, test types and an admin user.
2. **Check the connection string** in `DataLayer/clsStringConnection.cs`. The default uses Windows authentication on the local server:

   ```
   Server=.; Database=DVLD; Integrated Security=True;
   ```

   For a named instance such as SQL Express, use `Server=.\SQLEXPRESS`.
3. Open `DVLD.sln` in Visual Studio and make sure **DVLD** is the startup project.
4. Press `F5` and log in with username **`admin`** and password **`1234`**.

> Person photos are copied to `C:\DVLD_Images`. The folder is created automatically the first time a photo is added.
