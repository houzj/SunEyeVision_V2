// rea decompile_all
// name: FUN_1800222a0
// address: 0x1800222a0
// body: available
// range: 0x1800222a0-0x180022399 inclusive
// range: 0x18002239b-0x180022419 inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x180022395 to 0x18003f88e MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x00018002239b) */

longlong * FUN_1800222a0(longlong *param_1,longlong *param_2,undefined2 param_3)

{
  ulonglong uVar1;
  longlong lVar2;
  undefined8 *puVar3;
  undefined1 auStack_a8 [32];
  undefined1 local_88;
  undefined2 local_86 [3];
  longlong *local_80;
  undefined2 local_78;
  undefined **local_70 [3];
  undefined **local_58 [3];
  undefined8 local_40;
  char *local_38;
  ulonglong local_30;
  
  local_40 = 0xfffffffffffffffe;
  local_30 = DAT_18005c000 ^ (ulonglong)auStack_a8;
  lVar2 = param_1[2];
  local_80 = param_1;
  local_78 = param_3;
  if (lVar2 == 0) {
    puVar3 = (undefined8 *)*param_1;
    lVar2 = puVar3[2];
    uVar1 = lVar2 + 1;
    if ((ulonglong)puVar3[3] < uVar1) {
      (**(code **)*puVar3)(puVar3,uVar1);
    }
    puVar3[2] = uVar1;
    *(undefined2 *)(puVar3[1] + lVar2 * 2) = param_3;
  }
  else if ((*(char *)(lVar2 + 0x11) == '\0') || (*(char *)(lVar2 + 0x11) == 'c')) {
    if ((*(int *)(lVar2 + 8) == 4) || (*(char *)(lVar2 + 0x10) != '\0')) {
      local_38 = "invalid format specifier for char";
      std::exception::exception((exception *)local_70,&local_38);
      local_70[0] = fmt::v5::format_error::vftable;
      local_88 = 1;
      std::exception::exception((exception *)local_58,(exception *)local_70);
      local_58[0] = fmt::v5::format_error::vftable;
                    /* WARNING: Subroutine does not return */
      _CxxThrowException(local_58,(ThrowInfo *)&DAT_18005a4e8);
    }
    local_40 = 0xfffffffffffffffe;
    if (param_1[2] == 0) {
      puVar3 = (undefined8 *)*param_1;
      lVar2 = puVar3[2];
      uVar1 = lVar2 + 1;
      if ((ulonglong)puVar3[3] < uVar1) {
        (**(code **)*puVar3)(puVar3,uVar1);
      }
      puVar3[2] = uVar1;
      *(undefined2 *)(puVar3[1] + lVar2 * 2) = param_3;
    }
    else {
      local_86[0] = param_3;
      FUN_180024250(param_1,param_1[2],local_86);
    }
  }
  else {
    FUN_1800235c0(&local_80);
  }
  *param_2 = *param_1;
  return param_2;
}

