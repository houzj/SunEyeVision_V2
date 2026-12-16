// rea decompile_all
// name: FUN_180003040
// address: 0x180003040
// body: available
// range: 0x180003040-0x18000327a inclusive
// range: 0x18000327c-0x18000339f inclusive
// range: 0x1800033a1-0x18000347b inclusive
// range: 0x18000347d-0x1800035b8 inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x180003276 to 0x18000402a MSVCR90.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x18000339b to 0x18000402a MSVCR90.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x180003477 to 0x18000402a MSVCR90.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x1800035b4 to 0x18000402a MSVCR90.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB MVDPositionFixCpp.pdb (GUID 41a3bc5e-2021-438b-b6a2-e00f46d087a6, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_180003040(longlong param_1)

{
  uint uVar1;
  int iVar2;
  longlong *plVar3;
  undefined4 *puVar4;
  longlong lVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  undefined8 *puVar8;
  uint uVar9;
  undefined4 local_res8 [2];
  undefined4 local_res10 [2];
  longlong *local_res18 [2];
  int local_228 [2];
  void *local_220;
  undefined8 local_218;
  undefined1 local_210 [56];
  undefined4 local_1d8;
  undefined4 local_1d4;
  undefined4 local_1d0;
  undefined4 local_1cc;
  undefined4 local_1c8;
  undefined4 local_1ac;
  undefined4 local_1a8;
  undefined4 local_1a4;
  undefined4 local_1a0;
  undefined4 local_19c;
  int local_180;
  void *local_178;
  undefined4 local_170;
  undefined4 local_16c;
  undefined4 local_168;
  undefined **local_158 [35];
  int local_40;
  undefined4 local_3c;
  
  local_1d8 = 0;
  memset(&local_1d4,0,0x74);
  local_220 = (void *)0x0;
  local_218 = 0;
  puVar8 = (undefined8 *)0x0;
  local_228[0] = 0;
  plVar3 = (longlong *)(**(code **)(**(longlong **)(param_1 + 8) + 0x48))();
  puVar4 = (undefined4 *)
           (**(code **)(**(longlong **)(param_1 + 8) + 0x18))(*(longlong **)(param_1 + 8),local_210)
  ;
  local_1d8 = *puVar4;
  lVar5 = (**(code **)(**(longlong **)(param_1 + 8) + 0x18))(*(longlong **)(param_1 + 8),local_210);
  local_1d4 = *(undefined4 *)(lVar5 + 4);
  lVar5 = (**(code **)(**(longlong **)(param_1 + 8) + 0x18))(*(longlong **)(param_1 + 8),local_210);
  local_1d0 = *(undefined4 *)(lVar5 + 8);
  lVar5 = (**(code **)(**(longlong **)(param_1 + 8) + 0x18))(*(longlong **)(param_1 + 8),local_210);
  local_1cc = *(undefined4 *)(lVar5 + 0xc);
  lVar5 = (**(code **)(**(longlong **)(param_1 + 8) + 0x18))(*(longlong **)(param_1 + 8),local_210);
  local_1c8 = *(undefined4 *)(lVar5 + 0x10);
  puVar4 = (undefined4 *)
           (**(code **)(**(longlong **)(param_1 + 8) + 0x28))(*(longlong **)(param_1 + 8),local_210)
  ;
  local_1ac = *puVar4;
  lVar5 = (**(code **)(**(longlong **)(param_1 + 8) + 0x28))(*(longlong **)(param_1 + 8),local_210);
  local_1a8 = *(undefined4 *)(lVar5 + 4);
  lVar5 = (**(code **)(**(longlong **)(param_1 + 8) + 0x28))(*(longlong **)(param_1 + 8),local_210);
  local_1a4 = *(undefined4 *)(lVar5 + 8);
  lVar5 = (**(code **)(**(longlong **)(param_1 + 8) + 0x28))(*(longlong **)(param_1 + 8),local_210);
  local_1a0 = *(undefined4 *)(lVar5 + 0xc);
  lVar5 = (**(code **)(**(longlong **)(param_1 + 8) + 0x28))(*(longlong **)(param_1 + 8),local_210);
  local_19c = *(undefined4 *)(lVar5 + 0x10);
  local_168 = (**(code **)(**(longlong **)(param_1 + 8) + 0x38))();
  puVar4 = (undefined4 *)
           (**(code **)(**(longlong **)(param_1 + 8) + 8))(*(longlong **)(param_1 + 8),local_res18);
  local_170 = *puVar4;
  lVar5 = (**(code **)(**(longlong **)(param_1 + 8) + 8))();
  local_16c = *(undefined4 *)(lVar5 + 4);
  local_180 = (**(code **)(*plVar3 + 0x90))(plVar3);
  uVar1 = (**(code **)(*plVar3 + 0x90))(plVar3);
  local_178 = malloc((ulonglong)uVar1 << 3);
  if (local_178 == (void *)0x0) {
    std::exception::exception((exception *)local_158);
    local_158[0] = VisionDesigner::IMVDException::vftable;
    local_40 = 0x80100009;
    local_3c = 4;
    FUN_180001110((longlong)local_158);
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(local_158,(ThrowInfo *)&DAT_1800060b8);
  }
  local_res8[0] = 0;
  local_res10[0] = 0;
  iVar2 = (**(code **)(*plVar3 + 0x90))(plVar3);
  puVar7 = puVar8;
  puVar6 = puVar8;
  if (iVar2 != 0) {
    do {
      (**(code **)(*plVar3 + 0xa0))(plVar3,puVar7,local_res8,local_res10);
      uVar9 = (int)puVar7 + 1;
      *(undefined4 *)((longlong)puVar6 + (longlong)local_178) = local_res8[0];
      *(undefined4 *)((longlong)puVar6 + 4 + (longlong)local_178) = local_res10[0];
      uVar1 = (**(code **)(*plVar3 + 0x90))(plVar3);
      puVar7 = (undefined8 *)(ulonglong)uVar9;
      puVar6 = puVar6 + 1;
    } while (uVar9 < uVar1);
  }
  local_228[0] = local_180;
  uVar1 = (**(code **)(*plVar3 + 0x90))(plVar3);
  local_220 = malloc((ulonglong)uVar1 << 3);
  if (local_220 == (void *)0x0) {
    std::exception::exception((exception *)local_158);
    local_158[0] = VisionDesigner::IMVDException::vftable;
    local_40 = 0x80100009;
    local_3c = 4;
    FUN_180001110((longlong)local_158);
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(local_158,(ThrowInfo *)&DAT_1800060b8);
  }
  uVar1 = (**(code **)(*plVar3 + 0x90))(plVar3);
  memset(local_220,0,(ulonglong)uVar1 << 3);
  iVar2 = MVD_Algorithm_Process(*(undefined8 *)(param_1 + 0x18),7,&local_1d8,local_228);
  if (iVar2 != 0) {
    if (local_178 != (void *)0x0) {
      free(local_178);
      local_178 = (void *)0x0;
    }
    if (local_220 != (void *)0x0) {
      free(local_220);
      local_220 = (void *)0x0;
    }
    std::exception::exception((exception *)local_158);
    local_158[0] = VisionDesigner::IMVDException::vftable;
    local_3c = 7;
    local_40 = iVar2;
    FUN_180001110((longlong)local_158);
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(local_158,(ThrowInfo *)&DAT_1800060b8);
  }
  if (*(longlong *)(param_1 + 0x10) == 0) {
    puVar6 = operator_new(0x18);
    puVar7 = puVar8;
    if (puVar6 != (undefined8 *)0x0) {
      puVar6[1] = 0;
      *(undefined4 *)(puVar6 + 2) = 0;
      *puVar6 = MVDInternal::PositionFixImpl::CPositionFixResultImpl::vftable;
      puVar7 = puVar6;
    }
    *(undefined8 **)(param_1 + 0x10) = puVar7;
  }
  local_res18[0] = (longlong *)0x0;
  local_40 = CreatePolygonInstance(local_res18);
  if (local_40 == 0) {
    puVar7 = puVar8;
    if (0 < local_228[0]) {
      do {
        (**(code **)(*local_res18[0] + 0x98))
                  (local_res18[0],*(undefined4 *)((longlong)puVar8 + (longlong)local_220),
                   *(undefined4 *)((longlong)puVar8 + 4 + (longlong)local_220),0xffffffff);
        uVar1 = (int)puVar7 + 1;
        puVar8 = puVar8 + 1;
        puVar7 = (undefined8 *)(ulonglong)uVar1;
      } while ((int)uVar1 < local_228[0]);
    }
    FUN_1800019d0(*(longlong *)(param_1 + 0x10),local_res18[0]);
    DestroyPolygonInstance(local_res18[0]);
    local_res18[0] = (longlong *)0x0;
    *(undefined4 *)(*(longlong *)(param_1 + 0x10) + 0x10) = (undefined4)local_218;
    if (local_178 != (void *)0x0) {
      free(local_178);
      local_178 = (void *)0x0;
    }
    if (local_220 != (void *)0x0) {
      free(local_220);
    }
    return;
  }
  std::exception::exception((exception *)local_158);
  local_158[0] = VisionDesigner::IMVDException::vftable;
  local_3c = 3;
  FUN_180001110((longlong)local_158);
                    /* WARNING: Subroutine does not return */
  _CxxThrowException(local_158,(ThrowInfo *)&DAT_1800060b8);
}

