// rea decompile_all
// name: FUN_18002a470
// address: 0x18002a470
// body: available
// range: 0x18002a470-0x18002a518 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


int FUN_18002a470(longlong param_1)

{
  int *piVar1;
  LPCRITICAL_SECTION lpCriticalSection;
  char cVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  undefined8 **ppuVar6;
  undefined8 *puVar7;
  int iVar8;
  undefined8 *local_18;
  undefined8 *local_10;
  
  LOCK();
  piVar1 = (int *)(param_1 + 0x78);
  iVar8 = *piVar1;
  *piVar1 = *piVar1 + 1;
  UNLOCK();
  lpCriticalSection = (LPCRITICAL_SECTION)(param_1 + 8);
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    EnterCriticalSection(lpCriticalSection);
  }
  while( true ) {
    puVar3 = *(undefined8 **)(param_1 + 0x30);
    cVar2 = *(char *)((longlong)puVar3[1] + 0x19);
    puVar4 = puVar3;
    puVar7 = (undefined8 *)puVar3[1];
    while (cVar2 == '\0') {
      if (*(int *)(puVar7 + 4) < iVar8) {
        puVar5 = (undefined8 *)puVar7[2];
        puVar7 = puVar4;
      }
      else {
        puVar5 = (undefined8 *)*puVar7;
      }
      puVar4 = puVar7;
      puVar7 = puVar5;
      cVar2 = *(char *)((longlong)puVar5 + 0x19);
    }
    if ((puVar4 == puVar3) || (iVar8 < *(int *)(puVar4 + 4))) {
      local_10 = puVar3;
      ppuVar6 = &local_10;
    }
    else {
      local_18 = puVar4;
      ppuVar6 = &local_18;
    }
    if (*ppuVar6 == puVar3) break;
    LOCK();
    piVar1 = (int *)(param_1 + 0x78);
    iVar8 = *piVar1;
    *piVar1 = *piVar1 + 1;
    UNLOCK();
  }
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    LeaveCriticalSection(lpCriticalSection);
  }
  return iVar8;
}

