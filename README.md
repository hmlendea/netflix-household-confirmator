[![Donate](https://img.shields.io/badge/-%E2%99%A5%20Donate-%23ff69b4)](https://hmlendea.go.ro/funding)
[![Latest Release](https://img.shields.io/github/v/release/hmlendea/netflix-household-confirmator)](https://github.com/hmlendea/netflix-household-confirmator/releases/latest)
[![Build Status](https://github.com/hmlendea/netflix-household-confirmator/actions/workflows/dotnet.yml/badge.svg)](https://github.com/hmlendea/netflix-household-confirmator/actions/workflows/dotnet.yml)
[![Security Scan](https://github.com/hmlendea/netflix-household-confirmator/actions/workflows/security.yml/badge.svg)](https://github.com/hmlendea/netflix-household-confirmator/actions/workflows/security.yml)
[![License](https://img.shields.io/github/license/hmlendea/netflix-household-confirmator)](https://github.com/hmlendea/netflix-household-confirmator/blob/master/LICENSE)

# Netflix Household Confirmator

Netflix Household Confirmator is a .NET console application that monitors an IMAP inbox and automatically confirms Netflix household update requests through browser automation.

## 📑 Table of Contents

- [Table of Contents](#table-of-contents)
- [Capabilities](#capabilities)
- [Usage](#usage)
- [Known Limitations](#known-limitations)
- [System Requirements](#system-requirements)
- [Installation](#installation)
  - [Manual Installation](#manual-installation)
- [Configuration](#configuration)
  - [Configuration Files](#configuration-files)
  - [Settings](#settings)
  - [Reload Behaviour](#reload-behaviour)
  - [Secret Management](#secret-management)
- [Compatibility](#compatibility)
- [Integrations](#integrations)
- [Authentication and Authorisation](#authentication-and-authorisation)
- [Privacy and Data](#privacy-and-data)
  - [Data Locations](#data-locations)
- [Development](#development)
  - [Requirements](#requirements)
  - [Setup](#setup)
  - [Build](#build)
  - [Run](#run)
  - [Test](#test)
  - [Coverage](#coverage)
  - [Continuous Integration](#continuous-integration)
  - [Release](#release)
  - [Dependencies](#dependencies)
- [GitHub Actions](#️-github-actions)
- [Project Structure](#project-structure)
  - [Projects and Packages](#projects-and-packages)
  - [Directories](#directories)
- [Architecture](#architecture)
- [Security](#security)
- [Contributing](#contributing)
- [Project Engagement](#project-engagement)
- [License](#license)

## ✨ Capabilities

- Monitors an IMAP inbox continuously for recent Netflix household update messages
- Extracts confirmation URLs from matching email content
- Confirms household requests through headless browser automation
- Supports visible browser execution for diagnostics
- Prevents repeated processing of the identical email during a process session
- Records structured logs and optional crash screenshots

## 🚀 Usage

Complete the required values in [appsettings.json](NetflixHouseholdConfirmator/appsettings.json), then start the executable from its extracted directory:

```bash
./NetflixHouseholdConfirmator
```

On Windows, execute `NetflixHouseholdConfirmator.exe`. The application continues polling until the process is terminated.

## ⚠️ Known Limitations

- Only messages received after the application starts are eligible for processing
- Email detection depends upon the subject containing `How to update your Netflix Household`
- Confirmation depends upon the current Netflix page structure and configured browser selectors
- Browser automation failures are logged and swallowed; a success log entry does not prove that Netflix accepted the request

## 🖥️ System Requirements

| Component | Minimum | Recommended |
|-----------|---------|-------------|
| Linux | An `arm`, `arm64`, or `x64` host supported by a published release | N/A |
| macOS | An `arm64` or `x64` host supported by a published release | N/A |
| Windows | An `arm64` or `x64` host supported by a published release | N/A |
| Browser automation | A Selenium-compatible browser and corresponding WebDriver | N/A |
| Email service | An SSL/TLS IMAP mailbox that receives Netflix household update messages | N/A |
| Network | Access to the configured IMAP server and Netflix | N/A |

## 📦 Installation

[![Obtain it from GitHub](https://raw.githubusercontent.com/hmlendea/readme-assets/master/badges/stores/github.png)](https://github.com/hmlendea/netflix-household-confirmator/releases)

### Manual Installation

1. Download the archive for your operating system and architecture from the [latest release](https://github.com/hmlendea/netflix-household-confirmator/releases/latest).
2. Extract the archive to the desired directory.
3. Ensure that a Selenium-compatible browser and corresponding WebDriver are available.
4. Populate the required placeholders in [appsettings.json](NetflixHouseholdConfirmator/appsettings.json).
5. Launch the executable as described in [Usage](#usage).

## ⚙️ Configuration

The application reads [appsettings.json](NetflixHouseholdConfirmator/appsettings.json) from its working directory during startup. Replace every IMAP placeholder before execution and retain the configuration file beside the executable.

### Configuration Files

| File | Scope | Purpose |
|------|-------|---------|
| [appsettings.json](NetflixHouseholdConfirmator/appsettings.json) | Application installation | Configures browser automation, IMAP access, diagnostics, and logging |

### Settings

The subsequent settings are recognised:
| Section | Key | Type | Default | Required | Description |
|---------|-----|------|---------|----------|-------------|
| `botSettings` | `pageLoadTimeout` | `integer` | `90` | Yes | Maximum browser page-load interval, in seconds |
| `imapSettings` | `server` | `string` | — | Yes | IMAP server hostname |
| `imapSettings` | `port` | `integer` | `993` | Yes | SSL/TLS IMAP server port |
| `imapSettings` | `username` | `string` | — | Yes | IMAP account username |
| `imapSettings` | `password` | `string` | — | Yes | IMAP account password |
| `imapSettings` | `maxEmailAge` | `integer` | `1800` | Yes | Maximum eligible message age, in seconds |
| `debugSettings` | `crashScreenshotFileName` | `string` | `crash.png` | No | Crash screenshot filename; an empty value deactivates capture |
| `debugSettings` | `crashPageFileName` | `string` | `crash.html` | No | Crash page source filename; an empty value deactivates capture |
| `debugSettings` | `isDebugMode` | `boolean` | `false` | No | Uses a visible browser when `true` and headless execution when `false` |
| `nuciLoggerSettings` | `minimumLevel` | `string` | `Debug` | Yes | Minimum recorded log level |
| `nuciLoggerSettings` | `logFilePath` | `string` | `logfile.log` | When file logging or screenshots are active | Destination for file logs and the base directory for crash screenshots |
| `nuciLoggerSettings` | `isFileOutputEnabled` | `boolean` | `true` | No | Activates file logging |

### Reload Behaviour

Configuration values are bound during startup. Restart the application after modifying [appsettings.json](NetflixHouseholdConfirmator/appsettings.json).

### Secret Management

The application reads the IMAP password directly from [appsettings.json](NetflixHouseholdConfirmator/appsettings.json). Restrict access to this file, use a dedicated application password when the email provider supports one, and never commit genuine credentials.

## 🧩 Compatibility

| Component | Supported Versions | Notes |
|-----------|--------------------|-------|
| Published Linux executables | `arm`, `arm64`, `x64` | Available in release `v1.1.0` |
| Published macOS executables | `arm64`, `x64` | Available in release `v1.1.0` |
| Published Windows executables | `arm64`, `x64` | Available in release `v1.1.0` |
| Source compilation | .NET 10.0 | The project targets `net10.0` |

## 🔌 Integrations

| Integration | Compatibility | Purpose | Required |
|-------------|---------------|---------|----------|
| IMAP | SSL/TLS endpoint on the configured host and port | Retrieves household update messages | Yes |
| Netflix | Household update email and confirmation page | Confirms the household update request | Yes |
| Selenium-compatible browser | Browser and WebDriver recognised by NuciWeb Automation | Navigates and interacts with the confirmation page | Yes |

## 🔐 Authentication and Authorisation

The application authenticates to the configured IMAP server with the username and password from [appsettings.json](NetflixHouseholdConfirmator/appsettings.json). It does not request Netflix account credentials; browser automation accesses the confirmation URL extracted from the email.

## 🛡️ Privacy and Data

For the detailed description of how the application handles privacy and personal data, see [PRIVACY.md](./PRIVACY.md).

| Data | Purpose | Storage | Retention | Optional |
|------|---------|---------|-----------|----------|
| IMAP username and password | Authenticates to the configured mailbox | [appsettings.json](NetflixHouseholdConfirmator/appsettings.json) and process memory | Until the configuration is modified and the process exits | No |
| Recent email content and confirmation URLs | Identifies and confirms household update requests | Process memory only | Current process session | No |
| IMAP server, port, and username | Records connection diagnostics | Configured logger outputs | No application-level retention policy | No |
| Crash screenshot | Captures browser state after an automation failure | Directory containing the configured log file | Until manually deleted | Yes |
| Crash page source | Captures the browser page source after an automation failure | Directory containing the configured log file | Until manually deleted | Yes |

The logger records the IMAP server, port, and username, but does not record the IMAP password. Set `nuciLoggerSettings.isFileOutputEnabled` to `false` to deactivate persistent file logging, and set `debugSettings.crashScreenshotFileName` and `debugSettings.crashPageFileName` to empty values to deactivate failure artefact capture.

### Data Locations

| Platform or Scope | Location | Contents |
|-------------------|----------|----------|
| Application directory | [appsettings.json](NetflixHouseholdConfirmator/appsettings.json) | Runtime configuration and IMAP credentials |
| Configured logging destination | `nuciLoggerSettings.logFilePath` | Application logs when file output is active |
| Configured logging directory | `debugSettings.crashScreenshotFileName` | Optional crash screenshot |
| Configured logging directory | `debugSettings.crashPageFileName` | Optional crash page source |

## 🛠️ Development

### Requirements

- [.NET 10.0 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Git
- An IMAP mailbox and a Selenium-compatible browser with a corresponding WebDriver for local execution

### Setup

```bash
git clone https://github.com/hmlendea/netflix-household-confirmator.git
cd netflix-household-confirmator
dotnet restore
```

Populate the required placeholders in [appsettings.json](NetflixHouseholdConfirmator/appsettings.json) before local execution.

### Build

```bash
dotnet build
```

### Run

```bash
dotnet run --project NetflixHouseholdConfirmator
```

### Test

The [architecture suite](NetflixHouseholdConfirmator.ArchitectureTests) uses NUnit and ArchUnit.NET to verify dependency boundaries, production assembly and project references, and the absence of `InternalsVisibleTo` declarations. Run it independently with `dotnet test NetflixHouseholdConfirmator.ArchitectureTests/NetflixHouseholdConfirmator.ArchitectureTests.csproj`.

The NUnit unit and integration suites use Moq at external IMAP, browser, and logging boundaries. Integration tests compose the real application processors with MIME messages and the shipped configuration, so no live mailbox or browser is required:

```bash
dotnet test
```

### Coverage

Generate a Cobertura report with Coverlet:

```bash
dotnet test --collect:"XPlat Code Coverage" --results-directory NetflixHouseholdConfirmator.UnitTests/TestResults
```

### Continuous Integration

The [.NET workflow](.github/workflows/dotnet.yml) restores dependencies, compiles the project, and invokes the test target for pushes and pull requests targeting `master`:

```bash
dotnet restore
dotnet build --no-restore
dotnet test --no-build --verbosity normal
```

The [Security Scan workflow](.github/workflows/security.yml) runs CodeQL analysis and checks for vulnerable packages on push, pull request, and a weekly schedule.

### Release

Release artefacts are built by the [GitHub Release workflow](.github/workflows/github-release.yml) and published as release assets whenever a GitHub release is published.

### Dependencies

| Package | Version | Scope | Purpose |
|---------|---------|-------|---------|
| `coverlet.collector` | `10.1.1` | Development | Collects cross-platform code coverage |
| `MailKit` | `5.0.0` | Runtime | Retrieves and parses IMAP messages |
| `MailKit.Net` | `2.0.0` | Runtime | Provides IMAP network support |
| `Microsoft.Extensions.Configuration` | `11.0.0` | Runtime | Provides configuration abstractions |
| `Microsoft.Extensions.Configuration.Binder` | `11.0.0` | Runtime | Binds configuration sections to typed settings |
| `Microsoft.Extensions.Configuration.Json` | `11.0.0` | Runtime | Loads JSON configuration |
| `Microsoft.Extensions.DependencyInjection` | `11.0.0` | Runtime | Constructs application services |
| `Microsoft.NET.Test.Sdk` | `18.12.0` | Development | Hosts and discovers .NET tests |
| `Moq` | `4.21.0` | Development | Creates isolated dependency substitutes |
| `NuciLog` | `1.2.4` | Runtime | Records structured application logs |
| `NuciLog.Core` | `3.1.2` | Runtime | Provides logging contracts and primitives |
| `NuciWeb` | `4.1.0` | Runtime | Provides web interaction abstractions |
| `NuciWeb.Automation` | `1.0.1` | Runtime | Defines browser automation contracts |
| `NuciWeb.Automation.Selenium` | `1.0.5` | Runtime | Implements browser automation through Selenium |
| `NUnit` | `5.0.0` | Development | Provides the unit-testing framework |
| `NUnit.Analyzers` | `4.15.0` | Development | Analyses NUnit test correctness |
| `NUnit3TestAdapter` | `6.3.1` | Development | Integrates NUnit with the .NET test host |
| `TngTech.ArchUnitNET.NUnit` | `0.13.5` | Development | Enforces architectural dependency rules in tests |

## ⚙️ GitHub Actions

| Workflow | Purpose | What it does |
|----------|---------|--------------|
| [ .NET ](https://github.com/hmlendea/netflix-household-confirmator/blob/master/.github/workflows/dotnet.yml) | Continuous integration | Restores dependencies, compiles the solution, and runs the test suites on pushes and pull requests targeting `master` |
| [ Security Scan ](https://github.com/hmlendea/netflix-household-confirmator/blob/master/.github/workflows/security.yml) | Automated security scanning | Runs CodeQL analysis and checks NuGet dependencies for known vulnerabilities on pushes, pull requests targeting `master`, and a weekly schedule |
| [ GitHub Release ](https://github.com/hmlendea/netflix-household-confirmator/blob/master/.github/workflows/github-release.yml) | Release packaging and publication | On a published GitHub release, determines the .NET version, builds self-contained artefacts, and uploads the release assets |

## 🗂️ Project Structure

The solution separates the executable application from its architecture, unit, and integration tests.

### Projects and Packages

| Project | Type | Purpose |
|---------|------|---------|
| [NetflixHouseholdConfirmator](NetflixHouseholdConfirmator/NetflixHouseholdConfirmator.csproj) | Console application | Monitors IMAP messages and confirms Netflix household requests |
| [NetflixHouseholdConfirmator.ArchitectureTests](NetflixHouseholdConfirmator.ArchitectureTests/NetflixHouseholdConfirmator.ArchitectureTests.csproj) | NUnit and ArchUnit.NET test project | Enforces runtime dependency boundaries and production reference constraints |
| [NetflixHouseholdConfirmator.IntegrationTests](NetflixHouseholdConfirmator.IntegrationTests/NetflixHouseholdConfirmator.IntegrationTests.csproj) | NUnit test project | Verifies configuration binding and the integrated mailbox-to-browser workflow with deterministic external boundaries |
| [NetflixHouseholdConfirmator.UnitTests](NetflixHouseholdConfirmator.UnitTests/NetflixHouseholdConfirmator.UnitTests.csproj) | NUnit test project | Verifies configuration, logging, orchestration, email processing, and browser automation logic |

### Directories

| Directory | Purpose |
|-----------|---------|
| [NetflixHouseholdConfirmator](NetflixHouseholdConfirmator) | Application source and runtime configuration |
| [NetflixHouseholdConfirmator.ArchitectureTests](NetflixHouseholdConfirmator.ArchitectureTests) | Architecture dependency and production reference tests |
| [NetflixHouseholdConfirmator.IntegrationTests](NetflixHouseholdConfirmator.IntegrationTests) | Integrated workflow and configuration tests |
| [NetflixHouseholdConfirmator.UnitTests](NetflixHouseholdConfirmator.UnitTests) | Unit tests and coverage configuration |

## 🏗️ Architecture

See the [architecture documentation](ARCHITECTURE.md) for the system context, principal components, runtime flows, ownership boundaries, dependencies, constraints, and extension points.

Implementation-grounded runtime, operations, and testing notes are collected in the [repository documentation](docs/README.md).

## 🤝 Contributing

You are welcome to submit any suggestion, feedback, or modification to this project.

When doing so, please:
- Maintain cross-platform compatibility
- Submit focused pull requests that conform to the existing code style
- Maintain your branch synchronised with `master`
- Revise the documentation when functionality changes
- Properly test all modifications, including edge cases and error conditions
- Include tests for additional or modified functionality
- Raise a new [issue](https://github.com/hmlendea/netflix-household-confirmator/issues) for problems or suggestions

See the [contributing guidelines](./CONTRIBUTING.md) for details on how to report issues, suggest enhancements, and submit changes.

## 🔒 Security

For information on reporting security vulnerabilities, see [SECURITY.md](SECURITY.md).

## 📜 Code of Conduct

See the [Code of Conduct](./CODE_OF_CONDUCT.md) for the standards of conduct expected in all project spaces.

## 💝 Project Engagement

Discovered a problem or have a suggestion? [Open an issue](https://github.com/hmlendea/netflix-household-confirmator/issues)!

If you find this project useful, consider [funding it](https://hmlendea.go.ro/funding) or starring ⭐️ it on GitHub!

[![Donate](https://raw.githubusercontent.com/hmlendea/readme-assets/master/donate_generic.png)](https://hmlendea.go.ro/funding)

## 📄 License

This project is being distributed under the `GNU General Public License v3.0`.
See [LICENSE](./LICENSE) for further information.