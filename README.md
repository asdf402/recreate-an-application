# Recreate an Application

A C# practice project focused on WPF and the Model-View-ViewModel (MVVM) pattern.

The primary goal is to practice building and styling a desktop user interface, using data binding and structuring an application according to MVVM. Implementing the full application functionality is not the focus of this project.

## Implemented Concepts

- WPF layouts, controls, styles and tab-based navigation
- Data binding and property change notifications
- Separation of models, views and view models
- Basic in-memory repository for personal data

As an additional exercise, an attempt was made to extend the application with functionality for creating person records. A basic in-memory repository was implemented, but further development was discontinued due to time constraints. Features such as saving and loading data, file selection and serialization remain incomplete.

## Running the Application

Requirements: Windows and the .NET 10 SDK.

Open a terminal in the directory containing `Recreate-an-application.csproj` and run:

```powershell
dotnet run
```

Alternatively, open the project in Visual Studio with the .NET desktop development workload installed and press F5.
