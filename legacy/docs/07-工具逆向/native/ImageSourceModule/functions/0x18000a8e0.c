// rea decompile_all
// name: FUN_18000a8e0
// address: 0x18000a8e0
// body: available
// range: 0x18000a8e0-0x18000a9dd inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong * FUN_18000a8e0(ulonglong *param_1)

{
  BOOL BVar1;
  DWORD DVar2;
  ulonglong uVar3;
  undefined1 auStack_858 [32];
  undefined4 local_838;
  HMODULE local_830;
  undefined8 local_828;
  ulonglong *local_820;
  WCHAR local_818;
  undefined1 local_816 [2046];
  ulonglong local_18;
  
  local_828 = 0xfffffffffffffffe;
  local_18 = DAT_18003c000 ^ (ulonglong)auStack_858;
  uVar3 = 0;
  local_838 = 0;
  param_1[3] = 7;
  param_1[2] = 0;
  *(undefined2 *)param_1 = 0;
  local_820 = param_1;
  FUN_180002350(param_1,&DAT_18002eb1c,0);
  local_838 = 1;
  local_830 = (HMODULE)0x0;
  BVar1 = GetModuleHandleExW(6,(LPCWSTR)FUN_18000a9e0,&local_830);
  if (BVar1 != 0) {
    local_818 = L'\0';
    memset(local_816,0,0x7fe);
    DVar2 = GetModuleFileNameW(local_830,&local_818,0x400);
    if (DVar2 != 0) {
      if (local_818 != L'\0') {
        uVar3 = 0xffffffffffffffff;
        do {
          uVar3 = uVar3 + 1;
        } while (*(short *)(local_816 + uVar3 * 2 + -2) != 0);
      }
      FUN_180002350(param_1,&local_818,uVar3);
    }
  }
  return param_1;
}

