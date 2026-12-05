// rea decompile_all
// name: FUN_18001b680
// address: 0x18001b680
// body: available
// range: 0x18001b680-0x18001b7a4 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18001b680(longlong param_1)

{
  int iVar1;
  ulonglong uVar2;
  undefined1 auStack_48 [32];
  undefined8 local_28;
  longlong local_20;
  undefined8 local_18;
  ulonglong local_10;
  
  local_28 = 0xfffffffffffffffe;
  local_10 = DAT_18005c000 ^ (ulonglong)auStack_48;
  local_18 = 0;
  local_20 = param_1;
  iVar1 = _Mtx_lock();
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  local_18 = CONCAT71(local_18._1_7_,1);
  if ((*(longlong *)(param_1 + 0x28) + 1U) % *(ulonglong *)(param_1 + 0x18) ==
      *(ulonglong *)(param_1 + 0x20)) {
    do {
      iVar1 = _Cnd_wait(param_1 + 0x10);
      if (iVar1 != 0) {
        std::_Throw_C_error(iVar1);
      }
    } while ((*(longlong *)(param_1 + 0x28) + 1U) % *(ulonglong *)(param_1 + 0x18) ==
             *(ulonglong *)(param_1 + 0x20));
  }
  FUN_180017fa0(*(longlong *)(param_1 + 0x28) * 0x110 + *(longlong *)(param_1 + 0x30));
  uVar2 = (*(longlong *)(param_1 + 0x28) + 1U) % *(ulonglong *)(param_1 + 0x18);
  *(ulonglong *)(param_1 + 0x28) = uVar2;
  if (uVar2 == *(ulonglong *)(param_1 + 0x20)) {
    *(ulonglong *)(param_1 + 0x20) =
         (*(ulonglong *)(param_1 + 0x20) + 1) % *(ulonglong *)(param_1 + 0x18);
    *(longlong *)(param_1 + 0x48) = *(longlong *)(param_1 + 0x48) + 1;
  }
  iVar1 = _Mtx_unlock(param_1);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  iVar1 = _Cnd_signal(param_1 + 8);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  return;
}

