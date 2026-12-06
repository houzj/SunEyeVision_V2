// rea decompile_all
// name: FUN_18002bf60
// address: 0x18002bf60
// body: available
// range: 0x18002bf60-0x18002c072 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8
FUN_18002bf60(longlong param_1,undefined8 param_2,undefined4 param_3,undefined8 param_4,
             undefined8 param_5)

{
  LPCRITICAL_SECTION lpCriticalSection;
  int *piVar1;
  char cVar2;
  int iVar3;
  DWORD DVar4;
  undefined8 uVar5;
  undefined1 auStack_88 [32];
  undefined4 local_68;
  DWORD local_60;
  undefined8 local_58;
  undefined8 local_48;
  LPCRITICAL_SECTION local_40;
  ulonglong local_38;
  
  local_48 = 0xfffffffffffffffe;
  local_38 = DAT_18005c000 ^ (ulonglong)auStack_88;
  lpCriticalSection = (LPCRITICAL_SECTION)(param_1 + 0x50);
  local_40 = lpCriticalSection;
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    EnterCriticalSection(lpCriticalSection);
  }
  if (*(longlong *)(param_1 + 0x78) != 0) {
    *(undefined8 *)(*(longlong *)(param_1 + 0x78) + 8) = param_4;
    *(undefined8 *)(*(longlong *)(param_1 + 0x78) + 0x18) = param_5;
    *(longlong *)(*(longlong *)(param_1 + 0x78) + 0x20) = param_1;
    LOCK();
    piVar1 = (int *)(*(longlong *)(param_1 + 0x78) + 0x28);
    *piVar1 = *piVar1 + 1;
    UNLOCK();
    iVar3 = FUN_18003ac30(*(undefined8 *)(param_1 + 0x40),param_2,param_3,
                          *(undefined8 *)(param_1 + 0x78));
    if (iVar3 == 0) {
      uVar5 = 0;
      goto LAB_18002c04b;
    }
    cVar2 = FUN_180002bf0(4);
    if (cVar2 != '\0') {
      DVar4 = GetLastError();
      uVar5 = FUN_180002910();
      local_58 = *(undefined8 *)(param_1 + 0x40);
      local_68 = 0x209;
      local_60 = DVar4;
      FUN_180002af0(uVar5,4,
                    "[%s@%d] CIocpTcpTransmitter RecvData Failed, HPR_AsyncIO_RecvEx fail, errCode<%d>,socketid[%d]"
                    ,"CIocpTcpTransmitter::RecvData");
    }
    LOCK();
    piVar1 = (int *)(*(longlong *)(param_1 + 0x78) + 0x28);
    *piVar1 = *piVar1 + -1;
    UNLOCK();
  }
  uVar5 = 0xffffffff;
LAB_18002c04b:
  if (lpCriticalSection != (LPCRITICAL_SECTION)0x0) {
    LeaveCriticalSection(lpCriticalSection);
  }
  return uVar5;
}

