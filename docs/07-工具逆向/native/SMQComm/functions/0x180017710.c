// rea decompile_all
// name: FUN_180017710
// address: 0x180017710
// body: available
// range: 0x180017710-0x1800177fe inclusive
// range: 0x180017800-0x18001781b inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x1800177fa to 0x18003f88e MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x180017817 to 0x180017550 FUN_180017550 (external=false, thunk=false, hasNoReturn=false); fallthrough is excluded by Ghidra's flow model. The reason for the terminal flow is not established by this observation.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_180017710(longlong param_1)

{
  undefined1 local_a8;
  undefined7 uStack_a7;
  undefined8 local_98;
  ulonglong local_90;
  undefined **local_88 [3];
  undefined1 local_70 [16];
  undefined8 local_60;
  undefined8 local_58;
  undefined8 local_50;
  undefined **local_48 [3];
  undefined1 local_30 [40];
  
  local_50 = 0xfffffffffffffffe;
  if (*(longlong *)(param_1 + 0x20) == 0) {
    local_90 = 0xf;
    local_98 = 0;
    local_a8 = 0;
    FUN_180006430(&local_a8,"Failed re opening file - was not opened before",0x2e);
    std::exception::exception((exception *)local_48);
    local_48[0] = spdlog::spdlog_ex::vftable;
    FUN_18001aad0(local_30,&local_a8);
    if (0xf < local_90) {
      operator_delete((void *)CONCAT71(uStack_a7,local_a8));
    }
    local_90 = 0xf;
    local_98 = 0;
    local_a8 = 0;
    std::exception::exception((exception *)local_88,(exception *)local_48);
    local_88[0] = spdlog::spdlog_ex::vftable;
    local_58 = 0xf;
    local_60 = 0;
    local_70[0] = 0;
    FUN_180006350(local_70,local_30,0,0xffffffffffffffff);
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(local_88,(ThrowInfo *)&DAT_18005a640);
  }
  FUN_180017550(param_1,param_1 + 0x10,1);
  return;
}

