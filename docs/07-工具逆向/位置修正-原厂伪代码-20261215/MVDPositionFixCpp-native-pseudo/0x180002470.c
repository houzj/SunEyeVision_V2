// rea decompile_all
// name: FUN_180002470
// address: 0x180002470
// body: available
// range: 0x180002470-0x1800027da inclusive
// range: 0x1800027dc-0x18000286e inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x1800027d6 to 0x18000402a MSVCR90.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x18000286a to 0x18000402a MSVCR90.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB MVDPositionFixCpp.pdb (GUID 41a3bc5e-2021-438b-b6a2-e00f46d087a6, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


void FUN_180002470(longlong param_1)

{
  longlong *plVar1;
  undefined4 *puVar2;
  longlong lVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  longlong *local_res8;
  undefined4 local_res10;
  undefined4 uStackX_14;
  undefined4 local_208;
  undefined4 local_204;
  undefined4 local_200;
  undefined4 local_1fc;
  undefined4 local_1f8;
  undefined4 local_1f4;
  undefined4 local_1f0;
  undefined1 local_1e8 [48];
  undefined4 local_1b8;
  undefined4 local_1b4;
  undefined4 local_1b0;
  undefined4 local_1ac;
  undefined4 local_1a8;
  undefined4 local_18c;
  undefined4 local_188;
  undefined4 local_184;
  undefined4 local_180;
  undefined4 local_17c;
  undefined4 local_160;
  undefined4 local_15c;
  undefined4 local_158;
  undefined4 local_154;
  undefined4 local_150;
  undefined4 local_14c;
  undefined4 local_148;
  undefined4 local_144;
  undefined4 local_140;
  undefined **local_138 [35];
  int local_20;
  undefined4 local_1c;
  
  local_1b8 = 0;
  memset(&local_1b4,0,0x78);
  local_208 = 0;
  local_204 = 0;
  local_200 = 0;
  local_1fc = 0;
  local_1f8 = 0;
  local_1f4 = 0;
  local_1f0 = 0;
  plVar1 = (longlong *)(**(code **)(**(longlong **)(param_1 + 8) + 0x48))();
  puVar2 = (undefined4 *)
           (**(code **)(**(longlong **)(param_1 + 8) + 0x18))(*(longlong **)(param_1 + 8),local_1e8)
  ;
  local_1b8 = *puVar2;
  lVar3 = (**(code **)(**(longlong **)(param_1 + 8) + 0x18))(*(longlong **)(param_1 + 8),local_1e8);
  local_1b4 = *(undefined4 *)(lVar3 + 4);
  lVar3 = (**(code **)(**(longlong **)(param_1 + 8) + 0x18))(*(longlong **)(param_1 + 8),local_1e8);
  local_1b0 = *(undefined4 *)(lVar3 + 8);
  lVar3 = (**(code **)(**(longlong **)(param_1 + 8) + 0x18))(*(longlong **)(param_1 + 8),local_1e8);
  local_1ac = *(undefined4 *)(lVar3 + 0xc);
  lVar3 = (**(code **)(**(longlong **)(param_1 + 8) + 0x18))(*(longlong **)(param_1 + 8),local_1e8);
  local_1a8 = *(undefined4 *)(lVar3 + 0x10);
  puVar2 = (undefined4 *)
           (**(code **)(**(longlong **)(param_1 + 8) + 0x28))(*(longlong **)(param_1 + 8),local_1e8)
  ;
  local_18c = *puVar2;
  lVar3 = (**(code **)(**(longlong **)(param_1 + 8) + 0x28))(*(longlong **)(param_1 + 8),local_1e8);
  local_188 = *(undefined4 *)(lVar3 + 4);
  lVar3 = (**(code **)(**(longlong **)(param_1 + 8) + 0x28))(*(longlong **)(param_1 + 8),local_1e8);
  local_184 = *(undefined4 *)(lVar3 + 8);
  lVar3 = (**(code **)(**(longlong **)(param_1 + 8) + 0x28))(*(longlong **)(param_1 + 8),local_1e8);
  local_180 = *(undefined4 *)(lVar3 + 0xc);
  lVar3 = (**(code **)(**(longlong **)(param_1 + 8) + 0x28))(*(longlong **)(param_1 + 8),local_1e8);
  local_17c = *(undefined4 *)(lVar3 + 0x10);
  local_140 = (**(code **)(**(longlong **)(param_1 + 8) + 0x38))();
  puVar2 = (undefined4 *)
           (**(code **)(**(longlong **)(param_1 + 8) + 8))(*(longlong **)(param_1 + 8),&local_res8);
  local_148 = *puVar2;
  lVar3 = (**(code **)(**(longlong **)(param_1 + 8) + 8))(*(longlong **)(param_1 + 8),&local_res8);
  local_144 = *(undefined4 *)(lVar3 + 4);
  puVar2 = (undefined4 *)(**(code **)(*plVar1 + 0x90))(plVar1,&local_res8);
  local_160 = *puVar2;
  lVar3 = (**(code **)(*plVar1 + 0x90))(plVar1,&local_res8);
  local_15c = *(undefined4 *)(lVar3 + 4);
  local_158 = (**(code **)(*plVar1 + 0xa0))(plVar1);
  local_154 = (**(code **)(*plVar1 + 0xb0))(plVar1);
  local_150 = (**(code **)(*plVar1 + 0xc0))(plVar1);
  local_14c = (**(code **)(*plVar1 + 0xd0))(plVar1);
  local_20 = MVD_Algorithm_Process(*(undefined8 *)(param_1 + 0x18),6,&local_1b8,&local_208);
  if (local_20 != 0) {
    std::exception::exception((exception *)local_138);
    local_138[0] = VisionDesigner::IMVDException::vftable;
    local_1c = 7;
    FUN_180001110((longlong)local_138);
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(local_138,(ThrowInfo *)&DAT_1800060b8);
  }
  puVar5 = (undefined8 *)0x0;
  if (*(longlong *)(param_1 + 0x10) == 0) {
    puVar4 = operator_new(0x18);
    if (puVar4 != (undefined8 *)0x0) {
      puVar4[1] = 0;
      *(undefined4 *)(puVar4 + 2) = 0;
      *puVar4 = MVDInternal::PositionFixImpl::CPositionFixResultImpl::vftable;
      puVar5 = puVar4;
    }
    *(undefined8 **)(param_1 + 0x10) = puVar5;
  }
  local_res8 = (longlong *)0x0;
  local_res10 = local_208;
  uStackX_14 = local_204;
  local_20 = CreateAnnularSectorInstance
                       (&local_res8,CONCAT44(local_204,local_208),local_200,local_1fc,local_1f8,
                        local_1f4);
  if (local_20 == 0) {
    FUN_1800019d0(*(longlong *)(param_1 + 0x10),local_res8);
    DestroyAnnularSectorInstance(local_res8);
    *(undefined4 *)(*(longlong *)(param_1 + 0x10) + 0x10) = local_1f0;
    return;
  }
  std::exception::exception((exception *)local_138);
  local_138[0] = VisionDesigner::IMVDException::vftable;
  local_1c = 3;
  FUN_180001110((longlong)local_138);
                    /* WARNING: Subroutine does not return */
  _CxxThrowException(local_138,(ThrowInfo *)&DAT_1800060b8);
}

