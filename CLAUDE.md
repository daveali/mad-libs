# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Build and Test Commands
- Build project: `dotnet build`
- Run all tests: `dotnet test`
- Run specific test class: `dotnet test --filter FullyQualifiedName~<ClassName>`
- Target Framework: .NET 10.0

## Architecture and Structure
The project is a .NET MAUI application following the MVVM (Model-View-ViewModel) pattern.

### Core Components
- **Views**: XAML pages located in `MadLibsApp/Views`. These define the UI layout.
- **ViewModels**: Logic for views located in `MadLibsApp/ViewModels`. They handle state and user interaction, typically utilizing `CommunityToolkit.Mvvm`.
- **Models**: Data structures located in `MadLibsApp/Models` and `MadLibsApp/Data`.
- **Services**: Business logic and data access (e.g., `StoryService`, `ExportService`) located in `MadLibsApp/Services`.

### Dependency Injection
Dependency injection is configured in `MadLibsApp/MauiProgram.cs`. New services, view models, or views must be registered here to be available via constructor injection.
