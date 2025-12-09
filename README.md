# Hangfire POC

This is a proof-of-concept project demonstrating the use of Hangfire in a .NET application.

## Getting Started

### Prerequisites

*   [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) or later.
*   A running SQL Server instance.

### Installation

1.  Clone the repository.
2.  Update the connection string in `appsettings.json` to point to your SQL Server instance.
3.  Restore the .NET dependencies:
    ```bash
    dotnet restore
    ```

## Running the application

To run the application, execute the following command:

```bash
dotnet run
```

The application will start, and you can access the Hangfire dashboard at `/hangfire`.
