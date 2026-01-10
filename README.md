# Community Event System

Community Event Management System in Blazor framework as the project of CET254 - Advanced Programming - ISMT College, affiliated via Sunderland University, UK.

A Blazor Web App for managing community events, blogs, and participants.

## Project Structure

- **CommunityEventSystem**: The main Blazor web application.
- **CommunityEventSystem.Tests**: The NUnit test project containing 27 automated tests.

## How to Run the Application

1. Open a terminal in the `CommunityEventSystem` folder.
2. Run the command:
   ```powershell
   dotnet run
   ```
3. Open your browser to `http://localhost:5160`.

## How to Run Tests

1. Open a terminal in the **root** folder or `CommunityEventSystem.Tests` folder.
2. Run the command:
   ```powershell
   dotnet test CommunityEventSystem.Tests
   ```
   _(Or just `dotnet test` if you are already inside the Tests folder)_

## Test Coverage

The project includes **27 Tests** covering:

- **Algorithms**: Merge Sort, Weighted Search.
- **Services**: Event, Blog, Venue, Participant, Activity Management.
- **Validation**: Model constraints (Email, Required).
- **Authentication**: UserSession logic.
- **Dashboard**: Aggregation and counting logic.

## Demo Credentials

### Admin Login

- **Email**: `admin@community.com`
- **Password**: `admin`

### Participant Login

- **Email**: `user@community.com`
- **Password**: `123456789`
