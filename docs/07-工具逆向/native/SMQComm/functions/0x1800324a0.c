// rea decompile_all
// name: FUN_1800324a0
// address: 0x1800324a0
// body: available
// range: 0x1800324a0-0x1800326fd inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 FUN_1800324a0(longlong param_1,longlong param_2)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  char cVar4;
  char cVar5;
  undefined8 uVar6;
  char *pcVar7;
  HANDLE hHandle;
  char *pcVar8;
  longlong lVar9;
  
  if (*(char *)(param_1 + 0x1f8) != '\0') {
    return 0;
  }
  if (param_2 == 0) {
    cVar5 = FUN_180002bf0(4);
    if (cVar5 != '\0') {
      uVar6 = FUN_180002910();
      FUN_180002af0(uVar6,4,"[%s@%d] input param is null","CMQCommBaseServer::StopListen",0x11e);
    }
    return 2;
  }
  cVar5 = FUN_180002bf0(3);
  if (cVar5 != '\0') {
    uVar6 = FUN_180002910();
    FUN_180002af0(uVar6,3,"[%s@%d] stop listen addr[%s],socket handle[%d],this[%p]",
                  "CMQCommBaseServer::StopListen",0x123,param_2,*(undefined8 *)(param_1 + 0x18),
                  param_1);
  }
  pcVar8 = (char *)(param_1 + 0x120);
  pcVar7 = pcVar8;
  if (0xf < *(ulonglong *)(param_1 + 0x138)) {
    pcVar7 = *(char **)pcVar8;
  }
  lVar9 = param_2 - (longlong)pcVar7;
  do {
    cVar5 = *pcVar7;
    cVar4 = pcVar7[lVar9];
    if (cVar5 != cVar4) break;
    pcVar7 = pcVar7 + 1;
  } while (cVar4 != '\0');
  if (cVar5 == cVar4) {
    FUN_180033e10(param_1);
    lVar9 = *(longlong *)(param_1 + 0x18);
    if (lVar9 != -1) {
      uVar6 = FUN_180033ef0();
      FUN_180037840(uVar6,lVar9);
      plVar1 = (longlong *)(param_1 + 0x1f0);
      if ((*plVar1 != 0) && (plVar1 != (longlong *)0x0)) {
        WaitForSingleObject((HANDLE)*plVar1,0xffffffff);
      }
      FUN_18002c380(param_1 + 0x18);
      *(undefined8 *)(param_1 + 0x18) = 0xffffffffffffffff;
    }
    Sleep(0x14);
    LOCK();
    piVar2 = (int *)(param_1 + 0x1e4);
    iVar3 = *piVar2;
    *piVar2 = *piVar2;
    UNLOCK();
    if (iVar3 != 0) {
      LOCK();
      *(undefined4 *)(param_1 + 0x1e4) = 1;
      UNLOCK();
      hHandle = CreateSemaphoreA((LPSECURITY_ATTRIBUTES)0x0,0,0xffff,(LPCSTR)0x0);
      if (hHandle == (HANDLE)0x0) {
        Sleep(10);
      }
      else {
        *(undefined8 *)(param_1 + 0x1e8) = hHandle;
        if ((undefined8 *)(param_1 + 0x1e8) != (undefined8 *)0x0) {
          WaitForSingleObject(hHandle,10);
        }
      }
    }
    *(undefined8 *)(param_1 + 0x130) = 0;
    if (0xf < *(ulonglong *)(param_1 + 0x138)) {
      pcVar8 = *(char **)pcVar8;
    }
    *pcVar8 = '\0';
    plVar1 = (longlong *)(param_1 + 0x1e8);
    if (*plVar1 != 0) {
      if (plVar1 != (longlong *)0x0) {
        CloseHandle((HANDLE)*plVar1);
      }
      *plVar1 = 0;
    }
    *(undefined1 *)(param_1 + 0x1f8) = 1;
    return 0;
  }
  cVar5 = FUN_180002bf0(4);
  if (cVar5 != '\0') {
    if (0xf < *(ulonglong *)(param_1 + 0x138)) {
      pcVar8 = *(char **)pcVar8;
    }
    uVar6 = FUN_180002910();
    FUN_180002af0(uVar6,4,"[%s@%d] want stop listen addr[%s],real listen addr[%s]",
                  "CMQCommBaseServer::StopListen",0x127,param_2,pcVar8);
  }
  return 2;
}

