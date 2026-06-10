; Instalador profesional - Karate Scoreboard
; Generado con Inno Setup

#define MyAppName "Karate Scoreboard"
#define MyAppVersion "1.0.0"
#define MyAppPublisher "Nailea Garcia Tencos"
#define MyAppURL "https://github.com/nailea8040/MarcadorKumiteKarate.git"
#define MyAppExeName "KarateScoreboard.exe"

[Setup]
; Identificador único (GUID válido)
AppId={{A1B2C3D4-E5F6-7890-ABCD-EF1234567890}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
AppPublisherURL={#MyAppURL}
AppSupportURL={#MyAppURL}
AppUpdatesURL={#MyAppURL}

; Carpeta de instalación
DefaultDirName={autopf}\{#MyAppName}
DefaultGroupName={#MyAppName}

; Archivo de salida del instalador
OutputDir=C:\C#\Marcador\Installer
OutputBaseFilename=KarateScoreboard-Setup-v{#MyAppVersion}

; Ícono del instalador
SetupIconFile=C:\C#\Marcador\Installer\GUERRERO.ico

; Configuración visual y compresión
Compression=lzma
SolidCompression=yes
WizardStyle=modern

; Permisos administrativos
PrivilegesRequired=admin

; Arquitectura
ArchitecturesInstallIn64BitMode=x64

[Languages]
Name: "spanish"; MessagesFile: "compiler:Languages\Spanish.isl"
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "Crear acceso directo en el Escritorio"; GroupDescription: "Iconos adicionales:"; Flags: unchecked

[Files]
; Archivos publicados (SELF-CONTAINED)
Source: "C:\C#\Marcador\bin\Release\net8.0-windows\win-x64\publish\*"; DestDir: "{app}"; Flags: recursesubdirs ignoreversion

[Icons]
; Menú inicio
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; IconFilename: "{app}\{#MyAppExeName}"

; Desinstalador
Name: "{group}\Desinstalar {#MyAppName}"; Filename: "{uninstallexe}"

; Escritorio (opcional)
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon; IconFilename: "{app}\{#MyAppExeName}"

[Run]
; Ejecutar aplicación al finalizar instalación
Filename: "{app}\{#MyAppExeName}"; Description: "Ejecutar {#MyAppName}"; Flags: nowait postinstall skipifsilent

[UninstallDelete]
Type: filesandordirs; Name: "{app}"