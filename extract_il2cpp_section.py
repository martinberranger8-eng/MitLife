#!/usr/bin/env python3
"""
extract_il2cpp_section.py — Extrait la section il2cpp d'un UnityFramework Mach-O
et la divise en chunks ELF64 aarch64 **ET_DYN avec segment PT_LOAD** pour Ghidra.

Le type ET_DYN (shared object) avec un segment PT_LOAD exécutable permet à
Ghidra de reconnaître automatiquement le code aarch64 et de faire l'analyse
automatique, au lieu de ET_REL (relocatable) qui ne contient pas de segment
exécutable et donne halt_baddata() au décompileur.

Usage: python3 extract_il2cpp_section.py <UnityFramework> <out_dir>
"""
import struct
import sys
import os


def extract_il2cpp(mach_o_path, out_dir):
    f = open(mach_o_path, 'rb')
    data = f.read(32)
    magic = struct.unpack('<I', data[0:4])[0]
    assert magic == 0xfeedfacf, f"Not Mach-O 64: {hex(magic)}"
    ncmds = struct.unpack('<I', data[16:20])[0]

    off = 32
    il2cpp_sec = None
    for i in range(ncmds):
        f.seek(off)
        cmd = struct.unpack('<I', f.read(4))[0]
        cmdsize = struct.unpack('<I', f.read(4))[0]
        if cmd == 0x19:  # LC_SEGMENT_64
            segname = f.read(16).rstrip(b'\x00').decode('ascii', errors='replace')
            f.read(8)  # vmaddr
            f.read(8)  # vmsize
            f.read(8)  # fileoff
            f.read(8)  # filesize
            f.read(4)  # maxprot
            f.read(4)  # initprot
            nsects = struct.unpack('<I', f.read(4))[0]
            f.read(4)  # flags
            for j in range(nsects):
                sect_data = f.read(80)
                raw_name = sect_data[0:16]
                s_addr = struct.unpack('<Q', sect_data[32:40])[0]
                s_size = struct.unpack('<Q', sect_data[40:48])[0]
                s_offset = struct.unpack('<I', sect_data[48:52])[0]
                if b'il2cpp' in raw_name:
                    il2cpp_sec = (s_addr, s_size, s_offset)
        off += cmdsize
    f.close()

    if not il2cpp_sec:
        print("ERR: il2cpp section not found")
        return

    addr, size, fileoff = il2cpp_sec
    print(f"il2cpp section: addr=0x{addr:x} size={size} off=0x{fileoff:x}")

    f = open(mach_o_path, 'rb')
    f.seek(fileoff)
    il2cpp_data = f.read(size)
    f.close()

    os.makedirs(out_dir, exist_ok=True)
    with open(os.path.join(out_dir, 'il2cpp_section.bin'), 'wb') as o:
        o.write(il2cpp_data)

    CHUNK = 4 * 1024 * 1024
    n_chunks = (len(il2cpp_data) + CHUNK - 1) // CHUNK
    print(f"Chunks {CHUNK//1024//1024}MB: {n_chunks}")

    for i in range(n_chunks):
        chunk = il2cpp_data[i*CHUNK:(i+1)*CHUNK]
        chunk_addr = addr + i*CHUNK
        make_elf64_dyn(chunk, chunk_addr, os.path.join(out_dir, f'il2cpp_chunk_{i}.elf'))
        print(f"  chunk_{i}: addr=0x{chunk_addr:x} size={len(chunk)}")


def make_elf64_dyn(data, base_addr, outfile):
    """Crée un ELF64 aarch64 **ET_DYN** avec segment PT_LOAD exécutable.

    Layout:
      offset 0:   ELF header (64 bytes)
      offset 64:  Program header (56 bytes)
      offset 120: .text data (len(data) bytes)
      offset 120+len(data): .shstrtab (20 bytes)
      offset 120+len(data)+20: section headers (3 * 64 = 192 bytes)
    """
    # Compute all offsets first
    e_phoff = 64
    e_phentsize = 56
    e_phnum = 1
    ph_size = e_phentsize * e_phnum  # 56
    text_offset = e_phoff + ph_size  # 120
    text_size = len(data)
    shstrtab = b'\x00.text\x00.shstrtab\x00'
    shstrtab_size = len(shstrtab)
    shstrtab_offset = text_offset + text_size
    e_shoff = shstrtab_offset + shstrtab_size
    e_shentsize = 64
    e_shnum = 3  # NULL, .text, .shstrtab
    e_shstrndx = 2

    # ELF header
    e_ident = b'\x7fELF' + bytes([2, 1, 1, 0]) + b'\x00' * 8
    e_type = 3  # ET_DYN
    e_machine = 183  # EM_AARCH64
    e_version = 1
    e_entry = base_addr
    e_phoff = 64
    e_shoff = e_shoff
    e_flags = 0
    e_ehsize = 64
    e_phentsize = 56
    e_phnum = 1
    e_shentsize = 64
    e_shnum = 3
    e_shstrndx = 2

    elf_header = e_ident + struct.pack('<HHIQQQIHHHHHH',
        e_type, e_machine, e_version, e_entry, e_phoff, e_shoff,
        e_flags, e_ehsize, e_phentsize, e_phnum,
        e_shentsize, e_shnum, e_shstrndx)

    # Program header: PT_LOAD (type=1), flags R+X=5
    phdr = struct.pack('<IIQQQQQQ',
        1,      # p_type = PT_LOAD
        0x5,    # p_flags = R+X
        text_offset,  # p_offset = 120 (where .text data starts)
        base_addr,    # p_vaddr
        base_addr,    # p_paddr
        text_size,    # p_filesz
        text_size,    # p_memsz
        0x1000)       # p_align

    # Section .text (SHT_PROGBITS, flags AX=0x6)
    sh_text = struct.pack('<IIQQQQIIQQ',
        1, 1, 0x6, base_addr, text_offset, text_size,
        0, 0, 16, 0)

    # Section .shstrtab (SHT_STRTAB)
    sh_strtab = struct.pack('<IIQQQQIIQQ',
        2, 3, 0, 0, shstrtab_offset, shstrtab_size, 0, 0, 1, 0)

    # NULL section
    sh_null = b'\x00' * 64

    with open(outfile, 'wb') as o:
        o.write(elf_header)
        o.write(phdr)
        o.write(data)
        o.write(shstrtab)
        o.write(sh_null)
        o.write(sh_text)
        o.write(sh_strtab)


if __name__ == '__main__':
    if len(sys.argv) != 3:
        print("Usage: python3 extract_il2cpp_section.py <UnityFramework> <out_dir>")
        sys.exit(1)
    extract_il2cpp(sys.argv[1], sys.argv[2])
