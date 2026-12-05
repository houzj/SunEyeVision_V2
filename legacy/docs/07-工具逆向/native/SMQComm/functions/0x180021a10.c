// rea decompile_all
// name: FUN_180021a10
// address: 0x180021a10
// body: available
// range: 0x180021a10-0x180021ac7 inclusive
// range: 0x180021ac9-0x180021afb inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x180021ac3 to 0x18003f88e MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x000180021ac9) */

undefined8 * FUN_180021a10(undefined8 *param_1,undefined8 *param_2,undefined8 param_3)

{
  char cVar1;
  undefined1 auStack_88 [32];
  undefined1 local_68;
  undefined **local_60 [3];
  undefined8 local_48;
  undefined **local_40 [3];
  char *local_28;
  ulonglong local_20;
  
  local_48 = 0xfffffffffffffffe;
  local_20 = DAT_18005c000 ^ (ulonglong)auStack_88;
  if (param_1[2] == 0) {
    FUN_180021ec0(param_1,param_3);
    *param_2 = *param_1;
  }
  else {
    cVar1 = *(char *)(param_1[2] + 0x11);
    if ((cVar1 == '\0') || (cVar1 == 's')) {
      FUN_180021ec0(param_1,param_3);
    }
    else {
      if (cVar1 != 'p') {
        local_28 = "invalid type specifier";
        std::exception::exception((exception *)local_60,&local_28);
        local_60[0] = fmt::v5::format_error::vftable;
        local_68 = 1;
        std::exception::exception((exception *)local_40,(exception *)local_60);
        local_40[0] = fmt::v5::format_error::vftable;
                    /* WARNING: Subroutine does not return */
        _CxxThrowException(local_40,(ThrowInfo *)&DAT_18005a4e8);
      }
      FUN_180021e10(param_1,param_3);
    }
    *param_2 = *param_1;
  }
  return param_2;
}

