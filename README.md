Campus Events Management System (CEMS)
Course Project #1 — ASP.NET Core MVC application.

## Prerequisites

     - .NET 10 SDK
     - SQL Server Express / LocalDB
     - Entity Framework Core
     ## Build
     Run from the solution folder:
      dotnet build
    	## Run
    	 dotnet run --project src/CampusEvents
    	 ## Test
    	 dotnet test
    	  ## Implemented Features
    		### Public Event Catalog
    		- Browse published events
    		- Search events
    		- Filter by category
    		- Pagination
    		### Authentication
    		- User registration
    		- User login
    		- User logout
    		- Participant area
    		### Organizer Features
    		- Create events
    		- Edit events
    		- Publish events
    		- Cancel events
    		- Delete events
    		 - Manage owned events
    		 - View participant registrations
    		 ### Participant Features
    		 - Register for events
    		 - Cancel registrations
    		 - View registration history
    		 - Capacity tracking
    		 ### Administration
    		 - View all events
    		 - Cancel published events
    		 - Manage organizer membership
    		 - Manage categories
    		 - View participant registrations
    		 ## Data Integrity
    		 - Category uniqueness enforced
    		 - Registration duplication prevented
    		 - Capacity validation enforced
    		 - Ownership validation enforced
    		 ## Documentation See:
    		 - docs/Project1-Traceability.md
    		  - docs/Production-Readiness.md
