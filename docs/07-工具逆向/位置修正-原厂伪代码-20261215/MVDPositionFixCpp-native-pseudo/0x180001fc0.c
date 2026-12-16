// rea decompile_all
// name: FUN_180001fc0
// address: 0x180001fc0
// body: available
// range: 0x180001fc0-0x18000208e inclusive
// range: 0x180002090-0x1800020a0 inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x18000208a to 0x18000402a MSVCR90.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB MVDPositionFixCpp.pdb (GUID 41a3bc5e-2021-438b-b6a2-e00f46d087a6, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_180001fc0(longlong param_1)

{
  undefined8 *puVar1;
  undefined **local_128 [35];
  int local_10;
  undefined4 local_c;
  
  puVar1 = operator_new(0x78);
  if (puVar1 == (undefined8 *)0x0) {
    puVar1 = (undefined8 *)0x0;
  }
  else {
    *puVar1 = MVDInternal::PositionFixImpl::CPositionFixBasicParamImpl::vftable;
    memset(puVar1 + 3,0,0x2c);
    memset((void *)((longlong)puVar1 + 0x44),0,0x2c);
    puVar1[1] = 0;
    *(undefined4 *)(puVar1 + 0xe) = 5;
    *(undefined4 *)(puVar1 + 2) = 0;
    *(undefined4 *)((longlong)puVar1 + 0x14) = 0;
  }
  *(undefined8 **)(param_1 + 8) = puVar1;
  *(undefined8 *)(param_1 + 0x10) = 0;
  *(undefined4 *)(param_1 + 0x20) = 0;
  *(undefined8 *)(param_1 + 0x18) = 0;
  local_10 = MVD_Algorithm_CreateHandle((undefined8 *)(param_1 + 0x18),1);
  if (local_10 != 0) {
    std::exception::exception((exception *)local_128);
    local_128[0] = VisionDesigner::IMVDException::vftable;
    local_c = 7;
    FUN_180001110((longlong)local_128);
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(local_128,(ThrowInfo *)&DAT_1800060b8);
  }
  return;
}

