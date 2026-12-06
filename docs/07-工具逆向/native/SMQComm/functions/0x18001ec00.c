// rea decompile_all
// name: FUN_18001ec00
// address: 0x18001ec00
// body: available
// range: 0x18001ec00-0x18001ecfb inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

bool FUN_18001ec00(undefined8 param_1,undefined8 *param_2,longlong *param_3,longlong param_4)

{
  int iVar1;
  longlong lVar2;
  undefined1 auStack_68 [32];
  longlong local_48;
  int iStack_40;
  ulonglong local_38;
  
  local_38 = DAT_18005c000 ^ (ulonglong)auStack_68;
  if (*param_3 < 1) {
    local_48 = 0;
    iStack_40 = 0;
  }
  else {
    lVar2 = _Xtime_get_ticks();
    lVar2 = lVar2 * 100 + *param_3 * 1000000;
    local_48 = lVar2 / 1000000000;
    iStack_40 = (int)lVar2 + (int)local_48 * -1000000000;
  }
  do {
    if (*(longlong *)(param_4 + 0x28) != *(longlong *)(param_4 + 0x20)) break;
    iVar1 = _Mtx_current_owns(*param_2);
    if (iVar1 == 0) {
      std::_Throw_Cpp_error(4);
    }
    iVar1 = _Cnd_timedwait(param_1,*param_2,&local_48);
    if (iVar1 != 0) {
      if (iVar1 == 2) break;
      std::_Throw_C_error(iVar1);
    }
  } while (iVar1 != 2);
  return *(longlong *)(param_4 + 0x28) != *(longlong *)(param_4 + 0x20);
}

