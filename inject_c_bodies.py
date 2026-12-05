#!/usr/bin/env python3
"""
inject_c_bodies.py — Intègre les corps C de Ghidra dans les fichiers C# de BitLife.

Pour chaque méthode C# qui a un RVA, on cherche le corps C correspondant
et on l'injecte comme bloc de commentaire juste avant la méthode,
en remplaçant le stub NotImplementedException par un commentoire de référence.

Le résultat : projet Unity complet avec toutes les signatures + la logique
décompilée en C comme référence pour l'implémentation.

Pipeline :
  1. Charge tous les corps C (RVA → code)
  2. Pour chaque .cs : pour chaque méthode avec RVA, injecte le corps C
"""
import os
import re
import sys
from pathlib import Path

WORK = "/home/user/apollo16/work"
BODIES_DIR = os.path.join(WORK, "rva_bodies_v3")
SCAFFOLD_DIRS = [
    os.path.join(WORK, "Assets", "Scripts"),
    os.path.join(WORK, "BitLife-Source", "Assets", "Scripts"),
]

# --- 2. Charge les corps C ---

def load_bodies(bodies_dir):
    """RVA -> code C"""
    bodies = {}
    for root, dirs, files in os.walk(bodies_dir):
        for fname in files:
            if not fname.endswith('.c'):
                continue
            try:
                rva = int(fname[:-2], 16)
            except ValueError:
                continue
            filepath = os.path.join(root, fname)
            with open(filepath, 'r', errors='replace') as f:
                content = f.read()
            bodies[rva] = content
    return bodies

# --- 3. Injection dans les C# ---
# Format du stub:
#   // RVA: 0x4888408 Offset: 0x4888408 VA: 0x4888408
#   public static byte[]public static byte[] Encrypt(byte[] buffer) { throw new System.NotImplementedException(); }
# Le return type est dupliqué par le dumper.

def inject_into_file(filepath, bodies, stats):
    """Injecte les corps C dans un fichier .cs."""
    with open(filepath, 'r', errors='replace') as f:
        content = f.read()

    # Pattern: RVA comment + stub NotImplementedException
    # Le return type peut être dupliqué (ex: "byte[]public static byte[]")
    pattern = re.compile(
        r'(// RVA: 0x([0-9a-fA-F]+) Offset: 0x[0-9a-fA-F]+ VA: 0x[0-9a-fA-F]+)\n'
        r'(\t+)(public|private|protected|internal)\s+(static\s+)?'
        r'((?:[\w<>,\[\]\.\?]+\s+)*?)'  # return type (peut être dupliqué)
        r'([\w<>]+)\s*\(([^)]*)\)\s*\{\s*throw new System\.NotImplementedException\(\);\s*\}'
    )

    def replacer(match):
        rva_comment = match.group(1)
        rva_str = match.group(2)
        indent = match.group(3)
        visibility = match.group(4)
        static = match.group(5) or ""
        return_type_raw = match.group(6)
        method_name = match.group(7)
        params = match.group(8)

        rva = int(rva_str, 16)
        stats['methods_found'] += 1

        if rva in bodies:
            body_c = bodies[rva]
            # Formate le corps C en commentaire
            body_lines = []
            for line in body_c.split('\n'):
                if line.strip():
                    body_lines.append(f"{indent}// C: {line}")
                else:
                    body_lines.append("")

            # Construit la nouvelle méthode
            new_method = (
                f"{rva_comment}\n"
                f"{indent}// --- Décompilation C (référence) ---\n"
                + '\n'.join(body_lines) + '\n'
                f"{indent}// --- Fin décompilation C ---\n"
                f"{indent}{visibility} {static}{return_type_raw} {method_name}({params}) {{ /* TODO: implémenter */ }}\n"
            )
            stats['injected'] += 1
            return new_method
        else:
            stats['no_body'] += 1
            # Pas de corps C disponible, garde le stub
            return (
                f"{rva_comment}\n"
                f"{indent}{visibility} {static}{return_type_raw} {method_name}({params}) {{ throw new System.NotImplementedException(); }}\n"
            )

    new_content = pattern.sub(replacer, content)

    if new_content != content:
        with open(filepath, 'w') as f:
            f.write(new_content)
        stats['files_modified'] += 1

def main():
    print("[*] Chargement des corps C...")
    bodies = load_bodies(BODIES_DIR)
    print(f"    {len(bodies)} corps C disponibles")

    print("[*] Injection dans les fichiers C#...")

    stats = {
        'files_modified': 0,
        'methods_found': 0,
        'injected': 0,
        'no_body': 0,
    }

    for scaffold_dir in SCAFFOLD_DIRS:
        if not os.path.isdir(scaffold_dir):
            print(f"    [!] Dossier manquant: {scaffold_dir}")
            continue
        print(f"    → Traitement: {scaffold_dir}")
        for root, dirs, files in os.walk(scaffold_dir):
            for fname in files:
                if not fname.endswith('.cs'):
                    continue
                fpath = os.path.join(root, fname)
                try:
                    inject_into_file(fpath, bodies, stats)
                except Exception as e:
                    print(f"    [!] Erreur sur {fname}: {e}")

    print(f"\n[+] INJECTION TERMINÉE")
    print(f"    Fichiers modifiés: {stats['files_modified']}")
    print(f"    Méthodes trouvées: {stats['methods_found']}")
    print(f"    Corps C injectés: {stats['injected']}")
    print(f"    Méthodes sans corps C: {stats['no_body']}")

if __name__ == "__main__":
    main()
