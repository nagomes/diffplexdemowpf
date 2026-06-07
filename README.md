# DiffPlex WPF Demo

A WPF application built with .NET 8.0 that demonstrates file diff visualization using the DiffPlex library.

## Features

- **Unified View**: Display differences in a single view with line numbers
- **Split View**: Compare old and new content side-by-side
- **Visual Highlighting**: 
  - Red background for deleted lines
  - Green background for added lines
  - White background for unchanged lines
- **File Loading**: Load two files to compare
- **View Mode Switching**: Toggle between unified and split views
- **Context Lines**: Configure number of context lines to display
- **Sample Data**: Pre-loaded sample text for demonstration

## Requirements

- .NET 8.0 SDK or later
- Visual Studio 2022 or later (or any compatible IDE)

## Dependencies

- DiffPlex 1.7.1

## Getting Started

### Building

```bash
dotnet build
```

### Running

```bash
dotnet run
```

## Usage

1. **Load Files**: Click "Load Files" to select two text files for comparison
2. **Switch View**: Click "Switch Mode" to toggle between unified and split views
3. **Change View Mode**: Use the dropdown menu to switch view types
4. **Context Lines**: Adjust the number of context lines (currently shows 2)

## Project Structure

- `App.xaml` / `App.xaml.cs` - Application entry point
- `MainWindow.xaml` / `MainWindow.xaml.cs` - Main UI and logic
- `DiffPlexDemo.csproj` - Project configuration

## License

This is a demo project for educational purposes.
