// rea decompile_all
// name: FUN_180021b00
// address: 0x180021b00
// body: available
// range: 0x180021b00-0x180021baa inclusive
// range: 0x180021bac-0x180021c7e inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x180021ba6 to 0x18003f88e MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x000180021bac) */

longlong * FUN_180021b00(longlong *param_1,longlong *param_2,undefined8 *param_3)

{
  ulonglong uVar1;
  char cVar2;
  uint uVar3;
  undefined8 *puVar4;
  longlong lVar5;
  longlong lVar6;
  undefined1 auStack_c8 [32];
  undefined1 local_a8;
  char *local_98;
  ulonglong uStack_90;
  undefined **local_88 [3];
  undefined8 local_70;
  undefined **local_68 [4];
  char *local_48;
  ulonglong uStack_40;
  ulonglong local_38;
  
  local_70 = 0xfffffffffffffffe;
  local_38 = DAT_18005c000 ^ (ulonglong)auStack_c8;
  if (param_1[2] == 0) {
    local_98 = (char *)*param_3;
    lVar6 = param_3[1];
    puVar4 = (undefined8 *)*param_1;
    lVar5 = puVar4[2];
    uVar1 = lVar6 + lVar5;
    uStack_90 = lVar6;
    if ((ulonglong)puVar4[3] < uVar1) {
      (**(code **)*puVar4)(puVar4,uVar1);
    }
    puVar4[2] = uVar1;
    memmove((void *)(puVar4[1] + lVar5 * 2),local_98,(lVar6 * 2 >> 1) * 2);
  }
  else {
    cVar2 = *(char *)(param_1[2] + 0x11);
    if ((cVar2 != '\0') && (cVar2 != 's')) {
      local_48 = "invalid type specifier";
      std::exception::exception((exception *)local_88,&local_48);
      local_88[0] = fmt::v5::format_error::vftable;
      local_a8 = 1;
      std::exception::exception((exception *)local_68,(exception *)local_88);
      local_68[0] = fmt::v5::format_error::vftable;
                    /* WARNING: Subroutine does not return */
      _CxxThrowException(local_68,(ThrowInfo *)&DAT_18005a4e8);
    }
    local_98 = (char *)*param_3;
    uStack_40 = param_3[1];
    uVar3 = *(uint *)(param_1[2] + 0xc);
    uStack_90 = uStack_40;
    if ((-1 < (int)uVar3) && (uVar3 < uStack_40)) {
      uStack_90 = (ulonglong)uVar3;
    }
    local_48 = local_98;
    FUN_180023f50(param_1,param_1[2],&local_98);
  }
  *param_2 = *param_1;
  return param_2;
}

