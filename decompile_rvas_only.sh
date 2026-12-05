#!/bin/bash
# decompile_rvas_only.sh — Décompile uniquement les RVAs cibles avec Ghidra headless
# Utilise -noanalysis pour éviter l'analyse automatique coûteuse en mémoire
set -e
export JAVA_HOME=/home/user/jdk-21.0.5+11
export PATH=$JAVA_HOME/bin:$PATH
export TMPDIR=/home/user/apollo16/work/ghidra_tmp
GHIDRA=/home/user/ghidra_11.4.3_PUBLIC/support/analyzeHeadless
SCRIPT=/home/user/apollo16/ios-reverse-skills-full/skill/scripts/ghidra
CHUNKS=/home/user/apollo16/work/il2cpp_section_out
RVAS=/home/user/apollo16/work/rvas_per_chunk
OUT=/home/user/apollo16/work/rva_bodies_v2
mkdir -p "$OUT" "$TMPDIR"

for i in $(seq 0 16); do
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
  PROJ="/home/user/apollo16/work/ghidra_proj_rva_${i}"
  CHUNK_OUT="$OUT/chunk_${i}"
  echo "========== CHUNK $i : $COUNT RVAs =========="

  rm -rf "$PROJ" "$CHUNK_OUT"
  mkdir -p "$PROJ" "$CHUNK_OUT"

  GHIDRA_JAVA_OPTIONS="-Xms64m -Xmx384m" "$GHIDRA" "$PROJ" "il2cpp_rva_${i}" \
    -import "$ELF" \
    -noanalysis \
    -scriptPath "$SCRIPT" \
    -postScript DefineAndDecompileAtRVAs.java "$RVAS_FILE" "$CHUNK_OUT" "$i" \
    2>&1 | grep -E "DefineAndDecompileAtRVAs|RVAs to process|processed|DONE|created=|ERROR"

  echo "chunk $i exit: ${PIPESTATUS[0]}"
  rm -rf "$PROJ"
  df -h / | tail -1
done

echo "========== ALL CHUNKS DONE =========="
echo "Total .c files:"
find "$OUT" -name "*.c" | wc -l
df -h / | tail -1
