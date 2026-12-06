// rea decompile_all
// name: FUN_18000add0
// address: 0x18000add0
// body: available
// range: 0x18000add0-0x18000ae98 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Removing unreachable block (ram,0x00018000ae08) */

longlong FUN_18000add0(undefined8 *param_1,ushort param_2)

{
  ushort *puVar1;
  ushort *puVar2;
  undefined8 *puVar3;
  int iVar4;
  longlong lVar5;
  ushort *puVar6;
  ushort local_res10 [4];
  
  local_res10[0] = param_2;
  if (param_1[2] == 0) {
    return -1;
  }
  puVar3 = param_1;
  if (7 < (ulonglong)param_1[3]) {
    puVar3 = (undefined8 *)*param_1;
  }
  puVar6 = (ushort *)((longlong)puVar3 + (param_1[2] + -1) * 2);
  do {
    if (*puVar6 == param_2) {
      lVar5 = 1;
      puVar2 = local_res10;
      puVar1 = puVar6;
      while (*puVar1 == *puVar2) {
        puVar1 = puVar1 + 1;
        puVar2 = puVar2 + 1;
        lVar5 = lVar5 + -1;
        if (lVar5 == 0) goto LAB_18000ae48;
      }
      iVar4 = 1;
      if (*puVar1 < *puVar2) {
        iVar4 = -1;
      }
      if (iVar4 == 0) {
LAB_18000ae48:
        if (7 < (ulonglong)param_1[3]) {
          param_1 = (undefined8 *)*param_1;
        }
        return (longlong)puVar6 - (longlong)param_1 >> 1;
      }
    }
    puVar2 = (ushort *)FUN_180001c10(param_1);
    if (puVar6 == puVar2) {
      return -1;
    }
    puVar6 = puVar6 + -1;
  } while( true );
}

