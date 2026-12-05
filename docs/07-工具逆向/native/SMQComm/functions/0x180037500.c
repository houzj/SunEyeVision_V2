// rea decompile_all
// name: FUN_180037500
// address: 0x180037500
// body: available
// range: 0x180037500-0x18003783b inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 FUN_180037500(longlong param_1,ulonglong *param_2)

{
  LPCRITICAL_SECTION lpCriticalSection;
  undefined8 *puVar1;
  ulonglong uVar2;
  char cVar3;
  int iVar4;
  DWORD DVar5;
  undefined8 uVar6;
  ulonglong *puVar7;
  undefined8 *puVar8;
  undefined8 *puVar9;
  undefined8 in_stack_ffffffffffffffa8;
  undefined4 uVar10;
  undefined8 in_stack_ffffffffffffffb8;
  undefined4 uVar11;
  undefined8 *local_28;
  ulonglong *local_20;
  
  uVar11 = (undefined4)((ulonglong)in_stack_ffffffffffffffb8 >> 0x20);
  uVar10 = (undefined4)((ulonglong)in_stack_ffffffffffffffa8 >> 0x20);
  if ((((*param_2 == 0xffffffffffffffff) || (param_2[2] == 0)) || (param_2[1] == 0)) ||
     (param_2[3] == 0)) {
    cVar3 = FUN_180002bf0(4);
    if (cVar3 != '\0') {
      uVar6 = FUN_180002910();
      FUN_180002af0(uVar6,4,
                    "[%s@%d] param invalid,hSocketHandle[%p],pfnRecvDataCB[%p],pUserData[%p],pfnRealIocpRecv[%p]"
                    ,"CMQServerListenMgr::AddAccept",CONCAT44(uVar10,0x3b),*param_2,param_2[1],
                    param_2[2],param_2[3]);
    }
    return 2;
  }
  lpCriticalSection = (LPCRITICAL_SECTION)(param_1 + 8);
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    EnterCriticalSection(lpCriticalSection);
  }
  puVar1 = *(undefined8 **)(param_1 + 0x30);
  local_28 = puVar1;
  if (*(char *)((longlong)puVar1[1] + 0x19) == '\0') {
    puVar8 = (undefined8 *)puVar1[1];
    do {
      if ((ulonglong)puVar8[4] < *param_2) {
        puVar9 = (undefined8 *)puVar8[2];
      }
      else {
        puVar9 = (undefined8 *)*puVar8;
        local_28 = puVar8;
      }
      puVar8 = puVar9;
    } while (*(char *)((longlong)puVar9 + 0x19) == '\0');
  }
  if ((local_28 == puVar1) || (*param_2 < (ulonglong)local_28[4])) {
    local_28 = puVar1;
  }
  if (local_28 == puVar1) {
    if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
      LeaveCriticalSection(lpCriticalSection);
    }
    puVar7 = (ulonglong *)FUN_18003ef84(0x80,&DAT_18005ec89);
    if (puVar7 == (ulonglong *)0x0) {
      cVar3 = FUN_180002bf0(4);
      if (cVar3 != '\0') {
        uVar6 = FUN_180002910();
        FUN_180002af0(uVar6,4,"[%s@%d] create thread param object failed",
                      "CMQServerListenMgr::AddAccept",CONCAT44(uVar10,0x4c));
      }
    }
    else {
      *(undefined4 *)(puVar7 + 1) = 1;
      puVar7[2] = 0xffffffffffffffff;
      *(undefined4 *)(puVar7 + 8) = 0xffffffff;
      *(undefined1 *)((longlong)puVar7 + 0x44) = 1;
      *puVar7 = 0;
      puVar7[3] = 0;
      puVar7[4] = 0;
      puVar7[5] = 0;
      puVar7[6] = 0;
      puVar7[7] = 0;
      puVar7[9] = 0;
      puVar7[10] = 0;
      puVar7[0xb] = 0;
      puVar7[0xc] = 0;
      puVar7[0xd] = 0;
      puVar7[0xe] = 0;
      *(undefined4 *)(puVar7 + 0xf) = 0;
      *puVar7 = param_2[2];
      puVar7[2] = *param_2;
      puVar7[3] = param_2[1];
      puVar7[4] = param_2[3];
      puVar7[6] = param_2[5];
      *(int *)(puVar7 + 8) = (int)param_2[7];
      puVar7[5] = param_2[4];
      *(undefined1 *)((longlong)puVar7 + 0x44) = *(undefined1 *)((longlong)param_2 + 0x3c);
      puVar7[7] = param_2[6];
      uVar2 = param_2[8];
      *(undefined4 *)(puVar7 + 1) = 1;
      puVar7[9] = uVar2;
      iVar4 = FUN_1800392c0();
      if (iVar4 != 0) {
        if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
          EnterCriticalSection(lpCriticalSection);
        }
        local_28 = (undefined8 *)*param_2;
        local_20 = puVar7;
        FUN_180034210(param_1 + 0x30,&local_28);
        FUN_180034250(param_1 + 0x30,&local_28);
        if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
          LeaveCriticalSection(lpCriticalSection);
        }
        return 0;
      }
      cVar3 = FUN_180002bf0(4);
      if (cVar3 != '\0') {
        DVar5 = GetLastError();
        uVar6 = FUN_180002910();
        FUN_180002af0(uVar6,4,"[%s@%d] create thread for socket[%p] accpet failed,syserr[%d]",
                      "CMQServerListenMgr::AddAccept",CONCAT44(uVar10,0x5e),*param_2,
                      CONCAT44(uVar11,DVar5));
      }
      operator_delete(puVar7);
    }
    return 3;
  }
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    LeaveCriticalSection(lpCriticalSection);
  }
  cVar3 = FUN_180002bf0(4);
  if (cVar3 != '\0') {
    uVar6 = FUN_180002910();
    FUN_180002af0(uVar6,4,"[%s@%d] hSocketHandle[%p] accept exsit","CMQServerListenMgr::AddAccept",
                  CONCAT44(uVar10,0x44),*param_2);
  }
  return 2;
}

