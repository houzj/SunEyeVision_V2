// rea decompile_all
// name: FUN_18000e350
// address: 0x18000e350
// body: available
// range: 0x18000e350-0x18000e687 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


undefined8 FUN_18000e350(longlong param_1,undefined8 param_2,undefined8 param_3,uint param_4)

{
  int *piVar1;
  undefined1 uVar2;
  int iVar3;
  char cVar4;
  int iVar5;
  undefined8 uVar6;
  longlong lVar7;
  longlong lVar8;
  longlong lVar9;
  _FILETIME local_res8;
  undefined8 local_res10;
  undefined8 *in_stack_ffffffffffffff48;
  undefined4 uVar11;
  undefined8 uVar10;
  undefined8 in_stack_ffffffffffffff58;
  undefined4 uVar12;
  _FILETIME local_78;
  _FILETIME local_70;
  longlong local_68;
  undefined8 local_60;
  undefined2 local_58;
  
  uVar12 = (undefined4)((ulonglong)in_stack_ffffffffffffff58 >> 0x20);
  local_res10 = param_2;
  cVar4 = FUN_180002bf0(0);
  uVar11 = (undefined4)((ulonglong)in_stack_ffffffffffffff48 >> 0x20);
  if (cVar4 != '\0') {
    uVar6 = FUN_180002910();
    in_stack_ffffffffffffff48 = (undefined8 *)CONCAT44(uVar11,0x45);
    FUN_180002af0(uVar6,0,"[%s@%d] RecvDataEx----nTimeOut[%d],real need recv timeout[%d],---[",
                  "CMQCommRequire::RecvDataEx",in_stack_ffffffffffffff48,param_4,
                  CONCAT44(uVar12,*(undefined4 *)(param_1 + 0x68)));
  }
  if (param_4 == 0) {
    param_4 = *(uint *)(param_1 + 0x68);
  }
  lVar9 = (ulonglong)param_4 * 1000;
  GetSystemTimeAsFileTime(&local_res8);
  lVar8 = (longlong)local_res8 / 10 + -0x295e9648864000;
  do {
    LOCK();
    piVar1 = (int *)(param_1 + 0x1b0);
    iVar5 = *piVar1;
    *piVar1 = *piVar1;
    UNLOCK();
    if (iVar5 == 0) break;
    Sleep(0);
    GetSystemTimeAsFileTime(&local_78);
  } while (((longlong)local_78 / 10 - lVar8) + -0x295e9648864000 <= lVar9);
  GetSystemTimeAsFileTime(&local_70);
  uVar6 = local_res10;
  uVar11 = (undefined4)((ulonglong)in_stack_ffffffffffffff48 >> 0x20);
  lVar8 = ((lVar8 - (longlong)local_70 / 10) + 0x295e9648864000 + lVar9) / 1000;
  LOCK();
  piVar1 = (int *)(param_1 + 0x1c8);
  iVar5 = *piVar1;
  *piVar1 = *piVar1;
  UNLOCK();
  if (iVar5 == 1) {
    iVar5 = 0;
    lVar7 = lVar8 / 10;
    if (lVar8 != lVar7 * 10) {
      lVar7 = lVar7 + 1;
    }
    local_68 = lVar7;
    iVar3 = 0;
    if (0 < lVar7) {
      while (iVar5 = iVar3, uVar11 = (undefined4)((ulonglong)in_stack_ffffffffffffff48 >> 0x20),
            *(char *)(param_1 + 0x108) != '\0') {
        in_stack_ffffffffffffff48 = &local_60;
        local_60 = 0xffffffffffffffff;
        local_58 = 0;
        iVar5 = FUN_18002efa0(param_1,uVar6,param_3,10,in_stack_ffffffffffffff48);
        uVar11 = (undefined4)((ulonglong)in_stack_ffffffffffffff48 >> 0x20);
        if ((iVar5 == 0) || (lVar7 = lVar7 + -1, iVar3 = iVar5, lVar7 < 1)) break;
      }
    }
    cVar4 = FUN_180002bf0(1);
    if (cVar4 != '\0') {
      uVar2 = *(undefined1 *)(param_1 + 0x108);
      uVar6 = FUN_180002910();
      uVar10 = CONCAT44(uVar11,0x75);
      FUN_180002af0(uVar6,1,
                    "[%s@%d] RecvDataEx ret status[%d],nLoopTimesTemp[%lld],m_bCallConn[%d],nLoopTimes[%lld],nNeedWaitTimeTmp[%lld],nNeedWaitTime[%lld]"
                    ,"CMQCommRequire::RecvDataEx",uVar10,iVar5,local_68,uVar2,lVar7,lVar9,lVar8);
      uVar11 = (undefined4)((ulonglong)uVar10 >> 0x20);
    }
    if (iVar5 == 0) {
      cVar4 = FUN_180002bf0(0);
      if (cVar4 != '\0') {
        uVar6 = FUN_180002910();
        FUN_180002af0(uVar6,0,"[%s@%d] recv data from server","CMQCommRequire::RecvDataEx",
                      CONCAT44(uVar11,0x86));
      }
      LOCK();
      *(undefined4 *)(param_1 + 0x1c8) = 2;
      UNLOCK();
      uVar6 = 0;
    }
    else {
      LOCK();
      piVar1 = (int *)(param_1 + 0x1b0);
      iVar5 = *piVar1;
      *piVar1 = *piVar1;
      UNLOCK();
      if (iVar5 == 0) {
        LOCK();
        *(undefined4 *)(param_1 + 0x1c8) = 2;
        UNLOCK();
        uVar6 = 9;
      }
      else {
        uVar6 = 0xe;
      }
    }
  }
  else {
    cVar4 = FUN_180002bf0(4);
    if (cVar4 != '\0') {
      uVar6 = FUN_180002910();
      FUN_180002af0(uVar6,4,"[%s@%d] current status is[%d],socketid [%d]",
                    "CMQCommRequire::RecvDataEx",CONCAT44(uVar11,0x5e),iVar5,
                    *(undefined8 *)(param_1 + 0x10));
    }
    uVar6 = 0xb;
  }
  return uVar6;
}

