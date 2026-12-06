#!/bin/bash
# decompile_all_dlls.sh — Décompile toutes les Dummy DLLs en C# avec ILSpy
set -e
export DOTNET_ROOT=/home/user/dotnet
export PATH=$DOTNET_ROOT:$PATH:/home/user/.dotnet/tools
export DOTNET_CLI_TELEMETRY_OPTOUT=1
export DOTNET_ROLL_FORWARD=LatestMajor

DLL_DIR=/home/user/apollo16/work/il2cpp_dump/DummyDll
OUT_DIR=/home/user/apollo16/work/csharp_source
mkdir -p "$OUT_DIR"

for dll in "$DLL_DIR"/*.dll; do
    name=$(basename "$dll" .dll)
    # Ne pas re-décompiler si déjà fait
    if [ -d "$OUT_DIR/$name" ]; then
        count=$(find "$OUT_DIR/$name" -name "*.cs" 2>/dev/null | wc -l)
        if [ "$count" -gt 0 ]; then
            echo "$name: already done ($count files), skipping"
            continue
        fi
    fi

    echo "=== Décompilation: $name ==="
    ilspycmd -p -o "$OUT_DIR/$name" "$dll" 2>&1 | grep -E "error|Error|Exception" | head -3 || true
    count=$(find "$OUT_DIR/$name" -name "*.cs" 2>/dev/null | wc -l)
    echo "$name: $count fichiers C# générés"
done

echo "=== TOTAL ==="
find "$OUT_DIR" -name "*.cs" | wc -l
du -sh "$OUT_DIR"
