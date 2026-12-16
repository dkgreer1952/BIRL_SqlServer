
# BIRL_SqlServer

## Book Inventory and Reading List

*SQL Server implementation*

> BIRL was designed for [SQL Server Express](https://www.microsoft.com/en-us/download/details.aspx?id=108836). It should work with other versions of SQL Server or even LocalDB (not tested).
___
### BIRL is a web-based application for inventorying and tracking books in a personal library.  It can accommodate multiple users, providing data isolation within a single database.  

### In addition to this project, you will need the [BIRL_Lib](https://github.com/dkgreer1952/BIRL_Lib) , and the [Common](https://github.com/dkgreer1952/Common) project. All three projects should be located at the same hierarchy in your development environment.  e.g.:  
	  Code\BIRL_SqlServer
	  Code\BIRL_Lib
	  Code\Common
### BIRL is implemented as a .NET 11 Razor Pages application, using the Entity Framework Core ORM to access a SQL Server database.  The BIRL_SqlServer project contains the database context and entity classes, as well as the SQL Server database creation script. This is a database-first design and is not intended to be migrated.

### The UI relies on the Bootstrap 5 framework, and the Font Awesome 6.4.2 icon library. See the Installation section below for instructions on how to install these libraries.

### The UI experience is enhanced significantly by TypeScript/JavaScript, working in conjunction with C# Minimal APIs to provide a responsive, interactive experience.

### BIRL security is based on ASP.NET Core Identity.  The application supports multiple users, with data isolation provided by a OwnerId column in each table.  Each user can only see and manipulate their own data.

## Installation
1. Install the BIRL_Lib and Common projects, as described above.
2. Install the BIRL_SqlServer project.
3. Install the Bootstrap 5 framework and Font Awesome 6.4.2 icon library under wwwroot/lib/bootstrap and wwwroot/lib/fonts, respectively by right-clicking libman.json in Visual Studio and selecting "Restore Client-Side Libraries".
4. Assuming you have SQL Server installed, run the BIRL.sql script to create the database and tables.  The script will create a database named BIRL, and will create the tables with the appropriate columns and constraints.
5. Using SQL Server Management Studio, create a new login for the application, and grant it access to the BIRL database.  The login name and password must match the values in the appsettings.json file. Edit the appsettings.json file (and its environment derivatives):  
	
		"ConnectionStrings": {  
			"SQLContext": "Data Source=localhost\\SQLEXPRESS;Initial Catalog=BIRL; User=<your login id>;Password=<your password>; connection timeout = 30; TrustServerCertificate=true;"  
		}  

	to reflect the login id and password you created.
6. Prepare the database to support the Identity system. In Visual Studio, open the Package Manager Console and select the BIRL_SqlServer project as the Default Project.  Then run the following command to create the Identity tables in the BIRL database:
	- Add-Migration CreateIdentitySchema
	- Update-Database -Context BIRLSecurityContext

### You should now be able to build and run the application.

## Initial user configuration
- The first time you run the application, a default user (**BIRLAdmin**) will be created automatically. The initial password for this user is located in Program.cs
- You can use this user to log in and configure additional users and settings from the landing page "User Administration" link.  BIRLAdmin is granted the <u>Administrators</u> role, which allows it to create additional users and assign roles to them.
- **You should change the default password for the BIRLAdmin user immediately** after logging in for the first time.  You can do this from the "User Administration" page, by clicking on the user name to edit it, and entering and confirming a new password.
- BIRLAdmin is not intended for use as a regular user.  **You should create a new user for your own use**, and optionally assign it an <u>Administrators</u> or <u>Managers</u> role.  The BIRLAdmin user should only be used for administrative purposes.
	- Normal users should have neither the <u>Administrators</u> nor <u>Managers</u> role, and will only be able to view and manipulate their own data.  They will not have access to the "User Administration" page.
- Only <u>Administrators</u> will have access to the "User Administration" page.
- <u>Managers</u> will have access to see and edit other users' data via a Data Owner selection drop-down on the landing page, but will not have access to the "User Administration" page.
- When a user is added, the database will be seeded with an initial set of book lists and genres for that user.  These lists and genres can be subsequently modified or deleted by the user. They can be assigned to books in the user's library, and can be used to filter the book list on the books page.
