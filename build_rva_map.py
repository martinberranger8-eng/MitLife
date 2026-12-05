#!/usr/bin/env python3
"""
build_rva_map.py — Map RVAs from dump.cs to Ghidra-decompiled functions.

Inputs:
  - dump_output/dump.cs : Il2CppDumper output with RVAs + method signatures
  - decompiled_il2cpp/chunk_*/decompilation-summary.txt : Ghidra function index
  - decompiled_il2cpp/chunk_*/decompiled-all.c : Ghidra decompiled C bodies

Output:
  - rva_map.tsv : rva\tmethod_sig\tghidra_addr\tghidra_name\tsize\tchunk
  - rva_bodies/ : {rva:08x}.c files with decompiled bodies
"""
import os
import re
import sys

WORK = "/home/user/apollo16/work"
DUMP_CS = os.path.join(WORK, "dump_output", "dump.cs")
DECOMP_DIR = os.path.join(WORK, "decompiled_il2cpp")
OUT_TSV = os.path.join(WORK, "rva_map.tsv")
OUT_BODIES = os.path.join(WORK, "rva_bodies")

# Base address of each chunk (il2cpp section base = 0x377ac40, 16MB chunks)
CHUNK_BASES = [0x377ac40, 0x477ac40, 0x577ac40, 0x677ac40, 0x777ac40]


def parse_dump_cs(path):
    """Parse dump.cs to extract RVA -> method signature mapping.

    Format:
        |-RVA: 0x59D9674 Offset: 0x59D9674 VA: 0x59D9674
        |-<method name>
    """
    dump = {}
    rva_re = re.compile(r'RVA:\s*0x([0-9a-fA-F]+)')
    with open(path, 'r', errors='replace') as f:
        current_rva = None
        for line in f:
            m = rva_re.search(line)
            if m:
                current_rva = int(m.group(1), 16)
                continue
            if current_rva is not None:
                # Method signature line (starts with |-)
                if line.strip().startswith('|-'):
                    sig = line.strip().lstrip('|-').strip()
                    # Only take the first signature after RVA
                    if sig and not sig.startswith('RVA') and not sig.startswith('Offset') and not sig.startswith('VA'):
                        dump[current_rva] = sig
                        current_rva = None
    return dump


def parse_chunk_summary(path, chunk_idx):
    """Parse Ghidra decompilation-summary.txt.

    Format: FUN_unallocated_0__00000000 | unallocated_0::00000000 | 1 |
    """
    functions = []
    base = CHUNK_BASES[chunk_idx]
    with open(path, 'r', errors='replace') as f:
        for line in f:
            line = line.strip()
            if not line.startswith('FUN_'):
                continue
            # FUN_name | addr | size | security
            parts = [p.strip() for p in line.split('|')]
            if len(parts) < 3:
                continue
            func_name = parts[0]
            addr_str = parts[1]
            size_str = parts[2]
            # addr format: unallocated_0::00000000
            m = re.search(r'::([0-9a-fA-F]+)$', addr_str)
            if not m:
                continue
            offset = int(m.group(1), 16)
            rva = base + offset
            try:
                size = int(size_str)
            except ValueError:
                size = 0
            functions.append((rva, func_name, size, chunk_idx))
    return functions


def extract_bodies(chunk_idx):
    """Extract decompiled C bodies from decompiled-all.c.

    Returns dict: func_name -> body C code
    """
    path = os.path.join(DECOMP_DIR, f"chunk_{chunk_idx}", "decompiled-all.c")
    bodies = {}
    header_re = re.compile(r'^// === (FUN_\S+) @')
    with open(path, 'r', errors='replace') as f:
        lines = f.readlines()
    i = 0
    while i < len(lines):
        m = header_re.match(lines[i])
        if m:
            func_name = m.group(1)
            body_lines = []
            i += 1
            # Skip empty lines and collect body until next header or EOF
            while i < len(lines):
                if header_re.match(lines[i]):
                    break
                body_lines.append(lines[i])
                i += 1
            bodies[func_name] = ''.join(body_lines)
        else:
            i += 1
    return bodies


def main():
    print("[*] Parsing dump.cs...")
    dump = parse_dump_cs(DUMP_CS)
    print(f"    {len(dump)} RVAs from dump.cs")

    print("[*] Parsing Ghidra summaries...")
    all_functions = []
    for i in range(5):
        summary_path = os.path.join(DECOMP_DIR, f"chunk_{i}", "decompilation-summary.txt")
        if not os.path.exists(summary_path):
            print(f"    WARNING: chunk_{i} summary not found, skipping")
            continue
        funcs = parse_chunk_summary(summary_path, i)
        print(f"    chunk_{i}: {len(funcs)} functions")
        all_functions.extend(funcs)

    print(f"    Total Ghidra functions: {len(all_functions)}")

    print("[*] Building RVA mapping (matching dump.cs RVAs to Ghidra functions)...")
    matched = 0
    rows = []
    for rva, func_name, size, chunk_idx in all_functions:
        if rva in dump:
            method_sig = dump[rva]
            rows.append((rva, method_sig, func_name, size, chunk_idx))
            matched += 1

    print(f"    matched: {matched}/{len(all_functions)} ({100*matched/max(1,len(all_functions)):.1f}%)")

    # Write rva_map.tsv
    print(f"[*] Writing rva_map.tsv...")
    with open(OUT_TSV, 'w') as f:
        for rva, method_sig, func_name, size, chunk_idx in rows:
            f.write(f"{rva:08x}\t{method_sig}\t{func_name}\t{size}\t{chunk_idx}\n")
    print(f"    rva_map.tsv: {len(rows)} rows")

    # Extract bodies
    print("[*] Extracting decompiled bodies...")
    os.makedirs(OUT_BODIES, exist_ok=True)
    bodies_written = 0
    for chunk_idx in range(5):
        bodies = extract_bodies(chunk_idx)
        print(f"    chunk_{chunk_idx}: {len(bodies)} bodies extracted")
        # Map bodies to RVAs
        for rva, method_sig, func_name, size, cidx in rows:
            if cidx != chunk_idx:
                continue
            if func_name in bodies:
                body = bodies[func_name]
                rva_hex = f"{rva:08x}"
                out_path = os.path.join(OUT_BODIES, f"{rva_hex}.c")
                with open(out_path, 'w') as f:
                    f.write(f"// RVA: 0x{rva_hex} Ghidra: {func_name} (chunk {chunk_idx})\n")
                    f.write(f"// Method: {method_sig}\n")
                    f.write(body)
                bodies_written += 1
    print(f"    bodies written: {bodies_written}")

    print(f"\n[+] DONE")
    print(f"    rva_map.tsv: {OUT_TSV}")
    print(f"    rva_bodies/: {OUT_BODIES} ({bodies_written} files)")


if __name__ == "__main__":
    main()
