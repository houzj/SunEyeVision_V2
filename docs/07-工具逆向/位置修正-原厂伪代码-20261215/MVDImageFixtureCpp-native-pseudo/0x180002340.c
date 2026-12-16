// rea decompile_all
// name: FUN_180002340
// address: 0x180002340
// body: available
// range: 0x180002340-0x1800023ba inclusive
// range: 0x1800023bc-0x1800024d5 inclusive
// range: 0x1800024d7-0x1800024f4 inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x1800023b6 to 0x180004310 MSVCR90.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x1800024d1 to 0x180004310 MSVCR90.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB MVDImageFixtureCpp.pdb (GUID 2dd2dd85-ec1c-4d85-a1f2-b4fe9b572f66, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_180002340(longlong param_1)

{
  undefined4 uVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined **local_128 [35];
  int local_10;
  undefined4 local_c;
  
  puVar4 = (undefined8 *)0x0;
  *(undefined8 *)(param_1 + 8) = 0;
  *(undefined8 *)(param_1 + 0x20) = 0;
  *(undefined4 *)(param_1 + 0x28) = 0;
  local_10 = MVD_Algorithm_CreateHandle((undefined8 *)(param_1 + 0x20),2,0);
  if (local_10 != 0) {
    std::exception::exception((exception *)local_128);
    local_128[0] = VisionDesigner::IMVDException::vftable;
    local_c = 7;
    FUN_1800011b0((longlong)local_128);
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(local_128,(ThrowInfo *)&DAT_180006638);
  }
  puVar2 = operator_new(0x68);
  puVar3 = puVar4;
  if (puVar2 != (undefined8 *)0x0) {
    *puVar2 = MVDInternal::ImageFixtureImpl::CImageFixtureBasicParamImpl::vftable;
    memset(puVar2 + 1,0,0x2c);
    memset((void *)((longlong)puVar2 + 0x34),0,0x2c);
    *(undefined4 *)(puVar2 + 0xc) = 5;
    puVar3 = puVar2;
  }
  *(undefined8 **)(param_1 + 0x10) = puVar3;
  puVar2 = (undefined8 *)FUN_180003864(0x20);
  puVar3 = puVar4;
  if (puVar2 != (undefined8 *)0x0) {
    puVar2[3] = param_1;
    puVar2[1] = 0;
    *puVar2 = MVDInternal::ImageFixtureImpl::CImageFixtureResultImpl::vftable;
    *(undefined4 *)(puVar2 + 2) = 0;
    puVar3 = puVar2;
  }
  *(undefined8 **)(param_1 + 0x18) = puVar3;
  *(undefined8 *)(param_1 + 0x30) = 0;
  puVar3 = operator_new(0x118);
  if (puVar3 != (undefined8 *)0x0) {
    *(undefined1 *)(puVar3 + 1) = 0;
    *(undefined4 *)(puVar3 + 0x22) = 0x1f400000;
    *puVar3 = CMVDDebugImageSaveTool::vftable;
    *(undefined1 *)((longlong)puVar3 + 0x114) = 1;
    memset((void *)((longlong)puVar3 + 9),0,0x104);
    puVar4 = puVar3;
  }
  *(undefined8 **)(param_1 + 0x30) = puVar4;
  if (puVar4 != (undefined8 *)0x0) {
    uVar1 = GetImageBufferNodeNum();
    *(undefined4 *)(param_1 + 0x38) = uVar1;
    return;
  }
  std::exception::exception((exception *)local_128);
  local_128[0] = VisionDesigner::IMVDException::vftable;
  local_10 = 0x80100009;
  local_c = 4;
  FUN_1800011b0((longlong)local_128);
                    /* WARNING: Subroutine does not return */
  _CxxThrowException(local_128,(ThrowInfo *)&DAT_180006638);
}

