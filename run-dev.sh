#!/usr/bin/env bash
set -Eeuo pipefail

repo_root="$(cd -- "$(dirname -- "${BASH_SOURCE[0]}")" && pwd)"
client_dir="$repo_root/client"
dotnet_root="${DOTNET_ROOT:-$HOME/dotnet/sdk}"
dotnet_host="$dotnet_root/dotnet"
api_pid=""
vite_pid=""

if [[ -z "${DOTNET_ROOT:-}" && ! -x "$dotnet_host" ]]; then
    case "$(uname -s)" in
        MINGW*|MSYS*|UCRT*|CYGWIN*)
            dotnet_root="/c/Program Files/dotnet"
            dotnet_host="$dotnet_root/dotnet"
            ;;
    esac
fi

export DOTNET_ROOT="$dotnet_root"

if [[ ! -x "$dotnet_host" ]]; then
    printf 'Cannot find an executable .NET host at %s\n' "$dotnet_host" >&2
    exit 1
fi

for command_name in curl npm node; do
    if ! command -v "$command_name" >/dev/null 2>&1; then
        printf 'Required command not found: %s\n' "$command_name" >&2
        exit 1
    fi
done

cd "$repo_root"

if ! "$dotnet_host" --list-runtimes | grep -q '^Microsoft.AspNetCore.App 10\.'; then
    printf 'The .NET host at %s cannot find the ASP.NET Core 10 runtime.\n' "$dotnet_host" >&2
    exit 1
fi

if [[ ! -x "$client_dir/node_modules/.bin/vite" ]]; then
    printf 'Restoring React client dependencies...\n'
    (cd "$client_dir" && npm ci)
fi

cleanup() {
    local exit_code=$?
    trap - EXIT INT TERM

    for pid in "$vite_pid" "$api_pid"; do
        if [[ -n "$pid" ]]; then
            kill "$pid" 2>/dev/null || true
        fi
    done

    for pid in "$vite_pid" "$api_pid"; do
        if [[ -n "$pid" ]]; then
            wait "$pid" 2>/dev/null || true
        fi
    done

    exit "$exit_code"
}

trap cleanup EXIT
trap 'exit 130' INT
trap 'exit 143' TERM

printf 'Using .NET SDK %s from %s\n' "$("$dotnet_host" --version)" "$dotnet_host"

"$dotnet_host" run --project "$repo_root/Banquero/Banquero.csproj" --urls http://localhost:5000 &
api_pid=$!

api_ready=false
for _ in {1..30}; do
    if curl --silent --fail http://localhost:5000/api/simulation >/dev/null; then
        api_ready=true
        break
    fi

    if ! kill -0 "$api_pid" 2>/dev/null; then
        printf 'The simulation API stopped before it became ready.\n' >&2
        exit 1
    fi

    sleep 1
done

if [[ "$api_ready" != true ]]; then
    printf 'The simulation API did not become ready at http://localhost:5000.\n' >&2
    exit 1
fi

(
    cd "$client_dir"
    exec ./node_modules/.bin/vite --host 127.0.0.1
) &
vite_pid=$!

printf '\nBanquero is running at http://localhost:5173/\n'
printf 'The simulation API is at http://localhost:5000/.\n'
printf 'Press Ctrl+C to stop both servers.\n\n'

wait -n "$api_pid" "$vite_pid"
