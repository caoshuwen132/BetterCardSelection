param([string]$Managed='E:/SteamLibrary/steamapps/common/OxygenNotIncluded/OxygenNotIncluded_Data/Managed',[switch]$Install,[switch]$Package)
$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
$refs='mscorlib','System','System.Core','netstandard','Assembly-CSharp','Assembly-CSharp-firstpass','0Harmony','UnityEngine','UnityEngine.CoreModule','UnityEngine.UI','Unity.TextMeshPro','UnityEngine.UIModule','UnityEngine.InputLegacyModule' | ForEach-Object {"/reference:$Managed/$_.dll"}
& "$env:windir/Microsoft.NET/Framework64/v4.0.30319/csc.exe" /nologo /noconfig /nostdlib /target:library /optimize+ /out:PinHover.dll $refs PinHover.cs PinSettings.cs
if($LASTEXITCODE){throw 'Compilation failed'}
if($Package){
 $stage=Join-Path $PSScriptRoot ("package/"+[guid]::NewGuid().ToString()+"/PinHover")
 New-Item -ItemType Directory -Path $stage -Force | Out-Null
 Copy-Item PinHover.dll,mod.yaml,mod_info.yaml -Destination $stage
 Compress-Archive -LiteralPath $stage -DestinationPath (Join-Path $PSScriptRoot "package/PinHover.zip") -Force
 Get-Item (Join-Path $PSScriptRoot "package/PinHover.zip")
}
if($Install){
 $path=Join-Path ([Environment]::GetFolderPath('MyDocuments')) 'Klei/OxygenNotIncluded/mods/Local/PinHover'
 New-Item -ItemType Directory -Force -Path $path | Out-Null
 Copy-Item PinHover.dll,mod.yaml,mod_info.yaml -Destination $path
 Get-ChildItem $path
}
