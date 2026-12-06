#!/bin/bash
# decompile_rvas_remaining.sh — Traite les chunks restants (9, 10, 11, 12, 13, 15, 16)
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

for i in 9 10 11 12 13 15 16; do
  RVAS_FILE="$RVAS/rvas_chunk_${i}.txt"
  if [ ! -f "$RVAS_FILE" ]; then
    continue
  fi
  COUNT=$(wc -l < "$RVAS_FILE")
  if [ "$COUNT" -eq 0 ]; then
    echo "chunk $i: no RVAs, skipping"
    continue
  fi

  # Compter combien sont déjà produits (resume)
  PRODUCED=$(find "$OUT/chunk_${i}" -name "*.c" 2>/dev/null | wc -l)
  echo "chunk $i: $COUNT total, $PRODUCED already produced"
  if [ "$PRODUCED" -ge "$COUNT" ]; then
    echo "chunk $i: already complete, skipping"
    continue
  fi

  ELF="$CHUNKS/il2cpp_chunk_${i}.elf"
  PROJ="/home/user/apollo16/work/ghidra_proj_rva_${i}"
  CHUNK_OUT="$OUT/chunk_${i}"
  echo "========== CHUNK $i : $COUNT RVAs =========="

  rm -rf "$PROJ"
  mkdir -p "$PROJ"

  "$GHIDRA" "$PROJ" "il2cpp_rva_${i}" \
    -import "$ELF" \
    -noanalysis \
    -scriptPath "$SCRIPT" \
    -postScript DefineAndDecompileAtRVAs.java "$RVAS_FILE" "$CHUNK_OUT" "$i" 20 \
    2>&1 | grep -E "DefineAndDecompileAtRVAs|RVAs to process|processed|DONE|created=|ERROR"

  echo "chunk $i exit: ${PIPESTATUS[0]}"
  rm -rf "$PROJ"
  echo "chunk $i: now has $(find "$CHUNK_OUT" -name '*.c' 2>/dev/null | wc -l) files"
  free -m | head -2
  echo "---"
  sleep 3
done

echo "========== ALL CHUNKS DONE =========="
echo "Total .c files:"
find "$OUT" -name "*.c" | wc -l
df -h / | tail -1
