#!/usr/bin/env python3
"""
inject_bodies.py — Met à jour les stubs .cs de BitLife-Source avec les RVAs
du nouveau dump.cs et injecte les corps décompilés par Ghidra.

Correspondance : TypeDefIndex + signature de méthode.
- Parse dump.cs → map (TypeDefIndex, signature) → RVA
- Parse chaque stub .cs → identifie la classe (TypeDefIndex) et ses méthodes
- Pour chaque méthode, remplace le RVA et injecte le corps décompilé
- Les méthodes sans corps décompilé gardent le stub NotImplementedException

Le corps décompilé est du pseudo-C Ghidra (référence, pas du C# compilable).
"""
import os
import re
import sys

WORK = "/home/user/apollo16/work"
DUMP_CS = os.path.join(WORK, "dump_output", "dump.cs")
BODIES_DIR = os.path.join(WORK, "rva_bodies")
SCAFFOLD = os.path.join(WORK, "BitLife-Source", "Assets", "Scripts")

# --- Parse dump.cs ---

def parse_dump_cs(path):
    """Extrait (TypeDefIndex, signature) -> RVA depuis dump.cs.

    Structure du dump.cs :
      public class Foo // TypeDefIndex: 123
      {
        // RVA: 0x59D9674 Offset: 0x59D9674 VA: 0x59D9674
        public void Method() { }
      }
    """
    result = {}
    # Parcourir le fichier en gardant le TypeDefIndex courant
    current_typeidx = None
    rva_re = re.compile(r'RVA:\s*0x([0-9a-fA-F]+)')
    typeidx_re = re.compile(r'TypeDefIndex:\s*(\d+)')
    # Signature : ligne après RVA qui contient la déclaration de la méthode
    # Format: "public void Method() { }" ou "private static void .cctor() { }"
    method_re = re.compile(r'^(\t*)(public|private|protected|internal)\s+(static\s+)?([\w<>,\[\]\.\?]+)\s+([\w<>]+)\s*\(([^)]*)\)\s*\{\s*\}')

    with open(path, 'r', errors='replace') as f:
        lines = f.readlines()

    i = 0
    while i < len(lines):
        line = lines[i]
        # Détecter un nouveau type
        m = typeidx_re.search(line)
        if m and 'class' in line:
            current_typeidx = int(m.group(1))
            i += 1
            continue
        # Détecter un RVA
        mrva = rva_re.search(line)
        if mrva and current_typeidx is not None:
            rva = int(mrva.group(1), 16)
            # Chercher la signature sur les lignes suivantes
            sig = None
            for j in range(i+1, min(i+5, len(lines))):
                ms = method_re.match(lines[j])
                if ms:
                    # Construire la signature : visibilité + static + return + name + params
                    sig = f"{ms.group(2)} {ms.group(3) or ''} {ms.group(4)} {ms.group(5)}({ms.group(6).strip()})".strip()
                    # Simplifier : visibilité returnType name(params)
                    sig = f"{ms.group(2)} {ms.group(4)} {ms.group(5)}({ms.group(6).strip()})"
                    if ms.group(3):
                        sig = f"{ms.group(2)} static {ms.group(4)} {ms.group(5)}({ms.group(6).strip()})"
                    break
            if sig:
                result[(current_typeidx, sig)] = rva
            i += 1
            continue
        i += 1
    return result


def load_bodies(bodies_dir):
    """Charge les corps décompilés : RVA -> code C."""
    bodies = {}
    for fname in os.listdir(bodies_dir):
        if not fname.endswith('.c'):
            continue
        rva = int(fname[:-2], 16)
        with open(os.path.join(bodies_dir, fname), 'r', errors='replace') as f:
            content = f.read()
        bodies[rva] = content
    return bodies


# --- Parse et met à jour les stubs .cs ---

def process_stub_file(filepath, dump_map, bodies):
    """Met à jour un stub .cs : remplace RVAs et injecte les corps."""
    with open(filepath, 'r', errors='replace') as f:
        content = f.read()

    lines = content.split('\n')
    # Trouver le TypeDefIndex de la classe dans ce fichier
    typeidx = None
    for line in lines:
        m = re.search(r'TypeDefIndex:\s*(\d+)', line)
        if m and 'class' in line:
            typeidx = int(m.group(1))
            break

    if typeidx is None:
        return 0, 0  # Pas de TypeDefIndex, rien à faire

    new_lines = []
    injected = 0
    rvas_updated = 0
    i = 0
    while i < len(lines):
        line = lines[i]
        # Détecter un bloc de méthode avec RVA
        m_rva = re.search(r'RVA:\s*0x([0-9a-fA-F]+)', line)
        if m_rva and typeidx is not None:
            old_rva = int(m_rva.group(1), 16)
            # Chercher la signature sur les lignes suivantes
            sig = None
            j = i + 1
            while j < len(lines) and j < i + 5:
                ms = re.match(r'^(\t+)(public|private|protected|internal)\s+(static\s+)?([\w<>,\[\]\.\?]+)\s+([\w<>]+)\s*\(([^)]*)\)\s*\{\s*throw new System\.NotImplementedException\(\);\s*\}', lines[j])
                if ms:
                    if ms.group(3):
                        sig = f"{ms.group(2)} static {ms.group(4)} {ms.group(5)}({ms.group(6).strip()})"
                    else:
                        sig = f"{ms.group(2)} {ms.group(4)} {ms.group(5)}({ms.group(6).strip()})"
                    break
                j += 1
            if sig:
                # Chercher le nouveau RVA dans le dump
                new_rva = dump_map.get((typeidx, sig))
                if new_rva is not None:
                    # Remplacer l'RVA dans le commentaire
                    new_line = re.sub(r'RVA:\s*0x[0-9a-fA-F]+', f'RVA: 0x{new_rva:X}', line)
                    new_line = re.sub(r'Offset:\s*0x[0-9a-fA-F]+', f'Offset: 0x{new_rva:X}', new_line)
                    new_line = re.sub(r'VA:\s*0x[0-9a-fA-F]+', f'VA: 0x{new_rva:X}', new_line)
                    new_lines.append(new_line)
                    rvas_updated += 1
                    # Injecter le corps si disponible
                    if new_rva in bodies:
                        body = bodies[new_rva]
                        # Remplacer la ligne de stub avec le corps
                        # Construire la nouvelle méthode : signature + corps
                        body_lines = body.split('\n')
                        # Ajouter le corps indenté
                        for bl in body_lines:
                            new_lines.append('\t' + bl if bl.strip() else bl)
                        new_lines.append('')
                        injected += 1
                    else:
                        # Garder le stub (remplacer la ligne de stub)
                        new_lines.append(lines[j])
                        new_lines.append('')
                    i = j + 1
                    continue
            # Pas de correspondance : garder tel quel
            new_lines.append(line)
            i += 1
            continue
        new_lines.append(line)
        i += 1

    if injected > 0 or rvas_updated > 0:
        with open(filepath, 'w') as f:
            f.write('\n'.join(new_lines))
    return injected, rvas_updated


def main():
    print("[*] Parse dump.cs...")
    dump_map = parse_dump_cs(DUMP_CS)
    print(f"    {len(dump_map)} (TypeDefIndex, signature) -> RVA")

    print("[*] Chargement des corps décompilés...")
    bodies = load_bodies(BODIES_DIR)
    print(f"    {len(bodies)} corps disponibles")

    print("[*] Traitement des stubs .cs...")
    total_injected = 0
    total_rvas = 0
    files_processed = 0

    for root, dirs, files in os.walk(SCAFFOLD):
        for fname in files:
            if not fname.endswith('.cs'):
                continue
            fpath = os.path.join(root, fname)
            injected, rvas = process_stub_file(fpath, dump_map, bodies)
            if injected > 0 or rvas > 0:
                files_processed += 1
                total_injected += injected
                total_rvas += rvas
                if files_processed % 50 == 0:
                    print(f"    ... {files_processed} fichiers traités, {total_injected} corps injectés")

    print(f"\n[+] DONE")
    print(f"    Fichiers .cs mis à jour: {files_processed}")
    print(f"    RVAs mis à jour: {total_rvas}")
    print(f"    Corps décompilés injectés: {total_injected}")


if __name__ == "__main__":
    main()
