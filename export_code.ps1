param(
    [string]$OutputFile = "code_export.txt"
)

$scriptPath = Split-Path -Parent $MyInvocation.MyCommand.Path
Set-Location $scriptPath

$excludeDirs = @('.git', '.vs', 'bin', 'obj', 'publish', 'packages', 'node_modules', 'TestResults')
$includeExt = @('.cs', '.xaml', '.csproj', '.sln', '.json', '.md', '.ps1', '.bat', '.iss')

Write-Host "SoundMixer Pro - Code Export" -ForegroundColor Cyan

$output = New-Object System.Text.StringBuilder

[void]$output.AppendLine("================================================================")
[void]$output.AppendLine("  SoundMixer Pro - Complete Project Snapshot")
[void]$output.AppendLine("  Generated: $(Get-Date -Format 'yyyy-MM-dd HH:mm:ss')")
[void]$output.AppendLine("================================================================")
[void]$output.AppendLine("")

# ---- PART 1: Directory tree ----
[void]$output.AppendLine("================================================================")
[void]$output.AppendLine("  DIRECTORY STRUCTURE")
[void]$output.AppendLine("================================================================")
[void]$output.AppendLine("")

function Get-Tree {
    param([string]$Path, [string]$Prefix)

    $items = Get-ChildItem -Path $Path -ErrorAction SilentlyContinue |
        Where-Object { $_.Name -notin $excludeDirs } |
        Sort-Object @{Expression={$_.PSIsContainer}; Descending=$true}, Name

    for ($i = 0; $i -lt $items.Count; $i++) {
        $item = $items[$i]
        $isLast = ($i -eq $items.Count - 1)
        $marker = if ($isLast) { "+-- " } else { "|-- " }
        $childPrefix = if ($isLast) { "    " } else { "|   " }

        if ($item.PSIsContainer) {
            [void]$output.AppendLine("$Prefix$marker$($item.Name)/")
            Get-Tree -Path $item.FullName -Prefix "$Prefix$childPrefix"
        } else {
            $ext = $item.Extension.ToLower()
            if ($ext -in $includeExt -or $item.Name -eq '.gitignore' -or $item.Name -eq 'LICENSE') {
                [void]$output.AppendLine("$Prefix$marker$($item.Name)")
            }
        }
    }
}

[void]$output.AppendLine("SoundMixer/")
Get-Tree -Path $scriptPath -Prefix ""
[void]$output.AppendLine("")

# ---- PART 2: File contents ----
[void]$output.AppendLine("================================================================")
[void]$output.AppendLine("  SOURCE CODE")
[void]$output.AppendLine("================================================================")
[void]$output.AppendLine("")

$allFiles = Get-ChildItem -Path $scriptPath -Recurse -File -ErrorAction SilentlyContinue |
    Where-Object {
        ($_.Extension.ToLower() -in $includeExt -or $_.Name -eq '.gitignore' -or $_.Name -eq 'LICENSE') -and
        -not ($_.FullName -match '\\(\.git|\.vs|bin|obj|publish|packages)')
    } |
    Sort-Object FullName

Write-Host "Found $($allFiles.Count) files" -ForegroundColor Yellow

$counter = 0
foreach ($file in $allFiles) {
    $counter++
    $rel = $file.FullName.Replace($scriptPath, "").TrimStart('\')
    Write-Host "  [$counter/$($allFiles.Count)] $rel" -ForegroundColor Gray

    [void]$output.AppendLine("----------------------------------------------------------------")
    [void]$output.AppendLine("  FILE: $rel")
    [void]$output.AppendLine("----------------------------------------------------------------")
    [void]$output.AppendLine("")

    try {
        $content = Get-Content -Path $file.FullName -Raw -Encoding UTF8
        if ($content) {
            [void]$output.AppendLine($content)
        } else {
            [void]$output.AppendLine("  [EMPTY FILE]")
        }
    } catch {
        [void]$output.AppendLine("  [ERROR: $_]")
    }

    [void]$output.AppendLine("")
}

[void]$output.AppendLine("================================================================")
[void]$output.AppendLine("  END - $counter files exported")
[void]$output.AppendLine("================================================================")

$output.ToString() | Out-File -FilePath $OutputFile -Encoding UTF8

$fileSize = [math]::Round((Get-Item $OutputFile).Length / 1KB, 1)
Write-Host ""
Write-Host "Done! Output: $OutputFile ($fileSize KB, $counter files)" -ForegroundColor Green

Start-Process $OutputFile
