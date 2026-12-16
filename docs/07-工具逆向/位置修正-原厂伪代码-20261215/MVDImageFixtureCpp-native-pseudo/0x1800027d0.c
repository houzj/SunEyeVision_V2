// rea decompile_all
// name: FUN_1800027d0
// address: 0x1800027d0
// body: available
// range: 0x1800027d0-0x180002852 inclusive
// range: 0x180002854-0x1800028c5 inclusive
// range: 0x1800028c7-0x1800029af inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x18000284e to 0x180004310 MSVCR90.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x1800028c1 to 0x180004310 MSVCR90.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB MVDImageFixtureCpp.pdb (GUID 2dd2dd85-ec1c-4d85-a1f2-b4fe9b572f66, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_1800027d0(longlong *param_1,undefined8 *param_2)

{
  undefined4 uVar1;
  int iVar2;
  undefined8 uVar3;
  longlong lVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  undefined4 *puVar7;
  int iVar8;
  longlong lVar9;
  undefined **local_128 [3];
  undefined1 local_110 [256];
  undefined4 local_10;
  undefined4 local_c;
  
  if (param_1 == (longlong *)0x0) {
    std::exception::exception((exception *)local_128);
    local_128[0] = VisionDesigner::IMVDException::vftable;
    memset(local_110,0,0x100);
    memcpy_s(local_110,0x100,"input image is null.",0x14);
    local_10 = 0x80100006;
    local_c = 4;
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(local_128,(ThrowInfo *)&DAT_180006638);
  }
  if (param_2 != (undefined8 *)0x0) {
    *param_2 = 0;
    param_2[1] = 0;
    param_2[2] = 0;
    param_2[3] = 0;
    param_2[4] = 0;
    param_2[5] = 0;
    param_2[6] = 0;
    param_2[7] = 0;
    uVar1 = (**(code **)(*param_1 + 0x10))();
    *(undefined4 *)((longlong)param_2 + 4) = uVar1;
    uVar1 = (**(code **)(*param_1 + 0x18))(param_1);
    *(undefined4 *)(param_2 + 1) = uVar1;
    iVar2 = (**(code **)(*param_1 + 0x20))(param_1);
    uVar3 = FUN_1800025b0(iVar2);
    *(int *)param_2 = (int)uVar3;
    iVar2 = (**(code **)(*param_1 + 0xd0))(param_1);
    iVar8 = 0;
    lVar9 = (longlong)iVar2;
    if (0 < iVar2) {
      puVar7 = (undefined4 *)((longlong)param_2 + 0xc);
      puVar6 = param_2 + 4;
      do {
        lVar4 = (**(code **)(*param_1 + 0x30))(param_1,iVar8);
        if (lVar4 != 0) {
          puVar5 = (undefined8 *)(**(code **)(*param_1 + 0x30))(param_1,iVar8);
          *puVar6 = *puVar5;
          lVar4 = (**(code **)(*param_1 + 0x30))(param_1,iVar8);
          *puVar7 = *(undefined4 *)(lVar4 + 0x10);
        }
        iVar8 = iVar8 + 1;
        puVar6 = puVar6 + 1;
        puVar7 = puVar7 + 1;
        lVar9 = lVar9 + -1;
      } while (lVar9 != 0);
    }
    return;
  }
  std::exception::exception((exception *)local_128);
  local_128[0] = VisionDesigner::IMVDException::vftable;
  memset(local_110,0,0x100);
  memcpy_s(local_110,0x100,"output image is null.",0x15);
  local_10 = 0x80100006;
  local_c = 4;
                    /* WARNING: Subroutine does not return */
  _CxxThrowException(local_128,(ThrowInfo *)&DAT_180006638);
}

