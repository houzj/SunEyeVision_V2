// rea decompile_all
// name: FUN_180002060
// address: 0x180002060
// body: available
// range: 0x180002060-0x180002147 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Removing unreachable block (ram,0x0001800020b2) */
/* WARNING: Removing unreachable block (ram,0x000180002086) */

ulonglong FUN_180002060(undefined8 *param_1,ushort *param_2,undefined8 param_3,ulonglong param_4)

{
  ushort uVar1;
  ulonglong uVar2;
  ushort *puVar3;
  ushort *puVar4;
  undefined8 *puVar5;
  int iVar6;
  ushort *puVar7;
  
  uVar2 = param_1[2];
  if (param_4 == 0) {
    return uVar2;
  }
  if (uVar2 < param_4) {
    return 0xffffffffffffffff;
  }
  puVar5 = param_1;
  if (7 < (ulonglong)param_1[3]) {
    puVar5 = (undefined8 *)*param_1;
  }
  uVar1 = *param_2;
  puVar7 = (ushort *)((longlong)puVar5 + (uVar2 - param_4) * 2);
  do {
    puVar4 = param_2;
    uVar2 = param_4;
    puVar3 = puVar7;
    if (*puVar7 == uVar1) {
      while( true ) {
        if (uVar2 == 0) goto LAB_1800020f6;
        if (*puVar3 != *puVar4) break;
        puVar4 = puVar4 + 1;
        uVar2 = uVar2 - 1;
        puVar3 = puVar3 + 1;
      }
      iVar6 = 1;
      if (*puVar3 < *puVar4) {
        iVar6 = -1;
      }
      if (iVar6 == 0) {
LAB_1800020f6:
        if (7 < (ulonglong)param_1[3]) {
          param_1 = (undefined8 *)*param_1;
        }
        return (longlong)puVar7 - (longlong)param_1 >> 1;
      }
    }
    puVar4 = (ushort *)FUN_180001c10(param_1);
    if (puVar7 == puVar4) {
      return 0xffffffffffffffff;
    }
    puVar7 = puVar7 + -1;
  } while( true );
}

