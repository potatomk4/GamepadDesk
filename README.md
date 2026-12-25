# Gamepad Desk 1.4.0

A free Windows 10 and 11 application that turns your gamepad into a mouse and keyboard.

## 🌍 Interface Languages

- English
- 简体中文 (Simplified Chinese)
- Українська (Ukrainian)
- Русский (Russian)
- Español (Spanish)
- Deutsch (German)
- Français (French)

Change the language under **Settings → Interface language**. Your selection is saved automatically.

## ✨ Features

- Mouse and keyboard control using a gamepad
- Xbox, DualSense, DualShock 4 and generic controller support
- Custom button mappings
- Double press and long press actions
- Keyboard shortcuts and key combinations
- Cursor speed and smoothing controls
- Stick calibration
- Adjustable dead zones
- Vibration testing
- Minimalist controller diagram
- Three interface themes
- Minimize to system tray
- Optional Windows startup
- Save and load profiles
- Seven interface languages

## 🚀 Getting Started

1. Download `GamepadDesk-1.4.0.exe`.
2. Connect your gamepad to your computer.
3. Launch the application.
4. Choose your preferred language in Settings.
5. Configure your buttons under **Mappings**.
6. Press **Enable**.

By default, the left stick moves the cursor, the right stick scrolls, the bottom face button performs a left click, and the right face button performs a right click.

To stop output, press **Stop** or Ctrl + Alt + F10 if the shortcut is available in Windows. On supported controllers, you can also hold Back + Start or Share + Options for one second.

## 🎮 Button Mapping

Select a button on the controller diagram or click its action in the list.

Each button supports single press, double press and long press actions. You can assign a keyboard key, key combination, mouse button or scrolling action.

Available stick modes include mouse cursor, scrolling, WASD and arrow keys.

Output pauses while editing and resumes after you release the buttons and sticks.

## ⚙️ Settings

The Settings page lets you configure the interface language, theme, cursor speed, smoothing, dead zone and scroll speed.

You can also adjust double press and hold durations, calibrate sticks, test vibration, minimize the application to the system tray and enable Windows startup.

## 🕹️ Stick Calibration

1. Open **Settings**.
2. Press **Start** under Stick Calibration.
3. Keep both sticks still for the first two seconds.
4. Slowly rotate both sticks in circles to their outer edges.

Calibration is saved for controllers with the same connection name. Use the reset button to remove the calibration.

## 🔊 Vibration Test

Press **Test** under Vibration Test. A compatible controller will receive a short vibration pulse.

Vibration availability depends on the controller and connection type.

## 🖤 Themes and System Tray

Choose from black, white and gray themes.

The **To tray** button hides the application window. Click the Gamepad Desk icon in the notification area to restore it. The tray menu lets you stop output or exit the application.

## 📁 Profiles

Settings are automatically saved to

`%LOCALAPPDATA%\GamepadDesk\profile.json`

Use **Save…** and **Open…** to export and import JSON profiles. Profiles from version 1.3.1 are supported.

## 🛠️ Building from Source

Building requires Windows with .NET Framework 4.x and the C# compiler.

Open PowerShell in the project directory and run

```powershell
.\Build.ps1
```

The build creates `GamepadDesk.exe`.

To specify a different output filename, run

```powershell
.\Build.ps1 -Destination .\GamepadDesk-1.4.0.exe
```

Translations are stored in `Strings.txt` and embedded in the application during compilation.

## 📋 System Requirements

- Windows 10 or 11
- Compatible gamepad
- .NET Framework 4.x

Gamepad Desk supports DualSense and DualShock 4 through HID, Xbox controllers through XInput, and generic controllers through WinMM.

Some games and applications running with elevated privileges may not accept simulated input.

## 📜 Acknowledgments

The PlayStation controller implementation uses information from the [Linux HID documentation](https://kernel.googlesource.com/pub/scm/linux/kernel/git/stable/linux-stable/%2B/master/drivers/hid/hid-playstation.c) and [Microsoft HID documentation](https://learn.microsoft.com/en-us/windows-hardware/drivers/hid/hid-api).
