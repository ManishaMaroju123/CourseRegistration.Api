# Setup and Testing

## Prerequisites

- .NET 10 SDK

Open PowerShell in the folder containing `CourseRegistration.Api.csproj`.

## Restore and build

```powershell
dotnet restore .\CourseRegistration.Api.csproj
dotnet build .\CourseRegistration.Api.csproj
```

## Run the API

```powershell
dotnet run --launch-profile http
```

The HTTP launch profile opens Swagger UI automatically. If it does not, browse to:

```text
http://localhost:5211/swagger
```

Stop the API with `Ctrl+C`. Offering and enrollment state is held in memory and resets when the process restarts.

## Run the tests

From the same project folder:

```powershell
dotnet test .\CouseRegistration.Test\CouseRegistration.Test.csproj --logger "console;verbosity=normal"
```

The command restores and builds the test project and its API project reference, then runs the tests. The suite covers capacity, duplicate enrollment requests, FIFO promotion, prerequisite eligibility, invalid and unknown IDs, repeated drops, and concurrent enrollment requests.

If execution is blocked with Windows Application Control error `0x800711C7`, the machine's policy is preventing the .NET assembly from running; use an organization-approved development environment or contact the administrator.

See [AI_USAGE.md](./AI_USAGE.md) for the AI-assisted engineering activity and verification record.
