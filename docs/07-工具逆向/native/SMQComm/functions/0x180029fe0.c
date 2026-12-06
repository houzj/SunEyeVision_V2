// rea decompile_all
// name: FUN_180029fe0
// address: 0x180029fe0
// body: available
// range: 0x180029fe0-0x18002a168 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 FUN_180029fe0(longlong param_1,int param_2)

{
  LPCRITICAL_SECTION lpCriticalSection;
  undefined8 *puVar1;
  char cVar2;
  undefined8 uVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  undefined8 *local_28 [2];
  
  cVar2 = FUN_180002bf0(2);
  if (cVar2 != '\0') {
    uVar3 = FUN_180002910();
    FUN_180002af0(uVar3,2,"[%s@%d] Unegister timer event,Handle[%d]","CTimerProxy::Unregister",0x3b,
                  param_2);
  }
  lpCriticalSection = (LPCRITICAL_SECTION)(param_1 + 8);
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    EnterCriticalSection(lpCriticalSection);
  }
  puVar1 = *(undefined8 **)(param_1 + 0x30);
  cVar2 = *(char *)((longlong)puVar1[1] + 0x19);
  local_28[0] = puVar1;
  puVar5 = (undefined8 *)puVar1[1];
  while (cVar2 == '\0') {
    if (*(int *)(puVar5 + 4) < param_2) {
      puVar4 = (undefined8 *)puVar5[2];
      puVar5 = local_28[0];
    }
    else {
      puVar4 = (undefined8 *)*puVar5;
    }
    local_28[0] = puVar5;
    puVar5 = puVar4;
    cVar2 = *(char *)((longlong)puVar4 + 0x19);
  }
  if ((local_28[0] == puVar1) || (param_2 < *(int *)(local_28[0] + 4))) {
    local_28[0] = puVar1;
  }
  puVar5 = local_28[0];
  if (local_28[0] == puVar1) {
    cVar2 = FUN_180002bf0(4);
    if (cVar2 != '\0') {
      uVar3 = FUN_180002910();
      FUN_180002af0(uVar3,4,"[%s@%d] erase timer event,Handle[%d] faild!!!",
                    "CTimerProxy::Unregister",0x45,param_2);
    }
  }
  else {
    cVar2 = FUN_180002bf0(2);
    if (cVar2 != '\0') {
      uVar3 = FUN_180002910();
      FUN_180002af0(uVar3,2,"[%s@%d] erase timer event,Handle[%d] succ!!!","CTimerProxy::Unregister"
                    ,0x40,param_2);
    }
    FUN_180029030(param_1 + 0x30,local_28,puVar5);
  }
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    LeaveCriticalSection(lpCriticalSection);
  }
  cVar2 = FUN_180002bf0(2);
  if (cVar2 != '\0') {
    uVar3 = FUN_180002910();
    FUN_180002af0(uVar3,2,"[%s@%d] Unegister timer event,Handle[%d]---end","CTimerProxy::Unregister"
                  ,0x48,param_2);
  }
  return 0;
}

