# CounterApp

A WinUI counter application built with .NET 8 and the Reactor UI component framework.

## Features

- Increment a counter value
- Reset the counter back to zero
- Reactive state management via `CounterViewModel`
- Built with WinUI controls using the Reactor-UI component pattern

## Project Structure

| File | Description |
|------|-------------|
| `CounterApp.csproj` | Project file targeting .NET 8 Windows |
| `CounterViewModel.cs` | ViewModel with increment and reset logic |
| `ReactorCounterApp.xaml` | Main window layout and UI controls |

## Prerequisites

- .NET 8 SDK
- Windows 10/11
- Visual Studio 2022 or later

## Getting Started

```bash
dotnet restore
dotnet build
dotnet run
```

## Dependencies

- `Microsoft.WinApp` 1.0.476
- `Reactor-UI-Components-Common` 0.25.0
- `System.Windows.Forms.Extensions` 1.3.21
