# CounterApp

A WinUI counter application built with .NET 8, the Reactor UI framework, and **Clean Architecture**.

## Architecture

The project follows Clean Architecture with four layers. Dependencies only point inward — Presentation → Application → Domain. Infrastructure implements Domain contracts.

```
src/
├── Domain/                        # Enterprise business rules
│   ├── Entities/
│   │   └── Counter.cs             # Core entity with Increment/Reset logic
│   └── Interfaces/
│       └── ICounterRepository.cs  # Repository contract
│
├── Application/                   # Application business rules
│   ├── UseCases/
│   │   ├── IncrementCounterUseCase.cs
│   │   └── ResetCounterUseCase.cs
│   └── DTOs/
│       └── CounterDto.cs
│
├── Infrastructure/                # Frameworks & drivers (swappable)
│   └── Persistence/
│       └── InMemoryCounterRepository.cs
│
├── Presentation/                  # UI layer (WinUI + Reactor)
│   ├── ViewModels/
│   │   └── CounterViewModel.cs
│   └── Views/
│       └── ReactorCounterApp.xaml
│
└── CounterApp.csproj
```

## Dependency Rule

```
Presentation  →  Application  →  Domain
Infrastructure               →  Domain
```

No inner layer knows about any outer layer.

## Features

- Increment a counter value
- Reset the counter back to zero
- Reactive state management via `CounterViewModel`
- Swappable persistence (replace `InMemoryCounterRepository` with file/DB without touching Domain or Application)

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
