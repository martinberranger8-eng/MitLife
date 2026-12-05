#!/bin/bash
# decompile_batches.sh — Décompile par batches de 500 RVAs avec heap limitée
# Évite le crash mémoire sur les gros chunks.
set -e
export JAVA_HOME=/home/user/jdk21
export PATH=/home/user/jdk21/bin:$PATH
export TMPDIR=/home/user/apollo16/work/ghidra_tmp_batch
GHIDRA=/home/user/ghidra_11.4.3_PUBLIC/support/analyzeHeadless
SCRIPT_DIR=/home/user/apollo16/ios-reverse-skills-full/skill/scripts/ghidra
CHUNKS=/home/user/apollo16/work/redownload/il2cpp_section_out
BATCHES=/home/user/apollo16/work/rvas_batches
OUT=/home/user/apollo16/work/rva_bodies_v3
mkdir -p "$OUT" "$TMPDIR"

# Heap limitée à 512MB pour ne pas saturer la mémoire
MAXMEM=512M

for batch_file in $(ls "$BATCHES"/batch_*.txt | sort -t_ -k2 -n); do
    batch_name=$(basename "$batch_file" .txt)
    # Extraire chunk_num et batch_num
    chunk_num=$(echo "$batch_name" | sed 's/batch_\([0-9]*\)_.*/\1/')
    batch_num=$(echo "$batch_name" | sed 's/batch_[0-9]*_\(.*\)/\1/')

    ELF="$CHUNKS/il2cpp_chunk_${chunk_num}.elf"
    CHUNK_OUT="$OUT/chunk_${chunk_num}"
    PROJ="/home/user/apollo16/work/ghidra_proj_batch_${batch_name}"

    COUNT=$(wc -l < "$batch_file")
    echo "========== ${batch_name} : $COUNT RVAs (chunk $chunk_num) =========="

    # Ne pas relancer si le batch est déjà produit (vérifier par RVA)
    SKIP=0
    while read rva; do
        if [ -f "$CHUNK_OUT/$rva.c" ]; then
            SKIP=1
            break
        fi
    done < "$batch_file"
    if [ "$SKIP" -eq 1 ]; then
        echo "  ${batch_name}: déjà produit, skip"
        rm -rf "$PROJ"
        continue
    fi

    rm -rf "$PROJ"
    mkdir -p "$PROJ"

    # Timeout de 5 minutes par batch pour éviter de bloquer sur une fonction complexe
    timeout 300 "$GHIDRA" "$PROJ" "batch_${batch_name}" \
      -import "$ELF" \
      -noanalysis \
      -scriptPath "$SCRIPT_DIR" \
      -postScript DefineAndDecompileAtRVAs.java "$batch_file" "$CHUNK_OUT" "$chunk_num" "$COUNT" 2>&1 | grep -E "DefineAndDecompileAtRVAs|RVAs to process|DONE|Processed|ERROR|error" | head -10

    echo "  exit: ${PIPESTATUS[0]}"
    rm -rf "$PROJ"
    echo "  chunk $chunk_num: $(find "$CHUNK_OUT" -name '*.c' 2>/dev/null | wc -l) corps au total"
    echo "---"
    sleep 2
done

echo "========== ALL BATCHES DONE =========="
echo "Total .c files:"
find "$OUT" -name '*.c' | wc -l
df -h / | tail -1
