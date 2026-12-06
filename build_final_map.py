#!/usr/bin/env python3
"""
build_final_map.py — Génère le mapping final RVA → méthode → qualité de corps.

Les corps sont déjà dans rva_bodies_v2/chunk_*/{rva:08x}.c
Le mapping RVA → méthode est dans rva_map.tsv (depuis Il2CppDumper).
"""
import os
import sys

WORK = "/home/user/apollo16/work"
OLD_TSV = os.path.join(WORK, "rva_map.tsv")
BODIES_DIR = os.path.join(WORK, "rva_bodies_v2")
OUT_TSV = os.path.join(WORK, "rva_map_final.tsv")


def main():
    # Parse old rva_map.tsv: rva\tmethod_sig\t...
    rva_to_method = {}
    with open(OLD_TSV, 'r', errors='replace') as f:
        for line in f:
            parts = line.strip().split('\t')
            if len(parts) < 2:
                continue
            try:
                rva = int(parts[0], 16)
            except ValueError:
                continue
            rva_to_method[rva] = parts[1]

    print(f"[*] {len(rva_to_method)} RVAs dans rva_map.tsv")

    # Scan rva_bodies_v2 pour tous les fichiers .c
    found_bodies = {}
    for chunk_dir in sorted(os.listdir(BODIES_DIR)):
        chunk_path = os.path.join(BODIES_DIR, chunk_dir)
        if not os.path.isdir(chunk_path):
            continue
        for fname in os.listdir(chunk_path):
            if not fname.endswith('.c'):
                continue
            rva_hex = fname[:-2]  # strip .c
            try:
                rva = int(rva_hex, 16)
            except ValueError:
                continue
            found_bodies[rva] = os.path.join(chunk_path, fname)

    print(f"[*] {len(found_bodies)} corps décompiléés trouvés dans rva_bodies_v2")

    # Build final mapping
    rows = []
    good = 0
    bad = 0
    for rva, body_path in sorted(found_bodies.items()):
        method_sig = rva_to_method.get(rva, "UNKNOWN")
        with open(body_path, 'r', errors='replace') as f:
            content = f.read()
        quality = "BAD" if 'halt_baddata' in content else "GOOD"
        if quality == "GOOD":
            good += 1
        else:
            bad += 1
        rows.append((rva, method_sig, quality, len(content)))

    print(f"\n[*] Mapping final:")
    print(f"    total corps: {len(rows)}")
    print(f"    GOOD: {good} ({100*good/max(1,len(rows)):.1f}%)")
    print(f"    BAD (halt_baddata): {bad} ({100*bad/max(1,len(rows)):.1f}%)")

    # Write rva_map_final.tsv
    with open(OUT_TSV, 'w') as f:
        f.write("rva\tmethod_sig\tquality\tbody_size\n")
        for rva, method_sig, quality, size in rows:
            f.write(f"{rva:08x}\t{method_sig}\t{quality}\t{size}\n")
    print(f"\n[+] rva_map_final.tsv: {OUT_TSV} ({len(rows)} rows)")

    # Check specific security-relevant methods
    print("\n[*] Vérification des méthodes de sécurité:")
    security_keywords = ['encrypt', 'decrypt', 'sign', 'verify', 'hash', 'key',
                          'token', 'secret', 'password', 'credential', 'certificate']
    security_found = 0
    for rva, method_sig, quality, size in rows:
        sig_lower = method_sig.lower()
        if any(kw in sig_lower for kw in security_keywords):
            security_found += 1
            if security_found <= 10:
                print(f"    RVA 0x{rva:08x} [{quality}] {method_sig[:80]}")
    print(f"    ... {security_found} méthodes de sécurité trouvées")


if __name__ == "__main__":
    main()
