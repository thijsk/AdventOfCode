# Zips this folder into Visual Studio's user item templates folder.
$dest = Join-Path ([Environment]::GetFolderPath('MyDocuments')) 'Visual Studio 18\Templates\ItemTemplates\Visual C#'
New-Item -ItemType Directory -Force $dest | Out-Null
$files = Get-ChildItem $PSScriptRoot -File | Where-Object Name -ne 'Install.ps1'
Compress-Archive -Path $files.FullName -DestinationPath (Join-Path $dest 'AocDay.zip') -Force
Write-Host "Installed to $dest\AocDay.zip - restart Visual Studio to pick it up."
