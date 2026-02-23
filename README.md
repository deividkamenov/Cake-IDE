Cake IDE
========

Cake IDE is a lightweight Windows desktop IDE created specifically for working with the **Cake** project and its `.cake` files or using is as a lightweight IDE similar to Notepad++ with a few functionalities. It is based on a classic text-editor style UI (WinForms) and focuses on fast editing, navigation, and a few Cake-aware conveniences of functioning as a full general‑purpose IDE.

## Features

The current feature set includes:

- **Standard editor actions**: open, save, save as, print
- **Unlimited undo/redo**
- **Clipboard operations**: cut, copy, paste, clear all, select all
- **Search tools**: find and (planned) find & replace
- **Navigation helpers**: jump to top/bottom of the document
- **Zoom controls**: zoom in/out with `Ctrl` + `+` / `Ctrl` + `-` (up to 250×)
- **Cake‑aware syntax coloring** (tuned to the Cake language)
- **Column/position indicator**
- **Keyboard shortcuts / hotkeys**
- **Save prompts** when closing edited files
- **Drag & drop** support for files
- **Optional behaviors** (on/off toggles):
  - Auto indentation
  - Auto open last file
  - Auto save file on update
  - Auto save text size
  - Word wrap

Planned/idea items (not all implemented yet):

- Fix and improve the search algorithm
- Dedicated console/command window that can execute commands without closing
- Support for multiple open files at the same time
- `.cake` as the default extension for saves
- Flags/options UI using a separate form with checkboxes
- Line numbers for lines that contain code
- Proper `Tab` behavior for indentation

## Technology

- **Platform**: Windows
- **UI framework**: Windows Forms (`System.Windows.Forms`)
- **Language**: C#
- **Target framework**: .NET Framework 4.5.2 (per project file)

## Project structure

At a high level the repository looks like this:

- `Cake_IDE.sln` – Visual Studio solution file
- `Cake_IDE/` – main C# WinForms project
  - `Program.cs` – application entry point
  - `Form1.*` – primary editor window
  - `Form2.*` – secondary UI (e.g. flags/options/console)
  - `Properties/` – assembly, resources, and settings metadata
- `Features.txt` – list of implemented and planned features
- `Ideas for Cake_IDE.txt` – scratchpad for ideas and TODOs

## How to use

- Use **File → Open** (or drag & drop) to open existing `.cake` files.
- Edit your Cake code using the standard text‑editing tools.
- Use **Search** to find text within the document.
- Use the **zoom controls** to increase/decrease text size as needed.
- When you close the IDE or files, you will be prompted to save changes.

## Contributing

This is currently a small, focused IDE built around the Cake project. If you want to extend it:

- Keep the UX simple and fast.
- Favour Cake‑specific features over generic IDE complexity.
- Update `Features.txt` and this `README.md` when you add visible features.

## License MIT

