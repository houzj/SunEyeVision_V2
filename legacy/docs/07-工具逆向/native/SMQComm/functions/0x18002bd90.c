// rea decompile_all
// name: FUN_18002bd90
// address: 0x18002bd90
// body: available
// range: 0x18002bd90-0x18002bf5d inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_18002bd90(longlong param_1,undefined8 param_2,undefined4 param_3,undefined8 param_4,
                 undefined8 param_5,int param_6)

{
  int *piVar1;
  LPCRITICAL_SECTION lpCriticalSection;
  char cVar2;
  int iVar3;
  DWORD DVar4;
  LPVOID pvVar5;
  undefined8 uVar6;
  undefined8 uVar7;
  undefined4 uVar8;
  undefined1 auStack_98 [32];
  undefined4 local_78;
  undefined8 local_70;
  undefined8 local_68;
  undefined8 local_60;
  undefined8 local_58;
  undefined4 local_50;
  undefined8 local_48;
  LPCRITICAL_SECTION local_40;
  ulonglong local_38;
  
  local_48 = 0xfffffffffffffffe;
  local_38 = DAT_18005c000 ^ (ulonglong)auStack_98;
  iVar3 = -1;
  lpCriticalSection = (LPCRITICAL_SECTION)(param_1 + 0x80);
  local_40 = lpCriticalSection;
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    EnterCriticalSection(lpCriticalSection);
  }
  if (*(longlong *)(param_1 + 0x48) != 0) {
    *(undefined8 *)(*(longlong *)(param_1 + 0x48) + 8) = param_4;
    *(undefined8 *)(*(longlong *)(param_1 + 0x48) + 0x18) = param_5;
    *(undefined8 *)(*(longlong *)(param_1 + 0x48) + 0x10) = *(undefined8 *)(param_1 + 0x40);
    *(undefined4 *)(*(longlong *)(param_1 + 0x48) + 0x58) = param_3;
    if ((0 < param_6 * 1000) && (iVar3 = -1, *(int *)(*(longlong *)(param_1 + 0x48) + 0x5c) == 0)) {
      LOCK();
      piVar1 = (int *)(*(longlong *)(param_1 + 0x48) + 0x28);
      *piVar1 = *piVar1 + 1;
      UNLOCK();
      iVar3 = FUN_18003aae0(*(undefined8 *)(param_1 + 0x40),param_2,param_3,
                            *(undefined8 *)(param_1 + 0x48));
      if (iVar3 == 0) {
        iVar3 = 0;
      }
      else {
        cVar2 = FUN_180002bf0(3);
        if (cVar2 != '\0') {
          DVar4 = GetLastError();
          if (DAT_18005f2bc == '\0') {
            uVar8 = 0;
          }
          else {
            pvVar5 = TlsGetValue(DAT_18005c984);
            uVar8 = (int)pvVar5;
          }
          uVar6 = FUN_180002910();
          local_50 = 0;
          local_58 = CONCAT44(local_58._4_4_,iVar3);
          local_60 = *(undefined8 *)(param_1 + 0x40);
          local_68 = CONCAT44(local_68._4_4_,DVar4);
          local_70 = CONCAT44(local_70._4_4_,uVar8);
          local_78 = 0x1b8;
          FUN_180002af0(uVar6,3,
                        "[%s@%d] CIocpTcpTransmitter SendData fail, HPR_AsyncIO_SendToEx fail err[%d], errCode<%d>,m_iConnSocketFd[%d],nRet[%d],nConnFailedTimes[%d]"
                        ,"CIocpTcpTransmitter::SendData");
        }
        LOCK();
        piVar1 = (int *)(*(longlong *)(param_1 + 0x48) + 0x28);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
      }
    }
    cVar2 = FUN_180002bf0(0);
    if (cVar2 != '\0') {
      uVar6 = *(undefined8 *)(param_1 + 0x40);
      uVar7 = FUN_180002910();
      local_58 = *(undefined8 *)(param_1 + 0x48);
      local_60 = CONCAT44(local_60._4_4_,iVar3);
      local_78 = 0x1e4;
      local_70 = uVar6;
      local_68 = uVar6;
      FUN_180002af0(uVar7,0,
                    "[%s@%d] CIocpTcpTransmitter SendData SUCC socket handle[%d]--[%p],nRet[%d],m_pSendIocpData[%p]"
                    ,"CIocpTcpTransmitter::SendData");
    }
  }
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    LeaveCriticalSection(lpCriticalSection);
  }
  return iVar3;
}

