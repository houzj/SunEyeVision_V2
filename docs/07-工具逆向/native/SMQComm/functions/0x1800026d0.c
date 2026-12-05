// rea decompile_all
// name: FUN_1800026d0
// address: 0x1800026d0
// body: available
// range: 0x1800026d0-0x180002710 inclusive
// range: 0x180002712-0x180002831 inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x18000270b to EXTERNAL:0x45 MSVCP120.DLL::std::_Xbad_function_call (external=true, thunk=false, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1800026d0(longlong param_1,undefined8 *param_2)

{
  FILE *pFVar1;
  longlong lVar2;
  undefined1 auStack_f8 [32];
  undefined1 local_d8 [40];
  undefined8 uStack_b0;
  undefined8 local_a8;
  undefined1 *puStack_a0;
  undefined8 local_98;
  undefined8 uStack_90;
  tm local_88;
  char local_58 [64];
  ulonglong local_18;
  
  local_18 = DAT_18005c000 ^ (ulonglong)auStack_f8;
  if (*(longlong *)(param_1 + 0x60) == 0) {
    local_98 = (char *)_time64((__time64_t *)0x0);
    _localtime64_s((tm *)local_d8,&local_98);
    local_88.tm_isdst = local_d8._32_4_;
    strftime(local_58,0x40,"%Y-%m-%d %H:%M:%S",&local_88);
    pFVar1 = __iob_func();
    local_d8._0_8_ = local_58;
    local_d8._8_4_ = (int)uStack_90;
    local_d8._12_4_ = uStack_90._4_4_;
    if (*(ulonglong *)(param_1 + 0x20) < 0x10) {
      lVar2 = param_1 + 8;
    }
    else {
      lVar2 = *(longlong *)(param_1 + 8);
    }
    local_98._0_4_ = (int)lVar2;
    local_98._4_4_ = (int)((ulonglong)lVar2 >> 0x20);
    uStack_90._0_4_ = (int)*(undefined8 *)(param_1 + 0x18);
    uStack_90._4_4_ = (int)((ulonglong)*(undefined8 *)(param_1 + 0x18) >> 0x20);
    local_d8._32_8_ = param_2;
    if (0xf < (ulonglong)param_2[3]) {
      local_d8._32_8_ = (undefined8 *)*param_2;
    }
    uStack_b0 = param_2[2];
    local_d8._16_4_ = (int)local_98;
    local_d8._20_4_ = local_98._4_4_;
    local_d8._24_4_ = (int)uStack_90;
    local_d8._28_4_ = uStack_90._4_4_;
    puStack_a0 = local_d8;
    local_a8 = DAT_18005d2e0;
    local_98 = "[*** LOG ERROR ***] [{}] [{}] {}\n";
    uStack_90 = 0x21;
    FUN_180002450(pFVar1 + 2,&local_98,&local_a8);
  }
  else {
    if (*(longlong **)(param_1 + 0x60) == (longlong *)0x0) {
                    /* WARNING: Subroutine does not return */
      std::_Xbad_function_call();
    }
    (**(code **)(**(longlong **)(param_1 + 0x60) + 0x10))();
  }
  return;
}

