; Installs the app and the sensor service. Built by scripts/build-installer.ps1.

#ifndef AppVersion
  #error Run scripts/build-installer.ps1
#endif
; Same names in src/PcTwin.Service/Program.cs, src/PcTwin.App/App.xaml.cs and src/PcTwin.Infrastructure/DataPaths.cs.
#define ServiceName "PcTwin Sensors"
#define AppMutexName "PcTwin.App"
#define DataFolder "{commonappdata}\PcTwin"

[Setup]
; Never change AppId: Windows uses it to recognize an update.
AppId={{6E0D8F0B-5C0B-4E0E-9C55-2B7C4C0F6A31}
AppName=PC Twin
AppVersion={#AppVersion}
AppPublisher=PC Twin
VersionInfoVersion={#AppVersion}
; The service runs with every right: its folder must stay out of reach of normal programs (ADR-0005).
DefaultDirName={commonpf64}\PC Twin
DisableDirPage=yes
UsePreviousAppDir=no
DisableProgramGroupPage=yes
PrivilegesRequired=admin
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0.22000
AppMutex={#AppMutexName}
CloseApplications=no
UninstallDisplayName=PC Twin
UninstallDisplayIcon={app}\app\PcTwin.App.exe
SolidCompression=yes
OutputDir=..\artifacts
OutputBaseFilename=PcTwin-Setup-{#AppVersion}
WizardStyle=modern

[Languages]
Name: "fr"; MessagesFile: "compiler:Languages\French.isl"

[InstallDelete]
; Files of the previous version that no longer exist in this one.
Type: filesandordirs; Name: "{app}\app"
Type: filesandordirs; Name: "{app}\service"

[Files]
Source: "..\artifacts\publish\app\*"; DestDir: "{app}\app"; Flags: recursesubdirs ignoreversion
Source: "..\artifacts\publish\service\*"; DestDir: "{app}\service"; Flags: recursesubdirs ignoreversion

[Icons]
Name: "{autoprograms}\PC Twin"; Filename: "{app}\app\PcTwin.App.exe"

[Run]
; As the original user: the app must never get the administrator rights of the installer (ADR-0002).
Filename: "{app}\app\PcTwin.App.exe"; Description: "Lancer PC Twin"; Flags: postinstall nowait skipifsilent runasoriginaluser
; After an update, Setup was started by an administrator: runasoriginaluser would open the app with those rights.
; Explorer passes the request to the desktop of the user, which has none.
Filename: "{win}\explorer.exe"; Parameters: """{app}\app\PcTwin.App.exe"""; Check: IsUpdate; Flags: nowait

[Code]
{ True when the app started this update: see src/PcTwin.Service/Updates/UpdateInstallerOptions.cs. }
function IsUpdate: Boolean;
begin
  Result := ExpandConstant('{param:RELAUNCH|0}') = '1';
end;

{ Runs before the check of AppMutex, which would cancel a silent install. }
function InitializeSetup: Boolean;
var
  Attempt: Integer;
begin
  Attempt := 0;
  while IsUpdate and CheckForMutexes('{#AppMutexName}') and (Attempt < 60) do
  begin
    Sleep(500);
    Attempt := Attempt + 1;
  end;
  Result := True;
end;

function RunTool(const Tool, Parameters: String): Integer;
begin
  if not Exec(ExpandConstant('{sys}\') + Tool, Parameters, '', SW_HIDE, ewWaitUntilTerminated, Result) then
    Result := -1;
end;

function ServiceExists: Boolean;
begin
  Result := RunTool('sc.exe', 'query "{#ServiceName}"') = 0;
end;

{ "net stop" waits until the service has stopped, unlike "sc stop". }
procedure StopService;
begin
  RunTool('net.exe', 'stop "{#ServiceName}"');
end;

function PrepareToInstall(var NeedsRestart: Boolean): String;
begin
  Result := '';
  if ServiceExists then
    StopService;
end;

procedure InstallService;
var
  Settings: String;
begin
  { The inner quotes matter: without them, Windows could run C:\Program.exe instead. }
  Settings := '"{#ServiceName}" binPath= "\"' + ExpandConstant('{app}\service\PcTwin.Service.exe') + '\"" start= auto DisplayName= "PC Twin - Capteurs"';
  if ServiceExists then
    Settings := 'config ' + Settings
  else
    Settings := 'create ' + Settings;

  if RunTool('sc.exe', Settings) <> 0 then
    RaiseException('Le service de capteurs n''a pas pu être installé.');
  RunTool('sc.exe', 'description "{#ServiceName}" "Lit les capteurs du PC et enregistre l''historique si le réglage est activé."');
  RunTool('sc.exe', 'failure "{#ServiceName}" reset= 86400 actions= restart/60000/restart/60000//');
  if RunTool('net.exe', 'start "{#ServiceName}"') <> 0 then
    SuppressibleMsgBox('PC Twin est installé, mais le service de capteurs n''a pas démarré. Redémarre le PC.', mbError, MB_OK, IDOK);
end;

procedure CurStepChanged(CurStep: TSetupStep);
begin
  if CurStep = ssPostInstall then
    InstallService;
end;

procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
var
  Folder: String;
begin
  if CurUninstallStep = usUninstall then
  begin
    StopService;
    RunTool('sc.exe', 'delete "{#ServiceName}"');
  end;

  if CurUninstallStep = usPostUninstall then
  begin
    Folder := ExpandConstant('{#DataFolder}');
    DelTree(Folder + '\updates', True, True, True);
    if DirExists(Folder) and (SuppressibleMsgBox('Supprimer aussi l''historique des mesures et les réglages ?',
      mbConfirmation, MB_YESNO or MB_DEFBUTTON2, IDNO) = IDYES) then
      DelTree(Folder, True, True, True);
  end;
end;
