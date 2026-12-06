// rea decompile_all
// name: FUN_18000e700
// address: 0x18000e700
// body: available
// range: 0x18000e700-0x18000e89d inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_18000e700(longlong param_1,undefined8 param_2,char param_3,undefined4 param_4)

{
  LPCRITICAL_SECTION lpCriticalSection;
  int *piVar1;
  int iVar2;
  char cVar3;
  int iVar4;
  undefined8 uVar5;
  undefined1 auStack_98 [32];
  undefined4 local_78;
  undefined8 local_70;
  undefined4 local_68;
  undefined4 local_60;
  undefined8 local_58;
  LPCRITICAL_SECTION local_50;
  ulonglong local_48;
  
  local_58 = 0xfffffffffffffffe;
  local_48 = DAT_18005c000 ^ (ulonglong)auStack_98;
  cVar3 = FUN_180002bf0(2);
  if (cVar3 != '\0') {
    uVar5 = FUN_180002910();
    local_60 = *(undefined4 *)(param_1 + 0x78);
    local_78 = 0x9c;
    local_70 = param_2;
    local_68 = param_4;
    FUN_180002af0(uVar5,2,
                  "[%s@%d] want connect to server[%s],nConnTimeout[%d],client type[Require],m_dwSpliceSendBufSize[%d]"
                  ,"CMQCommRequire::Connect");
  }
  lpCriticalSection = (LPCRITICAL_SECTION)(param_1 + 0x208);
  local_50 = lpCriticalSection;
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    EnterCriticalSection(lpCriticalSection);
  }
  iVar4 = FUN_1800036f0(param_1,param_2,param_3,param_4);
  if (iVar4 == 0) {
    if (*(char *)(param_1 + 0x108) == '\0') {
      LOCK();
      piVar1 = (int *)(param_1 + 0x1b0);
      iVar4 = *piVar1;
      *piVar1 = *piVar1;
      UNLOCK();
      if (iVar4 != 0) {
        LOCK();
        *(int *)(param_1 + 0x1b0) = *(int *)(param_1 + 0x1b0) + -1;
        UNLOCK();
      }
      iVar4 = 0;
    }
    else {
      iVar4 = FUN_180004bd0(param_1,5,param_4);
      if (iVar4 == 0) {
        LOCK();
        *(undefined4 *)(param_1 + 0x1c8) = 2;
        UNLOCK();
        cVar3 = FUN_180002bf0(2);
        if (cVar3 != '\0') {
          uVar5 = FUN_180002910();
          local_78 = 0xc2;
          local_70 = param_2;
          FUN_180002af0(uVar5,2,"[%s@%d] want connect to server[%s] succ,client type[Require]",
                        "CMQCommRequire::Connect");
        }
        iVar4 = FUN_18000ec50(param_1);
      }
    }
  }
  else if (iVar4 == 0xe) {
    if (param_3 == '\0') {
      iVar4 = 0xf;
    }
    else {
      iVar4 = 0;
    }
  }
  else {
    LOCK();
    piVar1 = (int *)(param_1 + 0x1b0);
    iVar2 = *piVar1;
    *piVar1 = *piVar1;
    UNLOCK();
    if (iVar2 != 0) {
      LOCK();
      *(int *)(param_1 + 0x1b0) = *(int *)(param_1 + 0x1b0) + -1;
      UNLOCK();
    }
  }
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    LeaveCriticalSection(lpCriticalSection);
  }
  return iVar4;
}

