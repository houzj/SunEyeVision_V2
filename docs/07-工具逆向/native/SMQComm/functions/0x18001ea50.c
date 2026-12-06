// rea decompile_all
// name: FUN_18001ea50
// address: 0x18001ea50
// body: available
// range: 0x18001ea50-0x18001eb24 inclusive
// range: 0x18001eb26-0x18001eb75 inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x18001eb20 to 0x18003f88e MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

longlong * FUN_18001ea50(longlong *param_1)

{
  longlong *plVar1;
  __uint64 _Var2;
  _Locimp *p_Var3;
  longlong lVar4;
  longlong *plVar5;
  undefined1 auStack_68 [32];
  longlong *local_48;
  undefined8 local_40;
  bad_cast local_38 [24];
  _Lockit local_20 [8];
  ulonglong local_18;
  
  local_40 = 0xfffffffffffffffe;
  local_18 = DAT_18005c000 ^ (ulonglong)auStack_68;
  std::_Lockit::_Lockit(local_20,0);
  plVar1 = DAT_18005f2a0;
  local_48 = DAT_18005f2a0;
  _Var2 = std::locale::id::operator_unsigned___int64((id *)id_exref);
  lVar4 = *param_1;
  if (_Var2 < *(ulonglong *)(lVar4 + 0x18)) {
    plVar5 = *(longlong **)(*(longlong *)(lVar4 + 0x10) + _Var2 * 8);
    if (plVar5 != (longlong *)0x0) goto LAB_18001eb44;
  }
  else {
    plVar5 = (longlong *)0x0;
  }
  if (*(char *)(lVar4 + 0x24) == '\0') {
LAB_18001eae0:
    if (plVar5 != (longlong *)0x0) goto LAB_18001eb44;
  }
  else {
    p_Var3 = std::locale::_Getgloballocale();
    if (_Var2 < *(ulonglong *)(p_Var3 + 0x18)) {
      plVar5 = *(longlong **)(*(longlong *)(p_Var3 + 0x10) + _Var2 * 8);
      goto LAB_18001eae0;
    }
  }
  plVar5 = plVar1;
  if (plVar1 == (longlong *)0x0) {
    lVar4 = FUN_18001ee90(&local_48,param_1);
    plVar5 = local_48;
    if (lVar4 == -1) {
      std::bad_cast::bad_cast(local_38,"bad cast");
                    /* WARNING: Subroutine does not return */
      _CxxThrowException(local_38,(ThrowInfo *)&DAT_18005a4c8);
    }
    DAT_18005f2a0 = local_48;
    (**(code **)(*local_48 + 8))(local_48);
    Facet_Register(plVar5);
  }
LAB_18001eb44:
  std::_Lockit::~_Lockit(local_20);
  return plVar5;
}

