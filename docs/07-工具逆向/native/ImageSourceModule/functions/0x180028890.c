// rea decompile_all
// name: FUN_180028890
// address: 0x180028890
// body: available
// range: 0x180028890-0x180028a4c inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x180028a48 to 0x180028b40 FUN_180028b40 (external=false, thunk=false, hasNoReturn=false); fallthrough is excluded by Ghidra's flow model. The reason for the terminal flow is not established by this observation.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_180028890(longlong param_1,longlong param_2,longlong param_3,undefined8 *param_4,
                  undefined *param_5)

{
  char cVar1;
  longlong lVar2;
  undefined8 *puVar3;
  longlong lVar4;
  longlong lVar5;
  undefined8 *puVar6;
  
  lVar4 = param_2;
  while( true ) {
    lVar5 = lVar4 * 2 + 2;
    if (param_3 <= lVar5) break;
    lVar2 = lVar5 * 0x20 + param_1;
    cVar1 = (*(code *)param_5)(lVar2,lVar2 + -0x20);
    if (cVar1 != '\0') {
      lVar5 = lVar4 * 2 + 1;
    }
    puVar3 = (undefined8 *)(lVar4 * 0x20 + param_1);
    puVar6 = (undefined8 *)(lVar5 * 0x20 + param_1);
    lVar4 = lVar5;
    if (puVar3 != puVar6) {
      if (0xf < (ulonglong)puVar3[3]) {
        operator_delete((void *)*puVar3);
      }
      puVar3[3] = 0xf;
      puVar3[2] = 0;
      *(undefined1 *)puVar3 = 0;
      if ((ulonglong)puVar6[3] < 0x10) {
        if (puVar6[2] + 1 != 0) {
          memmove(puVar3,puVar6,puVar6[2] + 1);
        }
      }
      else {
        *puVar3 = *puVar6;
        *puVar6 = 0;
      }
      puVar3[2] = puVar6[2];
      puVar3[3] = puVar6[3];
      puVar6[3] = 0xf;
      puVar6[2] = 0;
      *(undefined1 *)puVar6 = 0;
    }
  }
  if (lVar5 == param_3) {
    puVar3 = (undefined8 *)(lVar4 * 0x20 + param_1);
    puVar6 = (undefined8 *)(param_1 + -0x20 + param_3 * 0x20);
    if (puVar3 != puVar6) {
      if (0xf < (ulonglong)puVar3[3]) {
        operator_delete((void *)*puVar3);
      }
      puVar3[3] = 0xf;
      puVar3[2] = 0;
      *(undefined1 *)puVar3 = 0;
      if ((ulonglong)puVar6[3] < 0x10) {
        if (puVar6[2] + 1 != 0) {
          memmove(puVar3,puVar6,puVar6[2] + 1);
        }
      }
      else {
        *puVar3 = *puVar6;
        *puVar6 = 0;
      }
      puVar3[2] = puVar6[2];
      puVar3[3] = puVar6[3];
      puVar6[3] = 0xf;
      puVar6[2] = 0;
      *(undefined1 *)puVar6 = 0;
    }
    lVar4 = param_3 + -1;
  }
  FUN_180028b40(param_1,lVar4,param_2,param_4,param_5);
  return;
}

