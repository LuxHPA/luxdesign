# SPDX-FileCopyrightText: 2026 Simone Filippini <info@simonefilippini.it>
# SPDX-License-Identifier: GPL-3.0-or-later

#Requires -Version 7
<#
  Builds the Windows installers of a product, <product>-windows-x86_64.msi and <product>-windows-arm64.msi, in
  <Release>. Each installs the app published here, the server of <product>-windows-<arch>.zip from <Release> in
  server\, and the doc\ of that zip, with the licenses of the packages of the app. The installers are not signed.

  Runs in PowerShell 7.

  Usage: packaging\windows\build-msi.ps1 -Product <name> -Sources <folder> -Work <folder> -Release <folder> -Version N.N.N [-Platforms x64,arm64]
    Product  the repository of the product, as luxdsp
    Sources  the folder with the clones of the product and of luxdesign
    Work     the folder of the publish of the app, the installed files and the WiX build
    Release  the folder of the release files, which holds the server zips
    Version  the release version, which is also the version of the installer
#>
param(
    [Parameter(Mandatory)] [string] $Product,
    [Parameter(Mandatory)] [string] $Sources,
    [Parameter(Mandatory)] [string] $Work,
    [Parameter(Mandatory)] [string] $Release,
    [Parameter(Mandatory)] [ValidatePattern('^\d+\.\d+\.\d+$')] [string] $Version,
    [ValidateSet('x64', 'arm64')] [string[]] $Platforms = @('x64', 'arm64')
)
$ErrorActionPreference = 'Stop'

$repo = Join-Path (Resolve-Path $Sources) $Product
New-Item -ItemType Directory -Force -Path $Work | Out-Null
$Work = (Resolve-Path $Work).Path
$Release = (Resolve-Path $Release).Path

# The descriptor of the product, NAME=value or NAME="value", which the scripts for the other systems read in bash.
$descriptor = @{}
foreach ($line in [regex]::Matches((Get-Content -Raw (Join-Path $repo 'deploy' 'product.env')), '(?m)^(\w+)=(?:"([^"]*)"|(\S*))')) {
    $descriptor[$line.Groups[1].Value] = $line.Groups[2].Value + $line.Groups[3].Value
}
$project = Join-Path $repo $descriptor.PRODUCT_APP
$app = (dotnet msbuild $project '-getProperty:AssemblyName,AppIcons,TrayApp' | ConvertFrom-Json).Properties
$icon = Join-Path $app.AppIcons 'app-windows.ico'

foreach ($platform in $Platforms) {
    # The runtime identifier, the platform name of the release files and the WiX platform.
    switch ($platform) {
        'x64'   { $rid = 'win-x64';   $name = 'windows-x86_64'; $wix = 'x64' }
        'arm64' { $rid = 'win-arm64'; $name = 'windows-arm64';  $wix = 'ARM64' }
    }
    $archive = Join-Path $Release "$Product-$name.zip"
    if (-not (Test-Path $archive)) { throw "missing $archive" }

    # The files to install: app\, server\ as in the zip, and doc\ taken out of it.
    $folder = Join-Path $Work 'msi' $platform
    $payload = Join-Path $folder 'payload'
    if (Test-Path $payload) { Remove-Item -Recurse -Force $payload }
    Expand-Archive -Path $archive -DestinationPath (Join-Path $payload 'server')
    Move-Item (Join-Path $payload 'server' 'doc') (Join-Path $payload 'doc')

    dotnet publish $project -c Release -r $rid "-p:Version=$Version" `
        --artifacts-path (Join-Path $Work 'artifacts') -o (Join-Path $payload 'app')
    if ($LASTEXITCODE -ne 0) { throw "app publish failed for $rid" }
    Move-Item (Join-Path $payload 'app' 'licenses' '*') (Join-Path $payload 'doc' 'licenses')
    Remove-Item (Join-Path $payload 'app' 'licenses')

    # The WiX build keeps its intermediate and output files in the work folder.
    $out = Join-Path $folder 'out'
    dotnet build (Join-Path $PSScriptRoot 'Installer.wixproj') -c Release "-p:Platform=$wix" `
        "-p:ProductVersion=$Version" "-p:Payload=$payload" "-p:ProductCommand=$Product" `
        "-p:ProductName=$($descriptor.PRODUCT_NAME)" "-p:ProductId=$($descriptor.PRODUCT_WINDOWS_ID)" `
        "-p:ProductPort=$($descriptor.PRODUCT_PORT)" "-p:ProductAllPorts=$($descriptor.PRODUCT_WINDOWS_ALL_PORTS)" `
        "-p:ProductUpgradeCode=$($descriptor.PRODUCT_WINDOWS_UPGRADE_CODE)" "-p:ProductIcon=$icon" `
        "-p:ProductApp=$($app.AssemblyName)" "-p:ProductTray=$($app.TrayApp)" `
        "-p:BaseIntermediateOutputPath=$(Join-Path $folder 'obj')$([IO.Path]::DirectorySeparatorChar)" -o $out
    if ($LASTEXITCODE -ne 0) { throw "installer build failed for $platform" }
    Copy-Item (Join-Path $out "$Product.msi") (Join-Path $Release "$Product-$name.msi") -Force
}
