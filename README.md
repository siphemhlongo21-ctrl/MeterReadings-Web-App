# MeterReadings Web Application

An ASP.NET MVC web application for capturing and managing water and electricity meter readings, with a companion Windows service that processes reading files and sends notifications.

## Overview

The system supports three groups of users:

- Customers capture meter readings for their properties, upload supporting documents and view their consumption history.
- Back-office staff review submitted readings, mark them as valid or invalid, and follow up on applications.
- A Windows service watches configured folders, processes incoming reading files and sends email and SMS notifications.

## Solution Structure

- MeterReadings: ASP.NET MVC 5 web application (.NET Framework 4.8)
- FileWatcherWinService: Windows service for file processing and notifications
- FileWatcher.Console: console version of the file-processing logic, used for running and testing outside the service

## Tech Stack

- Framework: ASP.NET MVC 5 on .NET Framework 4.8
- Data access: Entity Framework (database first, EDMX models)
- Authentication: ASP.NET Identity with OWIN
- Frontend: Razor views, Bootstrap 3, jQuery, SweetAlert, date and time pickers
- Integrations: REST APIs (HttpClient and RestSharp), a WCF service reference for document management, reCAPTCHA, email and SMS notifications
- Logging: ELMAH
- CI: Azure Pipelines (restore, build and test steps)

## My Contribution

I carried out a full technical assessment of this repository against the Phungela coding standards. The skills I brought to the project:

- Structured code review: 155 checks across four areas (standards for all developers, C# backend, frontend, and pull request completion), each answered with evidence.
- Evidence-based reporting: findings backed by file and line references from scripted scans and manual review, with results summarised per section for the technical lead.
- C# and ASP.NET MVC review: naming, structure, separation of concerns, SOLID principles, dependency injection, asynchronous programming and Entity Framework data access.
- Secure coding review: authentication and authorisation, secret and configuration management, input validation, error handling and logging.
- Frontend review: JavaScript quality, HTML accessibility, responsive design and client-side state handling.
- Source control and delivery review: Git history and commit practices, branching, pull request flow, dependency health and the CI pipeline.
- Remediation planning: every gap given a risk rating (High, Medium or Low), a concrete corrective action, an owner and a target date, so the team can prioritise and act.
- Technical documentation: clear, structured written output for developers, architects and the security owner.

## Configuration

Environment-specific configuration files are not included in this repository. The connection strings in the Windows service App.config files are placeholders (YOUR_CONNECTION_STRING_HERE), so the solution will not run until you supply your own settings. Keep real connection strings and credentials out of source control.

## Getting Started

1. Install Visual Studio with the ASP.NET and web development workload and the .NET Framework 4.8 developer pack.
2. Clone the repository and open MeterReadings.sln.
3. Restore the NuGet packages.
4. Add your own configuration for the web project and the service, including database connection strings.
5. Build the solution.

## Author

Siphesihle Mhlongo, Junior Developer. Portfolio: https://mrmhlongo.netlify.app

This repository is shared as a portfolio example of my work on the project.
