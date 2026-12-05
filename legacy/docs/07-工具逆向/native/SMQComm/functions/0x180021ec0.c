// rea decompile_all
// name: FUN_180021ec0
// address: 0x180021ec0
// body: available
// range: 0x180021ec0-0x180021f50 inclusive
// range: 0x180021f52-0x180022009 inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x180021f4c to 0x18003f88e MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x000180021f52) */

void FUN_180021ec0(longlong *param_1,short *param_2)

{
  ulonglong uVar1;
  uint uVar2;
  longlong lVar3;
  undefined8 *puVar4;
  ulonglong uVar5;
  undefined1 auStack_98 [32];
  undefined1 local_78;
  short *local_70;
  ulonglong local_68;
  undefined **local_60 [3];
  undefined8 local_48;
  undefined **local_40 [3];
  char *local_28;
  ulonglong local_20;
  
  local_48 = 0xfffffffffffffffe;
  local_20 = DAT_18005c000 ^ (ulonglong)auStack_98;
  if (param_2 != (short *)0x0) {
    local_48 = 0xfffffffffffffffe;
    if (*param_2 == 0) {
      uVar5 = 0;
    }
    else {
      uVar5 = 0xffffffffffffffff;
      do {
        uVar5 = uVar5 + 1;
      } while (param_2[uVar5] != 0);
    }
    lVar3 = param_1[2];
    if (lVar3 == 0) {
      puVar4 = (undefined8 *)*param_1;
      lVar3 = puVar4[2];
      uVar1 = lVar3 + uVar5;
      if ((ulonglong)puVar4[3] < uVar1) {
        (**(code **)*puVar4)(puVar4,uVar1);
      }
      puVar4[2] = uVar1;
      memmove((void *)(puVar4[1] + lVar3 * 2),param_2,((longlong)(uVar5 * 2) >> 1) * 2);
    }
    else {
      uVar2 = *(uint *)(lVar3 + 0xc);
      local_68 = uVar5;
      if ((-1 < (int)uVar2) && (uVar2 < uVar5)) {
        local_68 = (ulonglong)uVar2;
      }
      local_70 = param_2;
      FUN_180023f50(param_1,lVar3,&local_70);
    }
    return;
  }
  local_28 = "string pointer is null";
  std::exception::exception((exception *)local_60,&local_28);
  local_60[0] = fmt::v5::format_error::vftable;
  local_78 = 1;
  std::exception::exception((exception *)local_40,(exception *)local_60);
  local_40[0] = fmt::v5::format_error::vftable;
                    /* WARNING: Subroutine does not return */
  _CxxThrowException(local_40,(ThrowInfo *)&DAT_18005a4e8);
}

