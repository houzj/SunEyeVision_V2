// rea decompile_all
// name: FUN_180017eb0
// address: 0x180017eb0
// body: available
// range: 0x180017eb0-0x180017f52 inclusive
// non_contiguous: false
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180017eb0(longlong *param_1,longlong param_2)

{
  longlong *plVar1;
  undefined1 auStack_48 [32];
  longlong *local_28;
  longlong *local_20;
  ulonglong local_18;
  
  local_18 = DAT_18005c000 ^ (ulonglong)auStack_48;
  plVar1 = (longlong *)param_1[5];
  local_20 = (longlong *)param_1[6];
  local_28 = plVar1;
  if (plVar1 != local_20) {
    do {
      if (*(int *)(*plVar1 + 8) <= *(int *)(param_2 + 0x10)) {
        local_28 = plVar1;
        (**(code **)(*(longlong *)*plVar1 + 8))((longlong *)*plVar1,param_2);
      }
      plVar1 = plVar1 + 2;
      local_28 = plVar1;
    } while (plVar1 != local_20);
  }
  if ((*(int *)((longlong)param_1 + 0x44) <= *(int *)(param_2 + 0x10)) &&
     (*(int *)(param_2 + 0x10) != 6)) {
    (**(code **)(*param_1 + 0x18))(param_1);
  }
  return;
}

