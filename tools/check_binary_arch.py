"""Check that every binary in the skin payload loads in both MediaPortal builds.

MediaPortal 1.39 ships as x86 and x64. One skin package must serve both, so a
managed helper has to be AnyCPU: ILONLY set and 32BITREQUIRED clear. A native
or x86-only binary would fail in the 64-bit client with BadImageFormatException.

Usage: python tools/check_binary_arch.py [root]
Exit code 1 when a binary is not usable in both architectures.
"""
from __future__ import annotations

import os
import struct
import sys

MACHINES = {0x014C: "x86", 0x8664: "x64", 0x01C0: "ARM", 0xAA64: "ARM64"}


def inspect(path: str) -> dict:
    data = open(path, "rb").read()
    if data[:2] != b"MZ":
        return {"path": path, "kind": "not PE"}
    pe = struct.unpack_from("<I", data, 0x3C)[0]
    if data[pe:pe + 4] != b"PE\0\0":
        return {"path": path, "kind": "not PE"}
    machine = struct.unpack_from("<H", data, pe + 4)[0]
    nsect = struct.unpack_from("<H", data, pe + 6)[0]
    opt_size = struct.unpack_from("<H", data, pe + 20)[0]
    opt = pe + 24
    magic = struct.unpack_from("<H", data, opt)[0]
    dd = opt + (96 if magic == 0x10B else 112)
    cli_rva = struct.unpack_from("<I", data, dd + 14 * 8)[0]

    result = {"path": path, "machine": MACHINES.get(machine, hex(machine)),
              "magic": "PE32" if magic == 0x10B else "PE32+"}
    if not cli_rva:
        result.update(kind="native (kein .NET)", anycpu=False)
        return result

    sec_off = opt + opt_size
    sections = []
    for i in range(nsect):
        o = sec_off + i * 40
        vsize, vaddr, rsize, raddr = struct.unpack_from("<IIII", data, o + 8)
        sections.append((vaddr, max(vsize, rsize), raddr))
    offset = None
    for vaddr, size, raddr in sections:
        if vaddr <= cli_rva < vaddr + size:
            offset = raddr + (cli_rva - vaddr)
            break
    if offset is None:
        result.update(kind="CLI-Header nicht gefunden", anycpu=False)
        return result

    flags = struct.unpack_from("<I", data, offset + 16)[0]
    result.update(kind=".NET", corflags=hex(flags), ilonly=bool(flags & 1),
                  requires32=bool(flags & 2), prefers32=bool(flags & 0x20000))
    result["anycpu"] = bool(flags & 1) and not flags & 2
    return result


def main() -> int:
    root = sys.argv[1] if len(sys.argv) > 1 else os.path.join(
        os.path.dirname(os.path.dirname(os.path.abspath(__file__))), "tree")
    binaries = []
    for dirpath, _, files in os.walk(root):
        for name in files:
            if name.lower().endswith((".dll", ".exe")):
                binaries.append(os.path.join(dirpath, name))
    if not binaries:
        print(f"keine Binärdateien unter {root}")
        return 0
    failed = 0
    for path in sorted(binaries):
        info = inspect(path)
        rel = os.path.relpath(path, root)
        if info.get("anycpu"):
            print(f"OK    AnyCPU  {rel}  (machine={info['machine']}, {info['corflags']})")
        else:
            failed += 1
            print(f"FAIL  {rel}: {info}")
    print(f"\n{len(binaries) - failed}/{len(binaries)} Binärdateien sind x86+x64-tauglich.")
    return 1 if failed else 0


if __name__ == "__main__":
    raise SystemExit(main())
