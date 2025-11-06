# 🧭 MiniDashboard

**Status:** ✅ Ready for submission (all unit & integration tests pass locally)

MiniDashboard is a sample solution demonstrating a clean architecture .NET 8 application with:
- **ASP.NET Core Web API**
- **WPF Desktop Client**
- **Unit, Integration, and UI Tests**

It showcases modern development practices such as domain-driven design, layered architecture, and automated testing.

---

## 📁 Project Structure

| Project | Description |
|----------|--------------|
| **MiniDashboard.Api** | ASP.NET Core Web API |
| **MiniDashboard.App** | WPF client application |
| **MiniDashboard.Domain / Application / Infrastructure** | Core business logic, CQRS handlers, and data persistence |
| **MiniDashboard.Tests** | Unit tests |
| **MiniDashboard.IntegrationTests** | Integration tests (in-memory web host) |
| **MiniDashboard.UITests** | UI tests (WinAppDriver + Appium, optional) |

---

## 🧩 Table of Contents

- [Prerequisites](#prerequisites)
- [Getting Started](#getting-started)
- [Build](#build)
- [Run the Application Locally](#run-the-application-locally)
- [Run Tests](#run-tests)
  - [Unit Tests](#unit-tests)
  - [Integration Tests](#integration-tests)
  - [UI Tests (Optional)](#ui-tests-optional)
- [Scripts](#scripts)
- [CI / GitHub Actions Example](#ci--github-actions-example)
- [Troubleshooting](#troubleshooting)
- [Contributing](#contributing)
- [License & Contact](#license--contact)

---

## ⚙️ Prerequisites

- [.NET 8 SDK or later](https://dotnet.microsoft.com)
- **Windows OS** (required for WPF app and UI tests)
- (Optional for UI tests)
  - **WinAppDriver** (Typical install paths:)
    - `C:\Program Files (x86)\Windows Application Driver\WinAppDriver.exe`
    - `C:\Program Files\Windows Application Driver\WinAppDriver.exe`
  - **Appium / Selenium** packages (already referenced in `MiniDashboard.UITests.csproj`)

---

## 🚀 Getting Started

```powershell
# Clone the repository
git clone https://github.com/techiekuldeep/MiniDashboard-Kuldeep.git
cd MiniDashboard-Kuldeep

# Restore and build
dotnet restore
dotnet build -c Debug
```

---

## 🏗️ Build

From the repository root:
```powershell
dotnet restore
dotnet build -c Debug
```

---

## 🧪 Run the Application Locally

### Run the API
```powershell
cd .\MiniDashboard.Api\
dotnet run -c Debug
```

*(Integration tests start an in-memory host automatically, but you can run the API manually for manual verification.)*

### Run the WPF Client
After building the solution:
```text
MiniDashboard.App\bin\Debug\net8.0-windows\MiniDashboard.App.exe
```

Or run via Visual Studio / JetBrains Rider by launching the **MiniDashboard.App** project.

---

## 🧾 Run Tests

All tests can be executed using `dotnet test`.  
Ensure you’ve already built the solution (`dotnet build -c Debug`).

### ✅ Unit Tests
```powershell
dotnet test .\MiniDashboard.Tests\ -c Debug --no-build --no-restore
```

### 🧩 Integration Tests
Integration tests spin up an in-memory API host to validate API behavior:
```powershell
dotnet test .\MiniDashboard.IntegrationTests\ -c Debug --no-build --no-restore
```

### 💻 UI Tests (Optional)
These use **WinAppDriver + Appium** to automate the WPF client.

**Requirements:**
- Running on Windows
- WinAppDriver installed and started on port `4723`
- Built WPF executable in `bin\Debug\<tfm>\`

#### Start WinAppDriver:
```powershell
Start-Process -FilePath "$env:ProgramFiles(x86)\Windows Application Driver\WinAppDriver.exe" -ArgumentList "4723"
# or
Start-Process -FilePath "$env:ProgramFiles\Windows Application Driver\WinAppDriver.exe" -ArgumentList "4723"
```

#### Run UI Tests:
```powershell
dotnet test .\MiniDashboard.UITests\ -c Debug --no-build --no-restore --logger:"console;verbosity=detailed"
```

---

## 🧰 Scripts

You can add helper scripts under `scripts\` for convenience.

### `scripts\run-non-ui-tests.ps1`
Run only unit + integration tests:
```powershell
dotnet restore
dotnet build -c Debug
dotnet test .\MiniDashboard.Tests\ -c Debug --no-build --no-restore
dotnet test .\MiniDashboard.IntegrationTests\ -c Debug --no-build --no-restore
exit $LASTEXITCODE
```

### `scripts\run-all-tests.ps1`
Run all tests (including UI, if supported):
```powershell
dotnet restore
dotnet build -c Debug
Start-Process -FilePath "$env:ProgramFiles(x86)\Windows Application Driver\WinAppDriver.exe" -ArgumentList "4723" -ErrorAction SilentlyContinue
dotnet test .\MiniDashboard.Tests\ -c Debug --no-build --no-restore
dotnet test .\MiniDashboard.IntegrationTests\ -c Debug --no-build --no-restore
dotnet test .\MiniDashboard.UITests\ -c Debug --no-build --no-restore --logger:"console;verbosity=detailed"
exit $LASTEXITCODE
```

---

## ⚙️ CI / GitHub Actions Example

If CI runners don’t support Windows UI automation, run only **unit & integration tests**.

**Example workflow:** `.github/workflows/dotnet-tests.yml`

```yaml
name: .NET Tests

on: [push, pull_request]

jobs:
  build-and-test:
    runs-on: windows-latest

    steps:
      - uses: actions/checkout@v4

      - name: Setup .NET
        uses: actions/setup-dotnet@v3
        with:
          dotnet-version: '8.0.x'

      - name: Restore & Build
        run: dotnet restore && dotnet build -c Debug

      - name: Run unit tests
        run: dotnet test .\MiniDashboard.Tests\ -c Debug --no-build --no-restore

      - name: Run integration tests
        run: dotnet test .\MiniDashboard.IntegrationTests\ -c Debug --no-build --no-restore

      # Skip UI tests unless a Windows runner with WinAppDriver is available
```

---

## 🧯 Troubleshooting

| Issue | Resolution |
|-------|-------------|
| **"No test is available" for `MiniDashboard.UITests`** | Ensure project TFM is `net8.0-windows` or `net8.0-windows7.0`. Verify Appium/Selenium references and that WinAppDriver is running. |
| **WinAppDriver connection errors** | Confirm WinAppDriver is running on `http://127.0.0.1:4723`. Check firewall and port availability. |
| **Integration tests failing** | Review test logs (integration tests output API logs). Ensure no other process is using test ports. |

---

## 🤝 Contributing

1. Fork the repository.
2. Create a feature branch.
3. Add or update unit/integration tests.
4. Submit a pull request.
5. Update `README.md` if setup or usage changes.

---

## 📜 License & Contact

**License:** Add your project license (e.g., MIT) at repository root as `LICENSE`.

**Repository Owner:** [techiekuldeep](https://github.com/techiekuldeep)  
**Repository URL:** [https://github.com/techiekuldeep/MiniDashboard-Kuldeep.git](https://github.com/techiekuldeep/MiniDashboard-Kuldeep.git)

For questions, please open an issue in the repository.
