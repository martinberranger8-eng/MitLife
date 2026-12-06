#!/bin/bash
# decompile_rvas_new.sh — Décompile les RVAs C# sur le BON binaire (UnityFramework)
set -e
export JAVA_HOME=/home/user/jdk21
export PATH=/home/user/jdk21/bin:$PATH
java -version 2>&1 | head -1
export TMPDIR=/home/user/apollo16/work/ghidra_tmp_new
GHIDRA=/home/user/ghidra_11.4.3_PUBLIC/support/analyzeHeadless
SCRIPT_DIR=/home/user/apollo16/ios-reverse-skills-full/skill/scripts/ghidra
CHUNKS=/home/user/apollo16/work/redownload/il2cpp_section_out
RVAS=/home/user/apollo16/work/rvas_per_chunk_new
OUT=/home/user/apollo16/work/rva_bodies_v3
mkdir -p "$OUT" "$TMPDIR"

CHUNKS_TO_PROCESS="3 4 5 7 8 9 10 11"

for i in $CHUNKS_TO_PROCESS; do
  RVAS_FILE="$RVAS/rvas_chunk_${i}.txt"
  if [ ! -f "$RVAS_FILE" ]; then
    continue
  fi
  COUNT=$(wc -l < "$RVAS_FILE")
  if [ "$COUNT" -eq 0 ]; then
    echo "chunk $i: no RVAs, skipping"
    continue
  fi

  ELF="$CHUNKS/il2cpp_chunk_${i}.elf"
  PROJ="/home/user/apollo16/work/ghidra_proj_new_${i}"
  CHUNK_OUT="$OUT/chunk_${i}"
  echo "========== CHUNK $i : $COUNT RVAs =========="

  rm -rf "$PROJ"
  mkdir -p "$PROJ"

  "$GHIDRA" "$PROJ" "il2cpp_rva_new_${i}" \
    -import "$ELF" \
    -noanalysis \
    -scriptPath "$SCRIPT_DIR" \
    -postScript DefineAndDecompileAtRVAs.java "$RVAS_FILE" "$CHUNK_OUT" "$i" "$COUNT" 2>&1 | grep -E "DefineAndDecompileAtRVAs|RVAs to process|DONE|Processed|ERROR|error"

  echo "chunk $i exit: ${PIPESTATUS[0]}"
  rm -rf "$PROJ"
  echo "chunk $i: produced $(find "$CHUNK_OUT" -name '*.c' 2>/dev/null | wc -l) files"
  echo "Memory after chunk $i:"
  free -m | head -2
  echo "---"
  sleep 3
done

echo "========== ALL CHUNKS DONE =========="
echo "Total .c files:"
find "$OUT" -name '*.c' | wc -l
df -h / | tail -1
