// rea decompile_all
// name: FUN_180028cd0
// address: 0x180028cd0
// body: available
// range: 0x180028cd0-0x180028ddb inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180028cd0(ulonglong *param_1,longlong param_2,undefined *param_3)

{
  ulonglong *_Src;
  size_t _Size;
  undefined1 auStackY_88 [32];
  void *local_50 [2];
  undefined8 local_40;
  ulonglong local_38;
  ulonglong local_30;
  
  local_30 = DAT_18003c000 ^ (ulonglong)auStackY_88;
  _Src = (ulonglong *)(param_2 + -0x20);
  local_38 = 0xf;
  local_40 = 0;
  local_50[0] = (void *)((ulonglong)local_50[0] & 0xffffffffffffff00);
  if (*(ulonglong *)(param_2 + -8) < 0x10) {
    _Size = *(longlong *)(param_2 + -0x10) + 1;
    if (_Size != 0) {
      memmove(local_50,_Src,_Size);
    }
  }
  else {
    local_50[0] = (void *)*_Src;
    *_Src = 0;
  }
  local_40 = *(undefined8 *)(param_2 + -0x10);
  local_38 = *(ulonglong *)(param_2 + -8);
  *(undefined8 *)(param_2 + -8) = 0xf;
  *(undefined8 *)(param_2 + -0x10) = 0;
  *(undefined1 *)_Src = 0;
  if (_Src != param_1) {
    if (0xf < *(ulonglong *)(param_2 + -8)) {
      operator_delete((void *)*_Src);
    }
    *(undefined8 *)(param_2 + -8) = 0xf;
    *(undefined8 *)(param_2 + -0x10) = 0;
    *(undefined1 *)_Src = 0;
    FUN_180001c70(_Src,param_1);
  }
  FUN_180028890((longlong)param_1,0,(param_2 - (longlong)param_1) + -0x20 >> 5,local_50,param_3);
  if (0xf < local_38) {
    operator_delete(local_50[0]);
  }
  return;
}

