Event Registration System API

This is a simple backend API built using ASP.NET Core Web API and Entity Framework Core (Database First approach). The system allows users to create events, register for events, and manage registrations with proper validations and constraints.

📌 Project Overview

The main idea of this project is to manage event registrations while handling real-world constraints like limited seats, duplicate registrations, and event cancellations.

It focuses on:

API design
Database relationships
Data validation
Handling edge cases like overbooking and duplicate requests
⚙️ Technologies Used
ASP.NET Core Web API (.NET 10)
Entity Framework Core (Database First)
SQL Server
Swagger (API Testing)
LINQ
🗄️ Database Design

The project uses two main tables:

Events
Id (Primary Key)
Name (Unique)
TotalSeats
EventDate
Registrations
RegId (Primary Key)
UserName
RegisteredAt
IsCancelled
EventId (Foreign Key)

A unique constraint is applied on:
(UserName, EventId)
to prevent duplicate registrations.

🚀 Features
1. Create Event
Users can create new events with:

Event name
Total seats
Event date

Validations:
Event name must be unique
Total seats must be greater than 0
Event date must be in the future

2. Register User for Event
Users can register for an event by providing:
User name
Event ID

Rules:
A user cannot register twice for the same event
Registration fails if event is full
Duplicate requests are safely handled

3. View Events
Returns all events with:
Total registrations
Available seats
Event details

Supports:
Sorting by event date
Filtering upcoming events only
4. Cancel Registration

Users can cancel their registration.

Rules:
Registration is marked as cancelled (not deleted)
Cancelled users are not counted in active registrations
Seats become available again automatically
🔒 Important Features
Prevents overbooking using seat validation
Handles duplicate registrations using database constraints
Uses transactions to ensure data consistency
Maintains correct seat count at all times

📂 API Endpoints
Events
POST /api/event → Create event
GET /api/event → View all events
GET /api/event?upcomingOnly=true → View upcoming events
Registrations
POST /api/registration → Register user
DELETE /api/registration/{id} → Cancel registration
🧪 Testing
You can test all APIs using Swagger:

https://localhost:<port>/swagger
💡 Key Learning
This project helped me understand:

How real-world systems handle concurrency issues
Why database constraints are important
How to design clean REST APIs
How to manage relational data properly

📌 Note
This project is built for learning and assessment purposes. It focuses on clean API design and proper handling of edge cases rather than complex UI or frontend.
