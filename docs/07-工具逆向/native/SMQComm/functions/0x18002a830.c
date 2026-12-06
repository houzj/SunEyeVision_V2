// rea decompile_all
// name: FUN_18002a830
// address: 0x18002a830
// body: available
// range: 0x18002a830-0x18002a898 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_18002a830(undefined8 param_1,undefined4 *param_2)

{
  undefined8 uVar1;
  longlong lVar2;
  
  lVar2 = FUN_18002aa00();
  *(undefined2 *)(lVar2 + 0x18) = 0;
  if ((undefined4 *)(lVar2 + 0x20) != (undefined4 *)0x0) {
    *(undefined4 *)(lVar2 + 0x20) = *param_2;
    uVar1 = *(undefined8 *)(param_2 + 4);
    *(undefined8 *)(lVar2 + 0x28) = *(undefined8 *)(param_2 + 2);
    *(undefined8 *)(lVar2 + 0x30) = uVar1;
    uVar1 = *(undefined8 *)(param_2 + 8);
    *(undefined8 *)(lVar2 + 0x38) = *(undefined8 *)(param_2 + 6);
    *(undefined8 *)(lVar2 + 0x40) = uVar1;
    uVar1 = *(undefined8 *)(param_2 + 0xc);
    *(undefined8 *)(lVar2 + 0x48) = *(undefined8 *)(param_2 + 10);
    *(undefined8 *)(lVar2 + 0x50) = uVar1;
    uVar1 = *(undefined8 *)(param_2 + 0x10);
    *(undefined8 *)(lVar2 + 0x58) = *(undefined8 *)(param_2 + 0xe);
    *(undefined8 *)(lVar2 + 0x60) = uVar1;
    uVar1 = *(undefined8 *)(param_2 + 0x14);
    *(undefined8 *)(lVar2 + 0x68) = *(undefined8 *)(param_2 + 0x12);
    *(undefined8 *)(lVar2 + 0x70) = uVar1;
    uVar1 = *(undefined8 *)(param_2 + 0x18);
    *(undefined8 *)(lVar2 + 0x78) = *(undefined8 *)(param_2 + 0x16);
    *(undefined8 *)(lVar2 + 0x80) = uVar1;
    *(undefined8 *)(lVar2 + 0x88) = *(undefined8 *)(param_2 + 0x1a);
  }
  return;
}

