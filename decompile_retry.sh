#!/bin/bash
# decompile_retry.sh — Décompile les RVAs manquants du chunk 4 (batches de 100)
set -e
export JAVA_HOME=/home/user/jdk21
export PATH=/home/user/jdk21/bin:$PATH
export TMPDIR=/home/user/apollo16/work/ghidra_tmp_retry
GHIDRA=/home/user/ghidra_11.4.3_PUBLIC/support/analyzeHeadless
SCRIPT_DIR=/home/user/apollo16/ios-reverse-skills-full/skill/scripts/ghidra
CHUNKS=/home/user/apollo16/work/redownload/il2cpp_section_out
BATCHES=/home/user/apollo16/work/rvas_batches_retry
OUT=/home/user/apollo16/work/rva_bodies_v3
mkdir -p "$OUT" "$TMPDIR"

for batch_file in $(ls "$BATCHES"/retry_4_*.txt | sort -t_ -k3 -n); do
    batch_name=$(basename "$batch_file" .txt)
    chunk_num=4

    ELF="$CHUNKS/il2cpp_chunk_${chunk_num}.elf"
    CHUNK_OUT="$OUT/chunk_${chunk_num}"
    PROJ="/home/user/apollo16/work/ghidra_proj_retry_${batch_name}"

    COUNT=$(wc -l < "$batch_file")
    echo "========== ${batch_name} : $COUNT RVAs =========="

    # Skip si déjà produit
    SKIP=0
    while read rva; do
        rva_norm=$(echo "$rva" | tr 'A-F' 'a-f')
        if [ -f "$CHUNK_OUT/0${rva_norm}.c" ] || [ -f "$CHUNK_OUT/${rva_norm}.c" ]; then
            SKIP=1
            break
        fi
    done < "$batch_file"
    if [ "$SKIP" -eq 1 ]; then
        echo "  déjà produit, skip"
        rm -rf "$PROJ"
        continue
    fi

    rm -rf "$PROJ"
    mkdir -p "$PROJ"

    timeout 180 "$GHIDRA" "$PROJ" "retry_${batch_name}" \
      -import "$ELF" \
      -noanalysis \
      -scriptPath "$SCRIPT_DIR" \
      -postScript DefineAndDecompileAtRVAs.java "$batch_file" "$CHUNK_OUT" "$chunk_num" "$COUNT" 2>&1 | grep -E "DefineAndDecompileAtRVAs|RVAs to process|DONE|Processed|ERROR|error" | head -10

    echo "  exit: ${PIPESTATUS[0]}"
    rm -rf "$PROJ"
    echo "  chunk 4: $(find "$CHUNK_OUT" -name '*.c' | wc -l) corps au total"
    echo "---"
    sleep 2
done

echo "========== RETRY DONE =========="
echo "Total .c files:"
find "$OUT" -name '*.c' | wc -l
