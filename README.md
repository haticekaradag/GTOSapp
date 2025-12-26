# GTOS – Game Tournament Organizer System

## Project Description
GTOS is a desktop database application developed as a course project for the Computer Engineering Department.
The system manages games, tournaments, teams, players, matches, and match results.

The application is built using:
- MS SQL Server 2022 Developer Edition
- Entity Framework (Database First)
- LINQ
- Windows Forms (.NET)

---

## Features
- CRUD operations (Create, Read, Update, Delete) for all entities
- Entity Framework ORM with EDMX model
- LINQ-based database queries
- Dashboard with statistical charts
- Relational database with primary and foreign keys
- Cascading delete support
- Clean and modular form-based UI

---

## Entities
- Game
- Tournament
- Team
- Player
- Match
- Result (Weak Entity)

---

## Database
- MS SQL Server 2022
- Database First approach
- Auto-increment primary keys
- Foreign key constraints
- Views and indexes
- Triggers for last modified timestamps

---

## Technologies Used
- C#
- .NET Framework
- Windows Forms
- Entity Framework 6
- LINQ
- MS SQL Server Management Studio

---

## How to Run
1. Open the solution file (`.sln` or `.slnx`) in Visual Studio 2022
2. Make sure MS SQL Server is running
3. Check `App.config` connection string
4. Build and run the project

---

## Notes
- This project is developed for educational purposes.
- The EDMX file is included and must not be deleted.

