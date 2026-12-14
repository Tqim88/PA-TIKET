# PA TIKET

PA TIKET is a desktop ticket reservation application built with Visual Basic .NET and Windows Forms. It is connected to MySQL/MariaDB and supports separate customer and administrator flows.

## Features

### Customer
- Register and log in
- Manage a user profile and profile image
- View available vehicles
- Create a ticket reservation
- View and print reservation details
- View account and travel information

### Administrator
- Log in with an administrator account
- Manage vehicles
- View registered customer accounts
- View customer reservations
- Print reports and reservation data

## Technologies

- Visual Basic .NET
- Windows Forms
- .NET Framework 4.6.1
- MySQL/MariaDB
- MySql.Data 6.10.9

## Project Structure

```text
PA-TIKET/
|-- PA VISUALLL/       # VB.NET application source code
|   |-- My Project/    # Assembly and application settings
|   |-- Resources/     # Project resource files
|-- Database/          # SQL database dump
|-- Gambar/            # Application and customer images
|-- PA VISUALLL.sln    # Visual Studio solution
|-- packages.config    # NuGet dependencies
|-- README.md
```

## Requirements

Before running the project, install:

- Visual Studio 2017 or newer
- .NET Framework 4.6.1 Developer Pack
- MySQL or MariaDB
- MySQL Connector/Net managed by the project package

## Installation

### 1. Clone the repository

```powershell
git clone https://github.com/Tqim88/PA-TIKET.git
cd PA-TIKET
```

### 2. Import the database

1. Open phpMyAdmin or MySQL Workbench.
2. Create a database named `db_tiket`.
3. Import:

```text
Database/db_tiket.sql
```

The SQL file creates the `users`, `datamobil`, and `pesanan` tables and includes a sample administrator account.

### 3. Configure the MySQL connection

The application currently uses this connection in `PA VISUALLL/Module1.vb`:

```vb
server=localhost;userid=root;password=;database=db_tiket
```

Change this string if your MySQL username, password, host, or database name is different.

### 4. Open and run the project

1. Open `PA VISUALLL.sln` in Visual Studio.
2. Restore NuGet packages.
3. Select `Debug` as the configuration.
4. Build the solution.
5. Press `F5` to run the application.

## Default Administrator Login

Use the sample account stored in the database:

```text
Username: admin
Password: admin123
```

Customer accounts can be created through the registration form.

## Image Files

Customer images are stored in the `Gambar` folder at runtime. The application creates a runtime image folder automatically if it does not exist.

Keep customer image filenames in the `Gambar` column of the `users` table. Do not include a full local filesystem path in the database value.

## Common Issues

### MySQL connection fails
- Confirm MySQL/MariaDB is running.
- Confirm `db_tiket` exists.
- Confirm the username, password, and server in `Module1.vb` are correct.
- Confirm the MySQL .NET connector package is restored.

### .NET Framework 4.6.1 is missing
Install the .NET Framework 4.6.1 Developer Pack or the equivalent targeting pack for Visual Studio.

### Image is not displayed
- Confirm the file exists in the application's runtime `Gambar` folder.
- Confirm the filename stored in the database matches the actual file name.

## Build

Build the project with Visual Studio or MSBuild:

```powershell
dotnet msbuild "PA VISUALLL.sln" /t:Build /p:Configuration=Debug
```

The build requires the .NET Framework 4.6.1 targeting pack.

## License

No license has been specified. Please add a license if the project is intended for public distribution.
