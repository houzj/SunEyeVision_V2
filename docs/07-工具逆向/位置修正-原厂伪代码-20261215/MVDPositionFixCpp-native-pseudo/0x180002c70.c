// rea decompile_all
// name: FUN_180002c70
// address: 0x180002c70
// body: available
// range: 0x180002c70-0x180002e8e inclusive
// range: 0x180002e90-0x18000302f inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x180002e8a to 0x18000402a MSVCR90.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x18000302b to 0x18000402a MSVCR90.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB MVDPositionFixCpp.pdb (GUID 41a3bc5e-2021-438b-b6a2-e00f46d087a6, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_180002c70(longlong param_1)

{
  int iVar1;
  uint uVar2;
  longlong *plVar3;
  undefined4 *puVar4;
  longlong lVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  uint uVar8;
  undefined8 *puVar9;
  byte bVar10;
  undefined8 *puVar12;
  longlong *local_res8;
  undefined1 local_res10 [8];
  undefined4 local_208;
  undefined4 local_204;
  int local_200;
  undefined1 local_1f8 [48];
  undefined4 local_1c8;
  undefined4 local_1c4;
  undefined4 local_1c0;
  undefined4 local_1bc;
  undefined4 local_1b8;
  undefined4 local_19c;
  undefined4 local_198;
  undefined4 local_194;
  undefined4 local_190;
  undefined4 local_18c;
  undefined1 local_170 [4];
  undefined1 local_16c [4];
  undefined4 local_168;
  undefined4 local_164;
  undefined4 local_160;
  undefined **local_158 [35];
  int local_40;
  undefined4 local_3c;
  undefined8 *puVar11;
  
  local_1c8 = 0;
  memset(&local_1c4,0,0x68);
  local_208 = 0;
  local_204 = 0;
  local_200 = 0;
  plVar3 = (longlong *)(**(code **)(**(longlong **)(param_1 + 8) + 0x48))();
  puVar4 = (undefined4 *)
           (**(code **)(**(longlong **)(param_1 + 8) + 0x18))(*(longlong **)(param_1 + 8),local_1f8)
  ;
  local_1c8 = *puVar4;
  lVar5 = (**(code **)(**(longlong **)(param_1 + 8) + 0x18))(*(longlong **)(param_1 + 8),local_1f8);
  local_1c4 = *(undefined4 *)(lVar5 + 4);
  lVar5 = (**(code **)(**(longlong **)(param_1 + 8) + 0x18))(*(longlong **)(param_1 + 8),local_1f8);
  local_1c0 = *(undefined4 *)(lVar5 + 8);
  lVar5 = (**(code **)(**(longlong **)(param_1 + 8) + 0x18))(*(longlong **)(param_1 + 8),local_1f8);
  local_1bc = *(undefined4 *)(lVar5 + 0xc);
  lVar5 = (**(code **)(**(longlong **)(param_1 + 8) + 0x18))(*(longlong **)(param_1 + 8),local_1f8);
  local_1b8 = *(undefined4 *)(lVar5 + 0x10);
  puVar4 = (undefined4 *)
           (**(code **)(**(longlong **)(param_1 + 8) + 0x28))(*(longlong **)(param_1 + 8),local_1f8)
  ;
  local_19c = *puVar4;
  lVar5 = (**(code **)(**(longlong **)(param_1 + 8) + 0x28))(*(longlong **)(param_1 + 8),local_1f8);
  local_198 = *(undefined4 *)(lVar5 + 4);
  lVar5 = (**(code **)(**(longlong **)(param_1 + 8) + 0x28))(*(longlong **)(param_1 + 8),local_1f8);
  local_194 = *(undefined4 *)(lVar5 + 8);
  lVar5 = (**(code **)(**(longlong **)(param_1 + 8) + 0x28))(*(longlong **)(param_1 + 8),local_1f8);
  local_190 = *(undefined4 *)(lVar5 + 0xc);
  lVar5 = (**(code **)(**(longlong **)(param_1 + 8) + 0x28))(*(longlong **)(param_1 + 8),local_1f8);
  local_18c = *(undefined4 *)(lVar5 + 0x10);
  local_160 = (**(code **)(**(longlong **)(param_1 + 8) + 0x38))();
  puVar4 = (undefined4 *)
           (**(code **)(**(longlong **)(param_1 + 8) + 8))(*(longlong **)(param_1 + 8),local_res10);
  local_168 = *puVar4;
  lVar5 = (**(code **)(**(longlong **)(param_1 + 8) + 8))(*(longlong **)(param_1 + 8),local_res10);
  puVar12 = (undefined8 *)0x0;
  local_164 = *(undefined4 *)(lVar5 + 4);
  local_res8 = (longlong *)0x0;
  local_40 = CreatePointSetInstance(&local_res8);
  if (local_40 != 0) {
    std::exception::exception((exception *)local_158);
    local_158[0] = VisionDesigner::IMVDException::vftable;
    local_3c = 3;
    FUN_180001110((longlong)local_158);
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(local_158,(ThrowInfo *)&DAT_1800060b8);
  }
  (**(code **)(*local_res8 + 200))();
  puVar11 = (undefined8 *)0x1;
  bVar10 = 1;
  if ((plVar3 != (longlong *)0x0) &&
     (iVar1 = (**(code **)(*plVar3 + 0x90))(plVar3), puVar9 = puVar12, iVar1 != 0)) {
    do {
      (**(code **)(*plVar3 + 0xa0))(plVar3,puVar9,local_170,local_16c);
      local_40 = MVD_Algorithm_Process(*(undefined8 *)(param_1 + 0x18),10,&local_1c8,&local_208);
      if (local_40 != 0) {
        std::exception::exception((exception *)local_158);
        local_158[0] = VisionDesigner::IMVDException::vftable;
        local_3c = 7;
        FUN_180001110((longlong)local_158);
                    /* WARNING: Subroutine does not return */
        _CxxThrowException(local_158,(ThrowInfo *)&DAT_1800060b8);
      }
      if (*(longlong *)(param_1 + 0x10) == 0) {
        puVar6 = operator_new(0x18);
        puVar7 = puVar12;
        if (puVar6 != (undefined8 *)0x0) {
          *puVar6 = MVDInternal::PositionFixImpl::CPositionFixResultImpl::vftable;
          puVar6[1] = 0;
          *(undefined4 *)(puVar6 + 2) = 0;
          puVar7 = puVar6;
        }
        *(undefined8 **)(param_1 + 0x10) = puVar7;
      }
      if (local_200 == 0) {
        puVar11 = puVar12;
      }
      bVar10 = (byte)puVar11;
      (**(code **)(*local_res8 + 0x98))(local_res8,local_208,local_204,0xffffffff);
      uVar8 = (int)puVar9 + 1;
      uVar2 = (**(code **)(*plVar3 + 0x90))(plVar3);
      puVar9 = (undefined8 *)(ulonglong)uVar8;
    } while (uVar8 < uVar2);
  }
  FUN_1800019d0(*(longlong *)(param_1 + 0x10),local_res8);
  DestroyPointSetInstance(local_res8);
  *(uint *)(*(longlong *)(param_1 + 0x10) + 0x10) = (uint)bVar10;
  return;
}

