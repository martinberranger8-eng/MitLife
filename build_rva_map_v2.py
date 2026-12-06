#!/usr/bin/env python3
"""
build_rva_map_v2.py — Map RVAs to Ghidra-decompiled functions using rva_map.tsv.

The old rva_map.tsv (from Il2CppDumper output) contains RVA + method signature
pairs. We use it as the source of RVA → method_sig mapping, then match against
the new Ghidra decompilation output (ET_DYN chunks, 4MB each, 17 chunks).

Inputs:
  - rva_map.tsv (existing, from Il2CppDumper) : RVA + method_sig
  - decompiled_il2cpp/chunk_*/decompilation-summary.txt : Ghidra functions

Output:
  - rva_map_new.tsv : rva\tmethod_sig\tghidra_name\tsize\tchunk
  - rva_bodies/ : {rva:08x}.c files with decompiled bodies
"""
import os
import re
import sys

WORK = "/home/user/apollo16/work"
OLD_TSV = os.path.join(WORK, "rva_map.tsv")
DECOMP_DIR = os.path.join(WORK, "decompiled_il2cpp")
OUT_TSV = os.path.join(WORK, "rva_map_new.tsv")
OUT_BODIES = os.path.join(WORK, "rva_bodies")

# 17 chunks of 4MB, bases starting at 0x377ac40 with 0x400000 stride
CHUNK_BASES = [0x377ac40 + i * 0x400000 for i in range(17)]


def parse_old_tsv(path):
    """Parse the old rva_map.tsv: rva\tmethod_sig\tghidra_name\tsize\tchunk

    Returns dict: rva -> method_sig
    """
    dump = {}
    with open(path, 'r', errors='replace') as f:
        for line in f:
            parts = line.strip().split('\t')
            if len(parts) < 2:
                continue
            try:
                rva = int(parts[0], 16)
            except ValueError:
                continue
            method_sig = parts[1]
            dump[rva] = method_sig
    return dump


def parse_chunk_summary(path, chunk_idx):
    """Parse Ghidra decompilation-summary.txt.

    Format: function_name | address | size | security
    Address is already a full RVA (e.g. 0477c854)
    """
    functions = []
    with open(path, 'r', errors='replace') as f:
        for line in f:
            line = line.strip()
            if not line or line.startswith('===') or line.startswith('Binary') or line.startswith('Total'):
                continue
            if line.startswith('Function') or line.startswith('-----'):
                continue
            parts = [p.strip() for p in line.split('|')]
            if len(parts) < 3:
                continue
            func_name = parts[0]
            addr_str = parts[1]
            size_str = parts[2]
            try:
                rva = int(addr_str, 16)
            except ValueError:
                continue
            try:
                size = int(size_str)
            except ValueError:
                size = 0
            functions.append((rva, func_name, size, chunk_idx))
    return functions


def extract_bodies(chunk_idx):
    """Extract decompiled C bodies from decompiled-all.c."""
    path = os.path.join(DECOMP_DIR, f"chunk_{chunk_idx}", "decompiled-all.c")
    bodies = {}
    header_re = re.compile(r'^// === (\S+) @')
    with open(path, 'r', errors='replace') as f:
        lines = f.readlines()
    i = 0
    while i < len(lines):
        m = header_re.match(lines[i])
        if m:
            func_name = m.group(1)
            body_lines = []
            i += 1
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
    print("[*] Parsing old rva_map.tsv for RVA → method_sig mapping...")
    if not os.path.exists(OLD_TSV):
        print(f"    ERROR: {OLD_TSV} not found")
        sys.exit(1)
    dump = parse_old_tsv(OLD_TSV)
    print(f"    {len(dump)} RVAs from rva_map.tsv")

    print("[*] Parsing Ghidra summaries...")
    all_functions = []
    for i in range(17):
        summary_path = os.path.join(DECOMP_DIR, f"chunk_{i}", "decompilation-summary.txt")
        if not os.path.exists(summary_path):
            print(f"    WARNING: chunk_{i} summary not found, skipping")
            continue
        funcs = parse_chunk_summary(summary_path, i)
        print(f"    chunk_{i}: {len(funcs)} functions")
        all_functions.extend(funcs)

    print(f"    Total Ghidra functions: {len(all_functions)}")

    print("[*] Building RVA mapping (matching rva_map.tsv RVAs to Ghidra functions)...")
    matched = 0
    rows = []
    for rva, func_name, size, chunk_idx in all_functions:
        if rva in dump:
            method_sig = dump[rva]
            rows.append((rva, method_sig, func_name, size, chunk_idx))
            matched += 1

    print(f"    matched: {matched}/{len(all_functions)} ({100*matched/max(1,len(all_functions)):.1f}%)")

    # Write rva_map_new.tsv
    print(f"[*] Writing rva_map_new.tsv...")
    with open(OUT_TSV, 'w') as f:
        for rva, method_sig, func_name, size, chunk_idx in rows:
            f.write(f"{rva:08x}\t{method_sig}\t{func_name}\t{size}\t{chunk_idx}\n")
    print(f"    rva_map_new.tsv: {len(rows)} rows")

    # Extract bodies
    print("[*] Extracting decompiled bodies...")
    os.makedirs(OUT_BODIES, exist_ok=True)
    bodies_written = 0
    for chunk_idx in range(17):
        bodies = extract_bodies(chunk_idx)
        print(f"    chunk_{chunk_idx}: {len(bodies)} bodies extracted")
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

    # Quality report
    print("\n[*] Quality report...")
    bad_count = 0
    good_count = 0
    for rva, method_sig, func_name, size, cidx in rows:
        rva_hex = f"{rva:08x}"
        out_path = os.path.join(OUT_BODIES, f"{rva_hex}.c")
        if os.path.exists(out_path):
            with open(out_path, 'r', errors='replace') as f:
                content = f.read()
            if 'halt_baddata' in content:
                bad_count += 1
            else:
                good_count += 1
    print(f"    good bodies: {good_count}")
    print(f"    bad bodies (halt_baddata): {bad_count}")
    print(f"    total matched: {len(rows)}")

    # Check target RVAs
    target_rvas = [0x4888210, 0x4888408]
    for rva in target_rvas:
        if rva in dump:
            rva_hex = f"{rva:08x}"
            out_path = os.path.join(OUT_BODIES, f"{rva_hex}.c")
            if os.path.exists(out_path):
                with open(out_path, 'r', errors='replace') as f:
                    content = f.read()
                quality = "BAD (halt_baddata)" if 'halt_baddata' in content else "GOOD"
                print(f"    TARGET 0x{rva_hex} ({dump[rva]}): {quality} ({len(content)} bytes)")
            else:
                print(f"    TARGET 0x{rva_hex} ({dump[rva]}): NO BODY FILE")
        else:
            print(f"    TARGET 0x{rva:08x}: NOT IN rva_map.tsv")

    print(f"\n[+] DONE")
    print(f"    rva_map_new.tsv: {OUT_TSV}")
    print(f"    rva_bodies/: {OUT_BODIES} ({bodies_written} files)")


if __name__ == "__main__":
    main()
