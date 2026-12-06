// rea decompile_all
// name: FUN_180003190
// address: 0x180003190
// body: available
// range: 0x180003190-0x180003281 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


byte * FUN_180003190(uint *param_1,byte *param_2)

{
  byte bVar1;
  byte *pbVar2;
  int iVar3;
  
  if (((param_2 != (byte *)0x0) && (bVar1 = *param_2, bVar1 != 0)) &&
     ((0x7f < bVar1 ||
      (((iVar3 = isalpha((uint)bVar1), iVar3 != 0 || (bVar1 == 0x3a)) || (bVar1 == 0x5f)))))) {
    bVar1 = param_2[1];
    pbVar2 = param_2;
    while ((pbVar2 = pbVar2 + 1, bVar1 != 0 &&
           (((0x7f < bVar1 || (iVar3 = isalpha((uint)bVar1), iVar3 != 0)) ||
            (((bVar1 == 0x3a || ((bVar1 == 0x5f || (iVar3 = isdigit((uint)bVar1), iVar3 != 0)))) ||
             ((byte)(bVar1 - 0x2d) < 2))))))) {
      bVar1 = pbVar2[1];
    }
    if ((*param_1 & 0x200) != 0) {
      operator_delete__(*(void **)(param_1 + 2));
    }
    *(byte **)(param_1 + 2) = param_2;
    *(byte **)(param_1 + 4) = pbVar2;
    *param_1 = 0x100;
    return pbVar2;
  }
  return (byte *)0x0;
}

