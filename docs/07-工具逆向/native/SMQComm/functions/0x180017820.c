// rea decompile_all
// name: FUN_180017820
// address: 0x180017820
// body: available
// range: 0x180017820-0x180017914 inclusive
// range: 0x180017916-0x18001792a inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x180017910 to 0x18003f88e MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x180017926 to 0x180010ed0 FUN_180010ed0 (external=false, thunk=false, hasNoReturn=false); fallthrough is excluded by Ghidra's flow model. The reason for the terminal flow is not established by this observation.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_180017820(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 uVar1;
  undefined8 *puVar2;
  undefined **local_c0 [3];
  undefined1 local_a8 [16];
  undefined8 local_98;
  undefined8 local_90;
  undefined **local_88 [3];
  undefined1 local_70 [32];
  undefined1 local_50 [32];
  undefined1 local_30 [40];
  
  if (*(longlong *)(param_1 + 8) == 0) {
    uVar1 = FUN_1800111a0(local_30,param_1 + 0x10,param_3,param_4,0xfffffffffffffffe);
    puVar2 = (undefined8 *)FUN_18001e2a0(local_50,"Cannot use size() on closed file ",uVar1);
    std::exception::exception((exception *)local_88);
    local_88[0] = spdlog::spdlog_ex::vftable;
    FUN_18001aad0(local_70,puVar2);
    if (0xf < (ulonglong)puVar2[3]) {
      operator_delete((void *)*puVar2);
    }
    puVar2[3] = 0xf;
    puVar2[2] = 0;
    *(undefined1 *)puVar2 = 0;
    std::exception::exception((exception *)local_c0,(exception *)local_88);
    local_c0[0] = spdlog::spdlog_ex::vftable;
    local_90 = 0xf;
    local_98 = 0;
    local_a8[0] = 0;
    FUN_180006350(local_a8,local_70,0,0xffffffffffffffff);
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(local_c0,(ThrowInfo *)&DAT_18005a640);
  }
  FUN_180010ed0();
  return;
}

