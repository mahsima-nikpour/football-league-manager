# League Tournament Manager

A Windows Forms application for managing football league tournaments with team registration, match scheduling, result tracking, and automatic ranking.

## Features

-Team Management: Add and register league teams
-Random Draw: Generate random match fixtures between registered teams
-Match Scheduling: Set match dates for each fixture
-Result Recording: Record match results (scores)
-Automatic Ranking: View team rankings based on match results

## How It Works

1. **Register Teams** - Enter team names to register them in the league
2. **Generate Fixtures** - Click the draw button to randomly pair teams for matches
3. **Schedule Matches** - Enter match dates manually in the **required format**
4. **Record Results** - Input match scores after games are played
5. **View Rankings** - Check the automatically calculated team standings

## Technical Details

- Platform: .NET Framework 4.7.2
- Language: C#
- UI Framework: Windows Forms (WinForms)
- DataBase: SQL Server

## Installation

### 0. Clone the repository

### 1. Database Setup
1. Open **SQL Server Management Studio (SSMS)**.
2. Locate the database script file (`FootBallDB.sql`) in the root directory of this project.
3. Open and **Execute** the script in SSMS to create the `FootBallDB` database along with its tables and initial data.

### 2. Configuration
1. Open the solution in **Visual Studio**.
2. Open the `App.config` file.
3. Verify or update the `Data Source` in the connection string to match your local SQL Server instance name (default is `.` or `localhost`).

```xml
<connectionStrings>
    <add name="MyDbConnection" 
         connectionString="Data Source=.;Initial Catalog=FootBallDB;Integrated Security=true" 
         providerName="System.Data.SqlClient" />
</connectionStrings>

"You can use the following default credentials to log into the application:"
"Username: Mahsima"
"Password: 12345678"

(Note: Update or replace these in your database as needed.)