#!/bin/bash
# decompile_all_chunks_v2.sh — Décompile tous les chunks ELF ET_DYN avec Ghidra headless
# Chunks de 4MB, type ET_DYN avec PT_LOAD pour analyse aarch64 automatique
set -e
export JAVA_HOME=/home/user/jdk-21.0.5+11
export PATH=$JAVA_HOME/bin:$PATH
export TMPDIR=/home/user/apollo16/work/ghidra_tmp
GHIDRA=/home/user/ghidra_11.4.3_PUBLIC/support/analyzeHeadless
SCRIPT=/home/user/apollo16/ios-reverse-skills-full/skill/scripts/ghidra
CHUNKS=/home/user/apollo16/work/il2cpp_section_out
OUT=/home/user/apollo16/work/decompiled_il2cpp
mkdir -p "$OUT" "$TMPDIR"

COMBINED_INDEX="$OUT/function-index-combined.txt"
echo "# Function index for RVA mapping" > "$COMBINED_INDEX"
echo "# Format: entryPointAddress | name | size" >> "$COMBINED_INDEX"
echo "" >> "$COMBINED_INDEX"

for i in $(seq 0 16); do
  ELF="$CHUNKS/il2cpp_chunk_${i}.elf"
  PROJ="/home/user/apollo16/work/ghidra_proj_chunk_${i}"
  CHUNK_OUT="$OUT/chunk_${i}"
  echo "========== CHUNK $i : $ELF =========="
  rm -rf "$PROJ"
  mkdir -p "$PROJ"
  GHIDRA_JAVA_OPTIONS="-Xms128m -Xmx512m" "$GHIDRA" "$PROJ" "il2cpp_chunk_${i}" \
    -import "$ELF" \
    -scriptPath "$SCRIPT" \
    -postScript DecompileAllFunctions.java "$CHUNK_OUT" 2>&1 | grep -E "DecompileAllFunctions|functions found|Decompilation complete|Killed"
  echo "chunk $i exit: ${PIPESTATUS[0]}"
  if [ -f "$CHUNK_OUT/function-index.txt" ]; then
    grep -v '^#' "$CHUNK_OUT/function-index.txt" >> "$COMBINED_INDEX" 2>/dev/null || true
    echo "chunk $i: function-index lines appended"
  fi
  if [ -f "$CHUNK_OUT/decompilation-summary.txt" ]; then
    echo "chunk $i: $(grep -c 'FUN_\|entry' "$CHUNK_OUT/decompilation-summary.txt") functions in summary"
  fi
  rm -rf "$PROJ"
  df -h / | tail -1
done

echo "========== ALL CHUNKS DONE =========="
echo "Combined index lines: $(wc -l < "$COMBINED_INDEX")"
df -h / | tail -1
