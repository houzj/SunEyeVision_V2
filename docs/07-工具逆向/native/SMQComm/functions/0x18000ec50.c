// rea decompile_all
// name: FUN_18000ec50
// address: 0x18000ec50
// body: available
// range: 0x18000ec50-0x18000edf0 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_18000ec50(longlong param_1)

{
  LPCRITICAL_SECTION lpCriticalSection;
  int *piVar1;
  int iVar2;
  char cVar3;
  undefined8 uVar4;
  int iVar5;
  int iVar6;
  undefined1 auStack_78 [32];
  undefined4 local_58;
  int local_50;
  undefined8 local_48;
  undefined8 local_38;
  LPCRITICAL_SECTION local_30;
  ulonglong local_28;
  
  local_38 = 0xfffffffffffffffe;
  local_28 = DAT_18005c000 ^ (ulonglong)auStack_78;
  lpCriticalSection = (LPCRITICAL_SECTION)(param_1 + 0x1d0);
  local_30 = lpCriticalSection;
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    EnterCriticalSection(lpCriticalSection);
  }
  iVar6 = 0;
  if (*(longlong *)(param_1 + 0x1f8) != 0) {
    LOCK();
    *(undefined4 *)(param_1 + 0x1c8) = 1;
    UNLOCK();
    iVar6 = 0;
    LOCK();
    piVar1 = (int *)(param_1 + 0x1b0);
    iVar5 = *piVar1;
    *piVar1 = *piVar1;
    UNLOCK();
    if (iVar5 == 0) {
      iVar5 = FUN_180004230(param_1,*(undefined8 *)(param_1 + 0x1f8),
                            *(undefined4 *)(param_1 + 0x200),10);
      if (iVar5 == 0) {
        cVar3 = FUN_180002bf0(2);
        if (cVar3 != '\0') {
          uVar4 = FUN_180002910();
          local_48 = *(undefined8 *)(param_1 + 0x1f8);
          local_50 = *(int *)(param_1 + 0x204);
          local_58 = 0x14f;
          FUN_180002af0(uVar4,2,
                        "[%s@%d] SendData  temp save data succ,m_dwReqSendBufSize[%d],m_pReqSendData[%p]"
                        ,"CMQCommRequire::SendTempSaveData");
        }
        uVar4 = FUN_180005ca0();
        FUN_18002d0b0(uVar4,*(undefined8 *)(param_1 + 0x1f8),*(undefined4 *)(param_1 + 0x204));
        *(undefined8 *)(param_1 + 0x1f8) = 0;
        *(undefined8 *)(param_1 + 0x200) = 0;
        goto LAB_18000edbf;
      }
    }
    else {
      iVar5 = 0xe;
    }
    cVar3 = FUN_180002bf0(4);
    if (cVar3 != '\0') {
      uVar4 = FUN_180002910();
      local_58 = 0x146;
      local_50 = iVar5;
      FUN_180002af0(uVar4,4,"[%s@%d] SendData  Fail!,Error[%d]","CMQCommRequire::SendTempSaveData");
    }
    LOCK();
    *(undefined4 *)(param_1 + 0x1c8) = 2;
    UNLOCK();
    LOCK();
    piVar1 = (int *)(param_1 + 0x1b0);
    iVar2 = *piVar1;
    *piVar1 = *piVar1;
    UNLOCK();
    iVar6 = iVar5;
    if (iVar2 != 0) {
      iVar6 = 0xe;
    }
  }
LAB_18000edbf:
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    LeaveCriticalSection(lpCriticalSection);
  }
  return iVar6;
}

