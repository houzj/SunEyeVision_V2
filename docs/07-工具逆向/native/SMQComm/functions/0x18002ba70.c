// rea decompile_all
// name: FUN_18002ba70
// address: 0x18002ba70
// body: available
// range: 0x18002ba70-0x18002bd85 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_18002ba70(ulonglong param_1)

{
  int *piVar1;
  int iVar2;
  void *pvVar3;
  char cVar4;
  undefined8 uVar5;
  LPCRITICAL_SECTION p_Var6;
  undefined1 auStack_78 [32];
  undefined4 local_58;
  undefined8 local_50;
  ulonglong local_48;
  undefined8 local_38;
  LPCRITICAL_SECTION local_30;
  LPCRITICAL_SECTION local_28;
  ulonglong local_20;
  
  local_38 = 0xfffffffffffffffe;
  local_20 = DAT_18005c000 ^ (ulonglong)auStack_78;
  if (*(int *)(param_1 + 0xac) == 0) {
    return 0;
  }
  *(undefined4 *)(param_1 + 0xac) = 0;
  cVar4 = FUN_180002bf0(2);
  if (cVar4 != '\0') {
    uVar5 = FUN_180002910();
    local_50 = *(undefined8 *)(param_1 + 0x40);
    local_58 = 0x13f;
    local_48 = param_1;
    FUN_180002af0(uVar5,2,"[%s@%d] want unbind socket,socket id[%d],this[%p]",
                  "CIocpTcpTransmitter::Close");
  }
  if (*(longlong *)(param_1 + 0x40) != -1) {
    cVar4 = FUN_180002bf0(2);
    if (cVar4 != '\0') {
      uVar5 = FUN_180002910();
      local_48 = local_48 & 0xffffffff00000000;
      local_50 = *(undefined8 *)(param_1 + 0x40);
      local_58 = 0x143;
      FUN_180002af0(uVar5,2,"[%s@%d] HPR_AsyncIO_UnBindIOHandleEx ---Socketid[%d],Ret[%d]",
                    "CIocpTcpTransmitter::Close");
    }
    *(undefined8 *)(param_1 + 0x40) = 0xffffffffffffffff;
  }
  if (*(longlong *)(param_1 + 0x78) != 0) {
    p_Var6 = (LPCRITICAL_SECTION)(*(longlong *)(param_1 + 0x78) + 0x30);
    if (p_Var6 != (LPCRITICAL_SECTION)0x0) {
      EnterCriticalSection(p_Var6);
    }
    *(undefined4 *)(*(longlong *)(param_1 + 0x78) + 0x5c) = 1;
    if (p_Var6 != (LPCRITICAL_SECTION)0x0) {
      LeaveCriticalSection(p_Var6);
    }
  }
  if (*(longlong *)(param_1 + 0x48) != 0) {
    p_Var6 = (LPCRITICAL_SECTION)(*(longlong *)(param_1 + 0x48) + 0x30);
    if (p_Var6 != (LPCRITICAL_SECTION)0x0) {
      EnterCriticalSection(p_Var6);
    }
    *(undefined4 *)(*(longlong *)(param_1 + 0x48) + 0x5c) = 1;
    if (p_Var6 != (LPCRITICAL_SECTION)0x0) {
      LeaveCriticalSection(p_Var6);
    }
  }
  *(undefined8 *)(param_1 + 0x38) = 0;
  if (*(longlong *)(param_1 + 0x78) != 0) {
    p_Var6 = (LPCRITICAL_SECTION)(param_1 + 0x50);
    local_30 = p_Var6;
    if (p_Var6 != (LPCRITICAL_SECTION)0x0) {
      EnterCriticalSection(p_Var6);
    }
    LOCK();
    piVar1 = (int *)(*(longlong *)(param_1 + 0x78) + 0x28);
    iVar2 = *piVar1;
    *piVar1 = *piVar1 + -1;
    UNLOCK();
    if (iVar2 == 1) {
      cVar4 = FUN_180002bf0(2);
      if (cVar4 != '\0') {
        uVar5 = FUN_180002910();
        local_50 = *(undefined8 *)(param_1 + 0x78);
        local_58 = 0x15e;
        FUN_180002af0(uVar5,2,"[%s@%d] delete m_pRevcIocpData:%p","CIocpTcpTransmitter::Close");
      }
      pvVar3 = *(void **)(param_1 + 0x78);
      if (pvVar3 != (void *)0x0) {
        if ((LPCRITICAL_SECTION)((longlong)pvVar3 + 0x30) != (LPCRITICAL_SECTION)0x0) {
          DeleteCriticalSection((LPCRITICAL_SECTION)((longlong)pvVar3 + 0x30));
        }
        operator_delete(pvVar3);
      }
      *(undefined8 *)(param_1 + 0x78) = 0;
    }
    if (p_Var6 != (LPCRITICAL_SECTION)0x0) {
      LeaveCriticalSection(p_Var6);
    }
  }
  if (*(longlong *)(param_1 + 0x48) != 0) {
    p_Var6 = (LPCRITICAL_SECTION)(param_1 + 0x80);
    local_28 = p_Var6;
    if (p_Var6 != (LPCRITICAL_SECTION)0x0) {
      EnterCriticalSection(p_Var6);
    }
    LOCK();
    piVar1 = (int *)(*(longlong *)(param_1 + 0x48) + 0x28);
    iVar2 = *piVar1;
    *piVar1 = *piVar1 + -1;
    UNLOCK();
    if (iVar2 == 1) {
      cVar4 = FUN_180002bf0(2);
      if (cVar4 != '\0') {
        uVar5 = FUN_180002910();
        local_50 = *(undefined8 *)(param_1 + 0x48);
        local_58 = 0x16b;
        FUN_180002af0(uVar5,2,"[%s@%d] delete m_pSendIocpData:%p","CIocpTcpTransmitter::Close");
      }
      pvVar3 = *(void **)(param_1 + 0x48);
      if (pvVar3 != (void *)0x0) {
        if ((LPCRITICAL_SECTION)((longlong)pvVar3 + 0x30) != (LPCRITICAL_SECTION)0x0) {
          DeleteCriticalSection((LPCRITICAL_SECTION)((longlong)pvVar3 + 0x30));
        }
        operator_delete(pvVar3);
      }
    }
    *(undefined8 *)(param_1 + 0x48) = 0;
    if (p_Var6 != (LPCRITICAL_SECTION)0x0) {
      LeaveCriticalSection(p_Var6);
    }
  }
  if (*(int *)(param_1 + 0xec) == 0) {
    if (*(code **)(param_1 + 0xf0) != (code *)0x0) {
      (**(code **)(param_1 + 0xf0))
                (*(undefined8 *)(param_1 + 0x18),*(undefined4 *)(param_1 + 0x20),
                 *(undefined8 *)(param_1 + 0xf8));
    }
    *(undefined4 *)(param_1 + 0x20) = 0;
  }
  else {
    if (*(void **)(param_1 + 0x18) == (void *)0x0) goto LAB_18002bd2c;
    operator_delete__(*(void **)(param_1 + 0x18));
  }
  *(undefined8 *)(param_1 + 0x18) = 0;
LAB_18002bd2c:
  cVar4 = FUN_180002bf0(2);
  if (cVar4 != '\0') {
    uVar5 = FUN_180002910();
    local_58 = 0x183;
    FUN_180002af0(uVar5,2,"[%s@%d] want close socket,socket out---","CIocpTcpTransmitter::Close");
  }
  return 0;
}

