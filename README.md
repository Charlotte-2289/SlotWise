# SlotWise

**A Resource Reservation Management System**

SlotWise is a resource reservation management system designed to simplify how users discover resources, check availability and manage reservations. It provides a centralized platform where users can browse available resources and make reservations, while administrators manage resources, categories and availability schedules.

## Technology Stack

### Backend
- C#
- ASP.NET Core Web API (.NET 10)
- Entity Framework Core
- Microsoft SQL Server
- RESTful API architecture
- JWT Authentication

### Frontend
- React 18
- TypeScript
- React Router
- HTML5
- CSS3

## Project Structure

```text
Slotwise/
│
├── SlotWiseAPI/
│   ├── Controllers/
│   ├── Data/
│   ├── Dtos/
│   ├── Migrations/
│   ├── Models/
│   ├── Services/
│   ├── Program.cs
│   └── SlotWiseAPI.csproj
│
├── slotwiseclient/
│   ├── public/
│   ├── src/
│   │   ├── Components/
│   │   ├── Pages/
│   │   └── Styles/
│   ├── package.json
│   └── tsconfig.json
│
├── .gitignore
└── README.md
```

## Core Features

### 1. User Authentication
- User registration and login.
- JWT-based authentication.
- Secure access to protected API endpoints.

### 2. Resource Management
- Create and manage resources.
- Store resource details, including name, description, location and capacity.
- Manage resource statuses.
- Search and browse available resources.

### 3. Resource Category Management
- Create and manage resource categories.
- Organize resources by category.
- Select existing categories when creating resources.

### 4. Resource Availability Management
- Configure availability schedules for resources.
- Define opening and closing times for different days.
- Retrieve availability schedules for individual resources.

### 5. Reservation Management
- Create reservations for resources.
- View reservation information.
- Update and manage existing reservations.
- Track reservation statuses.

## Architecture

SlotWise follows a three-tier architecture:

1. **Presentation Layer:** The React frontend provides the user interface and communicates with the backend.
2. **Business Logic Layer:** ASP.NET Core services handle application logic, validation and reservation-related operations.
3. **Data Access Layer:** Entity Framework Core manages database operations and communicates with SQL Server.

The frontend communicates with the backend through RESTful HTTP endpoints.

## Database

SlotWise uses Microsoft SQL Server for persistent data storage, with Entity Framework Core handling database operations.

The main entities include:

- User
- Resource
- Resource Category
- Resource Availability
- Reservation

Database migrations are managed through Entity Framework Core.

## Getting Started

### Prerequisites

Install the following:

- .NET 10 SDK
- Node.js and npm
- Microsoft SQL Server
- SQL Server Management Studio (SSMS)
- Visual Studio or Visual Studio Code

### 1. Clone the Repository

```bash
git clone https://github.com/Charlotte-2289/SlotWise.git
cd SlotWise
```

### 2. Configure the Backend

Navigate to the API directory:

```bash
cd SlotWiseAPI
```

Restore the project dependencies:

```bash
dotnet restore
```

Configure your SQL Server connection string in `appsettings.json` or through an appropriate environment-specific configuration.

Configure the JWT settings using .NET User Secrets:

```bash
dotnet user-secrets init
dotnet user-secrets set "Jwt:Key" "YOUR_SECRET_KEY"
```

Also configure the JWT issuer and audience to match the application's settings.

Apply database migrations:

```bash
dotnet ef database update
```

Run the backend:

```bash
dotnet run
```

### 3. Configure the Frontend

Open another terminal and navigate to the client directory:

```bash
cd slotwiseclient
```

Install the dependencies:

```bash
npm install
```

Configure the frontend API base URL to point to your running backend.

Start the React development server:

```bash
npm start
```

The frontend will normally be available at:

```text
http://localhost:3000
```

## Security

- JWT authentication for protected endpoints.
- Password hashing for user credentials.
- Sensitive configuration managed outside committed source files.
- Server-side validation of incoming requests.

## Future Improvements

Potential areas for future development include:

- Automated reservation conflict detection.
- Email notifications for reservation updates.
- Deployment to a cloud hosting platform.

## License

This project is available for educational and portfolio purposes. See the repository for licensing information.
