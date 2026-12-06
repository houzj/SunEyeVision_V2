// rea decompile_all
// name: FUN_18002b380
// address: 0x18002b380
// body: available
// range: 0x18002b380-0x18002b539 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18002b380(int param_1,undefined4 param_2,int *param_3)

{
  LPCRITICAL_SECTION p_Var1;
  int *piVar2;
  int iVar3;
  char cVar4;
  undefined8 uVar5;
  undefined1 auStack_78 [32];
  undefined4 local_58;
  int local_50;
  int *local_48;
  int local_40;
  undefined8 local_38;
  LPCRITICAL_SECTION local_30;
  ulonglong local_28;
  
  local_38 = 0xfffffffffffffffe;
  local_28 = DAT_18005c000 ^ (ulonglong)auStack_78;
  if (param_3 == (int *)0x0) {
    cVar4 = FUN_180002bf0(4);
    if (cVar4 != '\0') {
      uVar5 = FUN_180002910();
      local_58 = 0x83;
      FUN_180002af0(uVar5,4,"[%s@%d] pIocpData is null","IocpTcpCallbackSend");
    }
  }
  else {
    if (param_1 != 0) {
      if (param_1 == 1) {
        cVar4 = FUN_180002bf0(4);
        if (cVar4 == '\0') {
          return;
        }
        uVar5 = FUN_180002910();
        local_50 = 1;
        local_58 = 0x8d;
        local_48 = param_3;
        FUN_180002af0(uVar5,4,"[%s@%d] IocpTcpCallbackSend pIocpData--nErrorCode[%d], pUserData[%p]"
                      ,"IocpTcpCallbackSend");
        return;
      }
      cVar4 = FUN_180002bf0(4);
      if (cVar4 != '\0') {
        uVar5 = FUN_180002910();
        local_48 = *(int **)(param_3 + 4);
        local_50 = *param_3;
        local_58 = 0x91;
        local_40 = param_1;
        FUN_180002af0(uVar5,4,
                      "[%s@%d] IocpTcpCallbackSend pIocpData--eIocpType[%d],ConnSocketFd[%p],nErrorCode[%d]"
                      ,"IocpTcpCallbackSend");
      }
      if (*param_3 == 0) {
        p_Var1 = (LPCRITICAL_SECTION)(param_3 + 0xc);
        if (p_Var1 != (LPCRITICAL_SECTION)0x0) {
          EnterCriticalSection(p_Var1);
        }
        param_3[0x17] = 1;
        if (p_Var1 != (LPCRITICAL_SECTION)0x0) {
          LeaveCriticalSection(p_Var1);
        }
      }
    }
    p_Var1 = (LPCRITICAL_SECTION)(param_3 + 0xc);
    local_30 = p_Var1;
    if (p_Var1 != (LPCRITICAL_SECTION)0x0) {
      EnterCriticalSection(p_Var1);
    }
    if ((param_3[0x17] == 0) && (*(code **)(param_3 + 2) != (code *)0x0)) {
      (**(code **)(param_3 + 2))(param_1,param_2,*(undefined8 *)(param_3 + 6));
    }
    if (p_Var1 != (LPCRITICAL_SECTION)0x0) {
      LeaveCriticalSection(p_Var1);
    }
    LOCK();
    piVar2 = param_3 + 10;
    iVar3 = *piVar2;
    *piVar2 = *piVar2 + -1;
    UNLOCK();
    if (iVar3 == 1) {
      if (p_Var1 != (LPCRITICAL_SECTION)0x0) {
        DeleteCriticalSection(p_Var1);
      }
      operator_delete(param_3);
    }
  }
  return;
}

