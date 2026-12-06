// rea decompile_all
// name: FUN_180018120
// address: 0x180018120
// body: available
// range: 0x180018120-0x1800182c1 inclusive
// range: 0x1800182c3-0x1800182ea inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x1800182bd to 0x18003f88e MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

longlong FUN_180018120(longlong param_1,undefined8 param_2,longlong param_3)

{
  _Thrd_imp_t *p_Var1;
  undefined1 auStack_118 [32];
  _Thrd_imp_t *local_f8;
  undefined8 local_f0;
  longlong local_e8;
  _Thrd_imp_t *local_e0;
  undefined **local_d8 [3];
  undefined1 local_c0 [16];
  undefined8 local_b0;
  undefined8 local_a8;
  undefined **local_a0 [3];
  undefined1 local_88 [32];
  undefined **local_68 [2];
  undefined8 local_58;
  ulonglong local_50;
  code *local_48;
  longlong local_40;
  ulonglong local_38;
  
  local_f0 = 0xfffffffffffffffe;
  local_38 = DAT_18005c000 ^ (ulonglong)auStack_118;
  local_e8 = param_1;
  FUN_18001b5e0();
  *(undefined8 *)(param_1 + 0x50) = 0;
  *(undefined8 *)(param_1 + 0x58) = 0;
  *(undefined8 *)(param_1 + 0x60) = 0;
  *(undefined8 *)(param_1 + 0x80) = 0;
  if (999 < param_3 - 1U) {
    local_50 = 0xf;
    local_58 = 0;
    local_68[0] = (undefined **)((ulonglong)local_68[0] & 0xffffffffffffff00);
    FUN_180006430(local_68,"spdlog::thread_pool(): invalid threads_n param (valid range is 1-1000)",
                  0x46);
    local_f8 = (_Thrd_imp_t *)local_68;
    std::exception::exception((exception *)local_a0);
    local_a0[0] = spdlog::spdlog_ex::vftable;
    FUN_18001aad0(local_88,local_68);
    if (0xf < local_50) {
      operator_delete(local_68[0]);
    }
    local_50 = 0xf;
    local_58 = 0;
    local_68[0] = (undefined **)((ulonglong)local_68[0] & 0xffffffffffffff00);
    std::exception::exception((exception *)local_d8,(exception *)local_a0);
    local_d8[0] = spdlog::spdlog_ex::vftable;
    local_a8 = 0xf;
    local_b0 = 0;
    local_c0[0] = 0;
    FUN_180006350(local_c0,local_88,0,0xffffffffffffffff);
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(local_d8,(ThrowInfo *)&DAT_18005a640);
  }
  for (; param_3 != 0; param_3 = param_3 + -1) {
    if (*(longlong *)(param_1 + 0x58) == *(longlong *)(param_1 + 0x60)) {
      FUN_18001ef80(param_1 + 0x50);
    }
    p_Var1 = *(_Thrd_imp_t **)(param_1 + 0x58);
    local_f8 = p_Var1;
    local_e0 = p_Var1;
    if (p_Var1 != (_Thrd_imp_t *)0x0) {
      std::_Pad::_Pad((_Pad *)local_68);
      local_68[0] = std::
                    _LaunchPad<std::_Bind<1,void,std::_Pmf_wrap<void_(__cdecl_spdlog::details::thread_pool::*)(void)___ptr64,void,spdlog::details::thread_pool>,spdlog::details::thread_pool*___ptr64>_>
                    ::vftable;
      local_48 = FUN_1800189b0;
      local_40 = param_1;
      std::_Pad::_Launch((_Pad *)local_68,p_Var1);
      std::_Pad::~_Pad((_Pad *)local_68);
    }
    *(longlong *)(param_1 + 0x58) = *(longlong *)(param_1 + 0x58) + 0x10;
  }
  return param_1;
}

