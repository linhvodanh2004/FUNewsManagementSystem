# FUNewsManagementSystem

**FUNewsManagementSystem** is a web-based application for managing news articles, categories, and user accounts, built with **ASP.NET Core**.

---

## 🧰 Prerequisites

Before you begin, ensure you have the following installed on your system:

- [.NET 8 SDK](https://dotnet.microsoft.com/download) (or the version matching the project)
- Microsoft SQL Server (Express, Developer, or any other edition)
- A code editor or IDE such as **Visual Studio 2022** or **Visual Studio Code**
- SQL Server Management Studio (**SSMS**) or another database management tool

---

## ⚙️ Configuration and Setup

Follow these steps to configure and run the project locally.

### 1. Database Setup

A SQL script is included in the project to set up the necessary database, tables, and initial data.

1. Open **SQL Server Management Studio (SSMS)** and connect to your local SQL Server instance.  
2. Open a **New Query** window.  
3. Locate the database script file (e.g., `FUNewsManagement.sql`) in the `DataAccess` folder.  
4. Copy the contents of the script and paste them into the query window (or open it directly in SSMS).  
5. Execute the script — this will create the **FUNewsManagement** database and all required tables.

---

### 2. Update Connection String

You must update the application's connection string to point to your local database instance.

1. In the **Presentation** project, open the file:  `appsettings.json`
2. Locate the `ConnectionStrings` section.  
3. Modify the `DBContext` connection string with your SQL Server credentials.  
Pay special attention to `Data Source` (your server name), `User ID`, and `Password`.

**Example:**

```json
{
    "Logging": {
        "LogLevel": {
            "Default": "Information",
            "Microsoft.AspNetCore": "Warning"
        }
    },
    "AllowedHosts": "*",
    "ConnectionStrings": {
        "DBContext": "Data Source=localhost;Initial Catalog=FUNewsManagement;User ID=YOUR_USER;Password=YOUR_PASSWORD;TrustServerCertificate=True"
    },
    "DefaultAdminCredentials": {
        "AccountEmail": "admin@FUNewsManagementSystem.org",
        "AccountPassword": "@@abc123@@"
    }
}

```
Note: Replace YourStrongPassword123 with your actual SQL Server password or use Integrated Security if preferred.

### 3. Restore Dependencies

Open a terminal or command prompt in the root directory of the solution and run:
```bash
dotnet restore
```
If you are using Visual Studio, it will automatically restore all NuGet packages when you build the solution.

▶️ Running the Application

Once the configuration is complete, you can run the application using one of the following methods.

`Option 1`: Using the .NET CLI

- Navigate to the Presentation project folder: 
```bash
cd Presentation
```

- Run the application:
```bash
dotnet run
```

- The application will be available at:

`https://localhost:7189`
or
`http://localhost:5286`

(Ports will be shown in the terminal output.)

`Option 2`: Using Visual Studio

- Open the solution file FUNewsManagementSystem.sln in Visual Studio.

- Set the Presentation project as the startup project (it should be by default).

- Press F5 or click the green Run button to build and start the application.
Visual Studio will automatically open a browser window with the running site.

## 🧩 Project Structure

The solution follows a standard **3-tier architecture**:

| **Layer**        | **Description** |
|------------------|-----------------|
| **DataAccess**   | Contains the database context (`DbContext`), entity models, and data access logic. |
| **BusinessLogic** | Contains the business rules, interfaces, and service implementations that interact with the data layer. |
| **Presentation** | The ASP.NET Core MVC web application responsible for controllers, views, user input handling, and the application entry point. |

## 👥 User Roles & Login Credentials for Testing

The **FUNewsManagementSystem** includes three types of users — **Admin**, **Staff**, and **Lecturer** — each with specific permissions and features within the system.

---

### 🧑‍💼 Admin Account (Default)

- **Email:** `admin@FUNewsManagementSystem.org`  
- **Password:** `@@abc123@@`

#### 🔐 Permissions:
- Full system access
- Manage **accounts** (CRUD)
- Generate **reports** and statistics
- View all news articles and categories
- Cannot delete accounts that have created news articles

---

### 🧑 Staff Account

- **Example Email:** `SteveParis@FUNewsManagement.org`  
- **Password:** `@1`

#### 🛠 Permissions:
- Manage **categories** (CRUD)
  - Cannot delete a category if it’s used by existing news
- Manage **news articles** (CRUD)
  - Create, update, delete, search, and filter by date or status
  - Add or remove tags
  - Duplicate articles
- Manage **own profile**
- View **news history** created by themselves

---

### 👨‍🏫 Lecturer Account

- **Example Email:** `EmmaWilliam@FUNewsManagement.org`  
- **Password:** `@1`

#### 📖 Permissions:
- **Read-only** access
- Search and view **active** news articles (`NewsStatus = 1`)
- Cannot modify categories, tags, or news content

---

### 🧩 Role Summary

| Role      | Role ID | Description                                    | Permissions Summary                                                                 |
|------------|----------|-----------------------------------------------|--------------------------------------------------------------------------------------|
| **Admin**  | N/A      | Default account (from `appsettings.json`)     | Manage accounts, view reports, full access                                          |
| **Staff**  | 1        | Content and category manager                  | CRUD on categories and articles, manage tags, personal profile                      |
| **Lecturer** | 2      | Content consumer                              | Read-only access to published (active) articles                                     |

---

### 🪪 Notes

- **Admin credentials** are stored in `appsettings.json` under the section `"DefaultAdminCredentials"`.
- **Staff** and **Lecturer** accounts should be added manually in the **SystemAccount** table or created through the admin panel.
- When creating new accounts:
  - `AccountRole = 1` → Staff  
  - `AccountRole = 2` → Lecturer
- Accounts cannot be deleted if linked to any article (foreign key constraint with `NewsArticle.CreatedByID`).

---

✅ **Testing Tip:**  
To simulate a real workflow:
1. Log in as **Admin** → create Staff and Lecturer accounts.  
2. Log in as **Staff** → create categories and articles.  
3. Log in as **Lecturer** → view the published articles.

---

