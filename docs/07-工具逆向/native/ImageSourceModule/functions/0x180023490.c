// rea decompile_all
// name: FUN_180023490
// address: 0x180023490
// body: available
// range: 0x180023490-0x18002355d inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB ImageSourceModule.pdb (GUID 59b71115-6636-4119-9595-ea72055fccc4, age (hex) d, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

bool FUN_180023490(LPCSTR param_1,LPCSTR param_2)

{
  int iVar1;
  LPCWSTR **psz1;
  LPCWSTR psz2;
  undefined1 auStack_78 [32];
  undefined8 local_58;
  WCHAR local_50;
  undefined6 uStack_4e;
  undefined8 local_40;
  ulonglong local_38;
  LPCWSTR *local_30 [3];
  ulonglong local_18;
  ulonglong local_10;
  
  local_58 = 0xfffffffffffffffe;
  local_10 = DAT_18003c000 ^ (ulonglong)auStack_78;
  if (0xf < *(ulonglong *)(param_1 + 0x18)) {
    param_1 = *(LPCSTR *)param_1;
  }
  FUN_18000aca0(local_30,param_1);
  if (0xf < *(ulonglong *)(param_2 + 0x18)) {
    param_2 = *(LPCSTR *)param_2;
  }
  FUN_18000aca0(&local_50,param_2);
  psz2 = &local_50;
  if (7 < local_38) {
    psz2 = (LPCWSTR)CONCAT62(uStack_4e,local_50);
  }
  psz1 = local_30;
  if (7 < local_18) {
    psz1 = (LPCWSTR **)local_30[0];
  }
  iVar1 = StrCmpLogicalW((LPCWSTR)psz1,psz2);
  if (7 < local_38) {
    operator_delete((void *)CONCAT62(uStack_4e,local_50));
  }
  local_38 = 7;
  local_40 = 0;
  local_50 = L'\0';
  if (7 < local_18) {
    operator_delete(local_30[0]);
  }
  return iVar1 < 0;
}

