# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

DesktopHachimi is a Windows desktop application built with .NET Windows Forms. It creates a floating, draggable window that displays a GIF image as a desktop widget/decoration.

## Development Commands

- `dotnet build` - Build the project
- `dotnet run` - Run the application directly
- `dotnet publish` - Create a release build for distribution

The project can also be opened in Visual Studio using [DesktopHachimi.sln](DesktopHachimi.sln).

## Architecture

### Project Structure

- **[Program.cs](Program.cs)** - Application entry point with STAThread attribute
- **[MainForm.cs](MainForm.cs)** - Main window logic handling GIF display, dragging, and context menu
- **[MainFormDesign.cs](MainFormDesign.cs)** - Main window designer-generated code
- **[SettingsForm.cs](SettingsForm.cs)** - Settings dialog for selecting GIF files
- **[SettingsForm.Designer.cs](SettingsForm.Designer.cs)** - Settings dialog designer-generated code
- **[config.txt](config.txt)** - Simple text file storing the current GIF file path

### Key Components

**GIF Display System**:
- Loads GIF from path stored in `config.txt`
- Uses `PictureBox` with `SizeMode = AutoSize` for proper display
- Implements fuchsia transparency key for non-rectangular shapes
- Window is borderless with `TopMost = true` to stay above other applications

**Drag Functionality**:
- Mouse events on the PictureBox enable click-and-drag positioning
- Captures mouse on down, releases on up
- Updates window position based on mouse movement

**Settings Management**:
- Right-click context menu opens settings dialog
- OpenFileDialog allows selecting new GIF files
- Selected path is persisted to `config.txt` for next launch

### Technology Stack

- **.NET 10.0-windows** - Target framework
- **Windows Forms** - UI framework
- **System.Drawing** - Image handling
- No external NuGet dependencies

## Configuration

The application reads and writes to [config.txt](config.txt), which contains a single line with the full path to the GIF image file. This file is created/updated whenever the user selects a new GIF through the settings dialog.

## Code Notes

- Code contains Chinese comments and UI text
- The application uses traditional Windows Forms patterns with designer-generated partial classes
- Default GIF is [maodie.gif](maodie.gif) in the project root
