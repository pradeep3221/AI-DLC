#!/usr/bin/env bash
# ===========================================================================
# AI-DLC Quick Start — launch starters for local development (macOS / Linux)
# ===========================================================================
# Usage:
#   ./scripts/dev-start.sh [start|scaffold|list] [--stack dotnet|python|react|all] [--type <project-type>]
#
# Examples:
#   ./scripts/dev-start.sh                                # start greenfield full stack
#   ./scripts/dev-start.sh start --stack python           # start only python backend
#   ./scripts/dev-start.sh scaffold --type cloud-migration --stack all
#   ./scripts/dev-start.sh list
# ===========================================================================
set -euo pipefail

ROOT_DIR="$(cd "$(dirname "$0")/.." && pwd)"

# ---------------------------------------------------------------------------
# Defaults
# ---------------------------------------------------------------------------
ACTION="start"
STACK="all"
PROJECT_TYPE="greenfield"

VALID_TYPES=(
  greenfield cloud-migration digital-transformation legacy-modernization
  api-integration data-platform ai-ml event-driven iot saas-product
  microservices low-code-extension
)

# ---------------------------------------------------------------------------
# Argument parsing
# ---------------------------------------------------------------------------
while [[ $# -gt 0 ]]; do
  case "$1" in
    start|scaffold|list)
      ACTION="$1"; shift ;;
    --stack|-s)
      STACK="$2"; shift 2 ;;
    --type|-t)
      PROJECT_TYPE="$2"; shift 2 ;;
    -h|--help)
      echo "Usage: $0 [start|scaffold|list] [--stack dotnet|python|react|all] [--type <project-type>]"
      echo ""
      echo "Actions:"
      echo "  start     Launch dev servers (default)"
      echo "  scaffold  Copy greenfield template into a new project-type directory"
      echo "  list      Show all project types and their scaffold status"
      echo ""
      echo "Options:"
      echo "  --stack, -s   dotnet | python | react | all  (default: all)"
      echo "  --type,  -t   Project type                   (default: greenfield)"
      echo ""
      echo "Valid project types:"
      printf "  %s\n" "${VALID_TYPES[@]}"
      exit 0 ;;
    *)
      echo "❌  Unknown argument: $1"; echo "Run $0 --help for usage."; exit 1 ;;
  esac
done

# ---------------------------------------------------------------------------
# Validate inputs
# ---------------------------------------------------------------------------
validate_type() {
  local valid=false
  for t in "${VALID_TYPES[@]}"; do
    [[ "$t" == "$PROJECT_TYPE" ]] && valid=true && break
  done
  if [[ "$valid" == false ]]; then
    echo "❌  Invalid project type: $PROJECT_TYPE"
    echo "   Valid types: ${VALID_TYPES[*]}"
    exit 1
  fi
}

# ---------------------------------------------------------------------------
# Helper: assert that a starter path exists
# ---------------------------------------------------------------------------
assert_project_path() {
  local path="$1"
  if [[ ! -d "$path" ]]; then
    echo ""
    echo "❌  Path not found: $path"
    echo "   The '$PROJECT_TYPE' starter for this stack has not been scaffolded yet."

    local parent
    parent="$(dirname "$(dirname "$path")")"
    if [[ -d "$parent" ]]; then
      echo "   Available project types for this stack:"
      for d in "$parent"/*/; do
        [[ -d "$d" ]] && echo "     • $(basename "$d")"
      done
    fi

    echo ""
    echo "   💡 Run the following to scaffold it:"
    echo "      ./scripts/dev-start.sh scaffold --type $PROJECT_TYPE --stack $STACK"
    exit 1
  fi
}

# ---------------------------------------------------------------------------
# Scaffold: copy greenfield template into a new project-type directory
# ---------------------------------------------------------------------------
do_scaffold() {
  local stack_name="$1" base_dir="$2"
  local source_path="$base_dir/greenfield/starter"
  local target_path="$base_dir/$PROJECT_TYPE/starter"

  if [[ -d "$target_path" ]]; then
    echo "   ⚠️  $stack_name/$PROJECT_TYPE/starter already exists — skipping."
    return
  fi

  if [[ ! -d "$source_path" ]]; then
    echo "   ⚠️  No greenfield template at $source_path — creating empty structure."
    mkdir -p "$target_path"
    echo "   📁 Created empty: $target_path"
    return
  fi

  echo "   📋 Copying greenfield → $PROJECT_TYPE for $stack_name..."
  cp -R "$source_path" "$target_path"

  cat > "$target_path/SCAFFOLDED.md" <<EOF
# $PROJECT_TYPE Starter ($stack_name)
Scaffolded from greenfield template on $(date '+%Y-%m-%d %H:%M').
Customize this starter for $PROJECT_TYPE-specific patterns.
EOF

  echo "   ✅ $stack_name/$PROJECT_TYPE/starter created."
}

# ---------------------------------------------------------------------------
# List: show project types and scaffold status
# ---------------------------------------------------------------------------
do_list() {
  echo ""
  echo "📋  Project Types & Scaffold Status"
  echo "======================================================================"

  local stacks=("python:$ROOT_DIR/project-starters/02-backend/python" "dotnet:$ROOT_DIR/project-starters/02-backend/dotnet" "react:$ROOT_DIR/project-starters/03-frontend/react")

  for type in "${VALID_TYPES[@]}"; do
    local statuses=""
    for entry in "${stacks[@]}"; do
      local name="${entry%%:*}"
      local path="${entry#*:}"
      if [[ -d "$path/$type/starter" ]]; then
        statuses+="✅ $name  |  "
      else
        statuses+="⬜ $name  |  "
      fi
    done
    statuses="${statuses%  |  }"  # trim trailing separator
    printf "  %-30s %s\n" "$type" "$statuses"
  done
  echo ""
}

# ---------------------------------------------------------------------------
# Start functions
# ---------------------------------------------------------------------------
start_python() {
  local project_path="$ROOT_DIR/project-starters/02-backend/python/$PROJECT_TYPE/starter"
  assert_project_path "$project_path"
  echo ""
  echo "🐍  Starting Python FastAPI backend ($PROJECT_TYPE)..."
  cd "$project_path"
  python3 -m venv .venv 2>/dev/null || true
  # shellcheck disable=SC1091
  source .venv/bin/activate
  pip install -q -r requirements.txt -r requirements-dev.txt
  echo "   → http://localhost:8000/docs"
  uvicorn src.main:app --reload --port 8000
}

start_dotnet() {
  local project_path="$ROOT_DIR/project-starters/02-backend/dotnet/$PROJECT_TYPE/starter"
  assert_project_path "$project_path"
  echo ""
  echo "🔷  Starting .NET backend ($PROJECT_TYPE)..."
  cd "$project_path"
  dotnet restore -q
  echo "   → https://localhost:5001/swagger"
  dotnet watch run --project src/AiDlc.Starter.API
}

start_react() {
  local project_path="$ROOT_DIR/project-starters/03-frontend/react/$PROJECT_TYPE/starter"
  assert_project_path "$project_path"
  echo ""
  echo "⚛️   Starting React frontend ($PROJECT_TYPE)..."
  cd "$project_path"
  npm install --silent
  echo "   → http://localhost:5173"
  npm run dev
}

# ---------------------------------------------------------------------------
# Main dispatcher
# ---------------------------------------------------------------------------
case "$ACTION" in
  list)
    do_list
    ;;
  scaffold)
    validate_type
    echo ""
    echo "🏗️   Scaffolding '$PROJECT_TYPE' starters..."
    case "$STACK" in
      python) do_scaffold "python" "$ROOT_DIR/project-starters/02-backend/python" ;;
      dotnet) do_scaffold "dotnet" "$ROOT_DIR/project-starters/02-backend/dotnet" ;;
      react)  do_scaffold "react"  "$ROOT_DIR/project-starters/03-frontend/react" ;;
      all)
        do_scaffold "python" "$ROOT_DIR/project-starters/02-backend/python"
        do_scaffold "dotnet" "$ROOT_DIR/project-starters/02-backend/dotnet"
        do_scaffold "react"  "$ROOT_DIR/project-starters/03-frontend/react"
        ;;
      *) echo "❌  Invalid stack: $STACK"; exit 1 ;;
    esac
    echo ""
    echo "🎉  Scaffold complete. Run with:"
    echo "   ./scripts/dev-start.sh start --type $PROJECT_TYPE"
    ;;
  start)
    validate_type
    case "$STACK" in
      python) start_python ;;
      dotnet) start_dotnet ;;
      react)  start_react ;;
      all)
        echo ""
        echo "🚀  Starting full stack — $PROJECT_TYPE (Python backend + React frontend)..."
        echo "   Tip: use 'docker compose up --build' for the containerized version."
        start_python &
        sleep 3
        start_react
        ;;
      *) echo "❌  Invalid stack: $STACK"; exit 1 ;;
    esac
    ;;
esac
