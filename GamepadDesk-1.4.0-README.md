# Gamepad Desk 1.4.0

Gamepad Desk turns a Windows gamepad into a mouse and keyboard for desktop use. It supports Xbox/XInput, DualSense, DualShock 4 and generic Windows controllers.

**Interface languages** — English, 简体中文, Українська, Русский, Español, Deutsch and Français.

## English

1. Run `GamepadDesk-1.4.0.exe` and connect your controller.
2. Open **Settings → Interface language** to choose a language. The app reopens with your settings saved.
3. Under **Mappings**, choose actions for buttons and sticks. Press **Enable** to start output.
4. Press **Stop**, or hold Back + Start for one second on supported controllers. Ctrl + Alt + F10 also stops output when available.

You can configure single, double and long presses, cursor smoothing, dead zones, stick calibration, vibration, themes, profiles, tray behavior and Windows startup. Existing profiles from 1.3.1 remain compatible and initially use Russian.

## 简体中文

运行 `GamepadDesk-1.4.0.exe` 并连接手柄。在“设置 → 界面语言”中选择简体中文。在“按键映射”中设置按键和摇杆的操作，然后点击“启用”。点击“停止”即可停止输出。程序支持双击、长按、光标平滑、摇杆校准和振动测试。

## Українська

Запустіть `GamepadDesk-1.4.0.exe` і під’єднайте геймпад. Виберіть українську в розділі «Параметри → Мова інтерфейсу». У розділі «Призначення» налаштуйте дії кнопок і стиків та натисніть «Увімкнути». Щоб зупинити виведення, натисніть «Зупинити». Доступні подвійні й тривалі натискання, калібрування та тест вібрації.

## Русский

Запустите `GamepadDesk-1.4.0.exe` и подключите геймпад. Язык выбирается в разделе «Параметры → Язык интерфейса». В разделе «Назначения» настройте кнопки и стики, затем нажмите «Включить». Для остановки нажмите «Остановить». Доступны двойные и долгие нажатия, калибровка, тест вибрации и сворачивание в трей.

## Español

Ejecuta `GamepadDesk-1.4.0.exe` y conecta el mando. Elige español en **Ajustes → Idioma de la interfaz**. Configura los botones y joysticks en **Asignaciones** y pulsa **Activar**. Pulsa **Detener** para parar la salida. También puedes configurar pulsaciones dobles y largas, calibración y vibración.

## Deutsch

Starte `GamepadDesk-1.4.0.exe` und verbinde den Controller. Wähle Deutsch unter **Einstellungen → Sprache der Oberfläche**. Lege unter **Belegungen** die Aktionen für Tasten und Sticks fest und drücke **Aktivieren**. Mit **Stoppen** beendest du die Ausgabe. Doppeldruck, langer Tastendruck, Kalibrierung und Vibrationstest sind verfügbar.

## Français

Lancez `GamepadDesk-1.4.0.exe` et connectez la manette. Choisissez le français dans **Paramètres → Langue de l’interface**. Configurez les boutons et les sticks dans **Affectations**, puis cliquez sur **Activer**. Cliquez sur **Arrêter** pour arrêter la sortie. Les doubles appuis, appuis longs, calibrage et test de vibration sont disponibles.

## Build

On Windows with the .NET Framework 4.x compiler, run `Build.ps1` in PowerShell. It creates `GamepadDesk.exe`. Use `-Destination` to choose another path. Translations are embedded in the executable from `Strings.txt`.

Profiles are stored in `%LOCALAPPDATA%\GamepadDesk\profile.json`. Profile import and export are available in the app. Input and vibration support depend on the controller and connection.

The PlayStation report implementation uses information from the [Linux HID documentation](https://kernel.googlesource.com/pub/scm/linux/kernel/git/stable/linux-stable/%2B/master/drivers/hid/hid-playstation.c) and [Microsoft HID documentation](https://learn.microsoft.com/en-us/windows-hardware/drivers/hid/hid-api).
