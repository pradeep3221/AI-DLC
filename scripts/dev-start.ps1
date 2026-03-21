# ===========================================================================
# AI-DLC Quick Start — launch starters for local development (Windows)
# ===========================================================================
# Usage:
#   .\scripts\dev-start.ps1 [-Stack dotnet|python|react|all] [-ProjectType <type>]
#   .\scripts\dev-start.ps1 -Action scaffold -ProjectType cloud-migration [-Stack all]
#   .\scripts\dev-start.ps1 -Action list
# ===========================================================================
param(
    [ValidateSet("start", "scaffold", "list")]
    [string]$Action = "start",

    [ValidateSet("dotnet", "python", "react", "all")]
    [string]$Stack = "all",

    [ValidateSet(
        "greenfield",
        "cloud-migration",
        "digital-transformation",
        "legacy-modernization",
        "api-integration",
        "data-platform",
        "ai-ml",
        "event-driven",
        "iot",
        "saas-product",
        "microservices",
        "low-code-extension"
    )]
    [string]$ProjectType = "greenfield"
)

$Root = Split-Path -Parent $PSScriptRoot

# ---------------------------------------------------------------------------
# Helper: validate that a starter path exists before trying to launch it
# ---------------------------------------------------------------------------
function Assert-ProjectPath {
    param([string]$Path)
    if (-not (Test-Path $Path)) {
        Write-Host "`n❌  Path not found: $Path" -ForegroundColor Red
        Write-Host "   The '$ProjectType' starter for this stack has not been scaffolded yet." -ForegroundColor DarkYellow

        $parent = Split-Path $Path | Split-Path   # go up two levels to the stack folder
        if (Test-Path $parent) {
            Write-Host "   Available project types for this stack:" -ForegroundColor DarkYellow
            Get-ChildItem $parent -Directory -ErrorAction SilentlyContinue |
                ForEach-Object { Write-Host "     • $($_.Name)" -ForegroundColor DarkYellow }
        }

        Write-Host "`n   💡 Run the following to scaffold it:" -ForegroundColor Cyan
        Write-Host "      .\scripts\dev-start.ps1 -Action scaffold -ProjectType $ProjectType -Stack $Stack" -ForegroundColor Cyan
        exit 1
    }
}

# ---------------------------------------------------------------------------
# Helper: scaffold a new project type from the greenfield template
# ---------------------------------------------------------------------------
function Invoke-Scaffold {
    param([string]$StackName, [string]$BaseDir)

    $SourcePath = "$BaseDir\greenfield\starter"
    $TargetPath = "$BaseDir\$ProjectType\starter"

    if (Test-Path $TargetPath) {
        Write-Host "   ⚠️  $StackName/$ProjectType/starter already exists — skipping." -ForegroundColor DarkYellow
        return
    }

    if (-not (Test-Path $SourcePath)) {
        Write-Host "   ⚠️  No greenfield template at $SourcePath — creating empty structure." -ForegroundColor DarkYellow
        New-Item -ItemType Directory -Path $TargetPath -Force | Out-Null
        Write-Host "   📁 Created empty: $TargetPath" -ForegroundColor Gray
        return
    }

    Write-Host "   📋 Copying greenfield → $ProjectType for $StackName..." -ForegroundColor Cyan
    Copy-Item -Path $SourcePath -Destination $TargetPath -Recurse -Force

    # Stamp a marker file so developers know the origin
    @"
# $ProjectType Starter ($StackName)
Scaffolded from greenfield template on $(Get-Date -Format 'yyyy-MM-dd HH:mm').
Customize this starter for $ProjectType-specific patterns.
"@ | Set-Content "$TargetPath\SCAFFOLDED.md"

    Write-Host "   ✅ $StackName/$ProjectType/starter created." -ForegroundColor Green
}

# ---------------------------------------------------------------------------
# Action: list — show all available project types and their scaffold status
# ---------------------------------------------------------------------------
function Invoke-List {
    Write-Host "`n📋  Project Types & Scaffold Status" -ForegroundColor Magenta
    Write-Host ("=" * 70)

    $types = @(
        "greenfield", "cloud-migration", "digital-transformation",
        "legacy-modernization", "api-integration", "data-platform",
        "ai-ml", "event-driven", "iot", "saas-product",
        "microservices", "low-code-extension"
    )
    $stacks = @(
        @{ Name = "python"; Path = "$Root\project-starters\02-backend\python" },
        @{ Name = "dotnet"; Path = "$Root\project-starters\02-backend\dotnet" },
        @{ Name = "react";  Path = "$Root\project-starters\03-frontend\react" }
    )

    foreach ($type in $types) {
        $statuses = @()
        foreach ($s in $stacks) {
            $check = "$($s.Path)\$type\starter"
            if (Test-Path $check) { $statuses += "✅ $($s.Name)" }
            else                  { $statuses += "⬜ $($s.Name)" }
        }
        $line = $statuses -join "  |  "
        Write-Host "  $type" -ForegroundColor White -NoNewline
        Write-Host (" " * (30 - $type.Length)) -NoNewline
        Write-Host $line
    }
    Write-Host ""
}

# ---------------------------------------------------------------------------
# Start functions
# ---------------------------------------------------------------------------
function Start-Python {
    $ProjectPath = "$Root\project-starters\02-backend\python\$ProjectType\starter"
    Assert-ProjectPath $ProjectPath
    Write-Host "`n🐍  Starting Python FastAPI backend ($ProjectType)..." -ForegroundColor Green
    Push-Location $ProjectPath
    if (-not (Test-Path ".venv")) { python -m venv .venv }
    & ".venv\Scripts\Activate.ps1"
    pip install -q -r requirements.txt -r requirements-dev.txt
    Write-Host "   → http://localhost:8000/docs"
    uvicorn src.main:app --reload --port 8000
    Pop-Location
}

function Start-Dotnet {
    $ProjectPath = "$Root\project-starters\02-backend\dotnet\$ProjectType\starter"
    Assert-ProjectPath $ProjectPath
    Write-Host "`n🔷  Starting .NET backend ($ProjectType)..." -ForegroundColor Cyan
    Push-Location $ProjectPath
    dotnet restore -q
    Write-Host "   → https://localhost:5001/swagger"
    dotnet watch run --project src\AiDlc.Starter.API
    Pop-Location
}

function Start-React {
    $ProjectPath = "$Root\project-starters\03-frontend\react\$ProjectType\starter"
    Assert-ProjectPath $ProjectPath
    Write-Host "`n⚛️   Starting React frontend ($ProjectType)..." -ForegroundColor Yellow
    Push-Location $ProjectPath
    npm install --silent
    Write-Host "   → http://localhost:5173"
    npm run dev
    Pop-Location
}

# ---------------------------------------------------------------------------
# Main dispatcher
# ---------------------------------------------------------------------------
switch ($Action) {
    "list" {
        Invoke-List
    }
    "scaffold" {
        Write-Host "`n🏗️   Scaffolding '$ProjectType' starters..." -ForegroundColor Magenta
        switch ($Stack) {
            "python" { Invoke-Scaffold "python" "$Root\project-starters\02-backend\python" }
            "dotnet" { Invoke-Scaffold "dotnet" "$Root\project-starters\02-backend\dotnet" }
            "react"  { Invoke-Scaffold "react"  "$Root\project-starters\03-frontend\react" }
            "all"    {
                Invoke-Scaffold "python" "$Root\project-starters\02-backend\python"
                Invoke-Scaffold "dotnet" "$Root\project-starters\02-backend\dotnet"
                Invoke-Scaffold "react"  "$Root\project-starters\03-frontend\react"
            }
        }
        Write-Host "`n🎉  Scaffold complete. Run with:" -ForegroundColor Green
        Write-Host "   .\scripts\dev-start.ps1 -ProjectType $ProjectType" -ForegroundColor Cyan
    }
    "start" {
        switch ($Stack) {
            "python"  { Start-Python }
            "dotnet"  { Start-Dotnet }
            "react"   { Start-React }
            "all"     {
                Write-Host "`n🚀  Starting full stack — $ProjectType (Python backend + React frontend)..." -ForegroundColor Magenta
                Write-Host "   Tip: use 'docker compose up --build' for the containerized version."
                Start-Process powershell -ArgumentList "-NoExit -Command & '$PSCommandPath' -Stack python -ProjectType $ProjectType"
                Start-Sleep 3
                Start-React
            }
        }
    }
}
