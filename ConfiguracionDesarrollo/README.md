# Local configuration

The real configuration files are intentionally ignored by Git because they can contain personal data and local paths.

After cloning the repository, run these commands from the repository root in PowerShell:

```powershell
Copy-Item .\ConfiguracionDesarrollo\configuracion.example.json .\ConfiguracionDesarrollo\configuracion.json
Copy-Item .\ConfiguracionDesarrollo\desarrollo.example.json .\ConfiguracionDesarrollo\desarrollo.json
```

Edit `configuracion.json` with the user's name and recipients. Edit `desarrollo.json` with the ZIP and destination paths on this computer. The app password must be set in the Windows user environment as `AUTOMAILER_GMAIL_APP_PASSWORD`; the sending Gmail address is `AUTOMAILER_GMAIL_USER`. Never put either credential in these JSON files.

Build the project after creating the local JSON files so MSBuild copies them to the output directory.
