# Setup

## Folders

### Project.Main

```sh
❯ dotnet new sln
The template "Solution File" was created successfully.
```

```sh
❯ dotnet new web -n Project.Main
The template "ASP.NET Core Empty" was created successfully.

Processing post-creation actions...
Restoring C:\Projects\learning\learning-dot-net-63af31dc\Project.Main\Project.Main.csproj:
Restore succeeded.

❯ dotnet sln add Project.Main/Project.Main.csproj
Project `Project.Main\Project.Main.csproj` added to the solution.
```

### Project.Tests

```sh
❯ dotnet new xunit -n Project.Tests
The template "xUnit Test Project" was created successfully.

Processing post-creation actions...
Restoring C:\Projects\learning\learning-dot-net-63af31dc\Project.Tests\Project.Tests.csproj:
Restore succeeded.

❯ dotnet sln add Project.Tests/Project.Tests.csproj
Project `Project.Tests\Project.Tests.csproj` added to the solution.
```

### Entities

```sh
❯ dotnet new console -n Entities
The template "Console App" was created successfully.

Processing post-creation actions...
Restoring C:\Projects\learning\learning-dot-net-63af31dc\Entities\Entities.csproj:
Restore succeeded.

❯ dotnet sln add Entities/Entities.csproj
Project `Entities\Entities.csproj` added to the solution.
```

### ServiceContracts

```sh
❯ dotnet new console -n ServiceContracts
The template "Console App" was created successfully.

Processing post-creation actions...
Restoring C:\Projects\learning\learning-dot-net-63af31dc\ServiceContracts\ServiceContracts.csproj:
Restore succeeded.

❯ dotnet sln add ServiceContracts/ServiceContracts.csproj
Project `ServiceContracts\ServiceContracts.csproj` added to the solution.
```

#### Example

```sh
dotnet add ServiceContracts/ServiceContracts.csproj reference Entities/Entities.csproj
```

### Services

```sh
❯ dotnet new console -n Services
The template "Console App" was created successfully.

Processing post-creation actions...
Restoring C:\Projects\learning\learning-dot-net-63af31dc\Services\Services.csproj:
Restore succeeded.

❯ dotnet sln add Services/Services.csproj
Project `Services\Services.csproj` added to the solution.
```

## Scalar

```sh
❯ dotnet add Project.Main/Project.Main.csproj package Scalar.AspNetCore
info : X.509 certificate chain validation will use the default trust store selected by .NET for code signing.
info : X.509 certificate chain validation will use the default trust store selected by .NET for timestamping.
info : Adding PackageReference for package 'Scalar.AspNetCore' into project 'Project.Main/Project.Main.csproj'.
info :   GET https://api.nuget.org/v3/registration5-gz-semver2/scalar.aspnetcore/index.json
....
....
....
info : Package 'Scalar.AspNetCore' is compatible with all the specified frameworks in project 'Project.Main/Project.Main.csproj'.
info : PackageReference for package 'Scalar.AspNetCore' version '2.14.11' added to file 'C:\Projects\learning\learning-dot-net-63af31dc\Project.Main\Project.Main.csproj'.
info : Writing assets file to disk. Path: C:\Projects\learning\learning-dot-net-63af31dc\Project.Main\obj\project.assets.json
log  : Restored C:\Projects\learning\learning-dot-net-63af31dc\Project.Main\Project.Main.csproj (in 817 ms).
```

`Program.cs`

```cs
using Scalar.AspNetCore; // add this

// ...

if (app.Environment.IsDevelopment())
{
    app.MapScalarApiReference(); // add this
    //...
}
```

## TailwindCSS

```sh
❯ cd Project.Main/

❯ npm init -y
Wrote to C:\Projects\learning\learning-dot-net-63af31dc\Project.Main\package.json:

{
  "name": "project.main",
  "version": "1.0.0",
  "description": "",
  "main": "index.js",
  "scripts": {
    "test": "echo \"Error: no test specified\" && exit 1"
  },
  "keywords": [],
  "author": "",
  "license": "ISC",
  "type": "commonjs"
}
```

```sh
yarn add -D tailwindcss
```

Create a file `wwwroot/css/main.css`.

```css
@import "tailwindcss";

@source "../../**/*.cshtml";
@source "../../**/*.razor";
```

Include stylesheet in `Pages/Shared/_Layout.cshtml`.

```cs
<link href="/css/main.css" rel="stylesheet">
```

## Entity Framework

### Local DB

Note: Microsoft SQL Server Local DB has issues on Windows 11, see [issue](https://learn.microsoft.com/en-us/troubleshoot/sql/database-engine/database-file-operations/troubleshoot-os-4kb-disk-sector-size?tabs=registry-editor). Use Docker instead.

Install [SQL Server 2025 Express](https://www.microsoft.com/en-us/sql-server/sql-server-downloads).

1. Go to the Microsoft SQL Server Downloads page.
2. Scroll down to the "Express" edition and click Download now.
3. Run the installer.
4. Crucial Step: Choose "Download Media".
5. Select the LocalDB package (it’s a small .msi file, around 50-60MB).
6. Once the .msi is downloaded, run it to finish the installation.

#### Error Log

```
C:\Users\user\AppData\Local\Microsoft\Microsoft SQL Server Local DB\Instances\MSSQLLocalDB
```

### Migration

```sh
dotnet add Entities/Entities.csproj package Microsoft.EntityFrameworkCore
dotnet add Entities/Entities.csproj package Microsoft.EntityFrameworkCore.SqlServer
dotnet add Entities/Entities.csproj package Microsoft.EntityFrameworkCore.Design
```

```sh
dotnet add Project.Main/Project.Main.csproj package Microsoft.EntityFrameworkCore
dotnet add Project.Main/Project.Main.csproj package Microsoft.EntityFrameworkCore.SqlServer
dotnet add Project.Main/Project.Main.csproj package Microsoft.EntityFrameworkCore.Design
```

```sh
dotnet add Project.Tests/Project.Tests.csproj package Microsoft.EntityFrameworkCore.InMemory

```

| Visual Studio (PMC)   | VS Code (Terminal)               |
| --------------------- | -------------------------------- |
| Add-Migration Initial | dotnet ef migrations add Initial |
| Update-Database       | dotnet ef database update        |
| Remove-Migration      | dotnet ef migrations remove      |

```sh
❯ dotnet tool install --global dotnet-ef
You can invoke the tool using the following command: dotnet-ef
Tool 'dotnet-ef' (version '10.0.8') was successfully installed.
```

`Entities.csproj`

```xml
<ItemGroup>
  <!-- ... -->
  <None Update="Assets\*.json">
    <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
  </None>
</ItemGroup>
```

```sh
dotnet ef migrations add Initial --project Entities/Entities.csproj --startup-project Project.Main/Project.Main.csproj
```

```sh
dotnet ef database update --project Entities/Entities.csproj --startup-project Project.Main/Project.Main.csproj
```
