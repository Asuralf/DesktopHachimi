# DesktopHachimi

A lightweight Windows desktop application that displays animated GIF images as floating widgets on your desktop.

## Features

- **Floating GIF Display**: Shows GIF animations in a borderless, always-on-top window
- **Drag & Drop**: Click and drag to reposition the GIF anywhere on your screen
- **Size Scaling**: Adjust the display size (0.5x to 3.0x) through settings
- **System Tray Integration**: Runs in the system tray with minimal footprint (no taskbar entry)
- **Position Persistence**: Automatically saves and restores the GIF position
- **Custom GIF Selection**: Choose any GIF file from your computer
- **Built-in Default GIF**: Includes a default animated GIF, no external files required

## Development

### Prerequisites

- .NET 10.0 SDK or later
- Windows OS

### Run the Application

```bash
dotnet run
```

### Build for Distribution

Create a single-file executable that can be copied to any Windows computer:

```bash
dotnet publish DesktopHachimi.csproj -c Release -o publish
```

The output file `publish\DesktopHachimi.exe` is a standalone executable that:
- Contains all dependencies (no .NET installation required on target machine)
- Includes the default GIF image
- Can be directly copied and run on any Windows x64 computer

## Usage

1. **Start**: Run the executable - the GIF appears in the bottom-right corner
2. **Move**: Left-click and drag the GIF to reposition it
3. **Settings**: Right-click the GIF or the system tray icon to access:
   - **Settings**: Choose a different GIF file or adjust size
   - **Exit**: Close the application

## Configuration

Settings are stored in `config.json` in the application directory:
- GIF file path
- Size scale
- Window position

## Notes

- The application runs with a transparent background (fuchsia color key)
- The window stays on top of other applications
- Only `.gif` files are supported
