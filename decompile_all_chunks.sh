#!/bin/bash
# Decompile il2cpp section in 16MB chunks with Ghidra headless
set -e
export PATH=/home/user/jdk21/jdk-21.0.5+11/bin:$PATH
export JAVA_HOME=/home/user/jdk21/jdk-21.0.5+11
export TMPDIR=/home/user/apollo16/work/ghidra_tmp
GHIDRA=/home/user/ghidra_1143/ghidra_11.4.3_PUBLIC/support/analyzeHeadless
SCRIPT=/home/user/apollo16/ios-reverse-skills-full/skill/scripts/ghidra
CHUNKS=/home/user/apollo16/work/il2cpp_chunks
OUT=/home/user/apollo16/work/decompiled_il2cpp
mkdir -p "$OUT" "$TMPDIR"

# Copy chunks to expected location
mkdir -p "$CHUNKS"
cp /home/user/apollo16/work/il2cpp_chunk_*.elf "$CHUNKS/"

COMBINED_INDEX="$OUT/function-index-combined.txt"
echo "# Function index for RVA mapping" > "$COMBINED_INDEX"
echo "# Format: entryPointAddress | name | size" >> "$COMBINED_INDEX"
echo "" >> "$COMBINED_INDEX"

for i in 0 1 2 3 4; do
  ELF="$CHUNKS/il2cpp_chunk_${i}.elf"
  PROJ="/home/user/apollo16/work/ghidra_il2cpp_chunk_${i}"
  CHUNK_OUT="$OUT/chunk_${i}"
  echo "========== CHUNK $i : $ELF =========="
  rm -rf "$PROJ"
  mkdir -p "$PROJ"
  "$GHIDRA" "$PROJ" "il2cpp_chunk_${i}" \
    -import "$ELF" \
    -scriptPath "$SCRIPT" \
    -postScript DecompileAllFunctions.java "$CHUNK_OUT" 2>&1 | tail -5
  echo "chunk $i exit: ${PIPESTATUS[0]}"
  if [ -f "$CHUNK_OUT/function-index.txt" ]; then
    grep -v '^#' "$CHUNK_OUT/function-index.txt" >> "$COMBINED_INDEX"
    echo "chunk $i: function-index lines appended"
  else
    echo "chunk $i: NO function-index.txt!"
  fi
  if [ -f "$CHUNK_OUT/decompiled-all.c" ]; then
    echo "" >> "$COMBINED_INDEX"
    echo "chunk $i: decompiled-all.c $(wc -c < "$CHUNK_OUT/decompiled-all.c") bytes"
  fi
  rm -rf "$PROJ"
  echo "chunk $i: project cleaned, disk:"
  df -h / | tail -1
done

echo "========== ALL CHUNKS DONE =========="
echo "Combined index lines: $(wc -l < "$COMBINED_INDEX")"
df -h / | tail -1
