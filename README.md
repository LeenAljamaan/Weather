# Weather Search & History Application

A web-based weather application built with ASP.NET Core MVC. This project allows users to search for real-time weather data, view results in a modern UI, and manage a history of searches.

## Features
- **Real-time API Integration**: Fetches data from OpenWeatherMap.
- **Dynamic UI**: A seamless search bar and glassmorphism-style results card.
- **History Management**: A nested-container design for viewing and updating saved records.
- **Bulk Update**: Edit multiple history entries and save changes with one click.

## Technical Challenges & Solutions

During the development of this project, several environment-specific hurdles were encountered:

1. **Database Limitations (Mac OS/SQL Server)**: 
   - **Problem**: Microsoft and Amazon SQL Server has limited native support on Apple Silicon/MacBook environments. 
   - **Attempted Solution**: Tried migrating the database to **Azure**, but encountered a 7+ hour provisioning delay that prevented progress.
   - **Final Solution**: Implemented a **Service-based In-Memory/Singleton data store**. This ensures the application logic and "Update" functionality work perfectly for the demonstration without requiring a local SQL instance.

2. **Docker Environment Issues**:
   - **Problem**: A pre-existing Docker installation from a previous bootcamp conflicted with new setups and failed to initialize.
   - **Solution**: Pivoted to a direct **dotnet run** execution model to ensure the assignment could be submitted on time with full functionality.

3. **Visual Studio for Mac**:
   - experienced UI and configuration syncing issues.

## File Explanations

- **WeatherController.cs**: The "Brain" of the app. It handles the API requests to OpenWeatherMap and manages the logic for saving and updating history.
- **WeatherService.cs**: Acts as the data layer. It stores the history logs in a list so that data persists while the application is running.
- **Search.cshtml**: The main page. Uses JavaScript to fetch weather without refreshing the page and hides the results until they are ready.
- **History.cshtml**: The management page. Features a "Navy-outer, White-inner" design. It collects user edits and sends them to the controller for bulk updating.
- **site.css**: Contains all custom styling, including the removal of blue focus rings on inputs and the navy-themed navigation bar.
