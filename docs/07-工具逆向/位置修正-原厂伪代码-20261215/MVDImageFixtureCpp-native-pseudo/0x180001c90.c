// rea decompile_all
// name: FUN_180001c90
// address: 0x180001c90
// body: available
// range: 0x180001c90-0x180001f5c inclusive
// range: 0x180001f5e-0x1800021ad inclusive
// range: 0x1800021af-0x180002222 inclusive
// range: 0x180002224-0x1800022a5 inclusive
// range: 0x1800022a7-0x1800022fa inclusive
// range: 0x1800022fc-0x18000232c inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x180001f58 to 0x180004310 MSVCR90.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x1800021a9 to 0x180004310 MSVCR90.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x18000221e to 0x180004310 MSVCR90.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x1800022a1 to 0x180004310 MSVCR90.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x1800022f6 to 0x180004310 MSVCR90.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB MVDImageFixtureCpp.pdb (GUID 2dd2dd85-ec1c-4d85-a1f2-b4fe9b572f66, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180001c90(longlong param_1)

{
  longlong lVar1;
  longlong *plVar2;
  longlong *plVar3;
  undefined4 uVar4;
  undefined4 uVar5;
  undefined4 uVar6;
  int iVar7;
  int iVar8;
  undefined4 *puVar9;
  longlong lVar10;
  undefined8 uVar11;
  undefined1 auStack_2d8 [32];
  undefined8 local_2b8;
  undefined8 local_2b0;
  undefined8 local_2a8;
  undefined8 local_2a0;
  undefined8 local_298;
  undefined8 local_290;
  undefined8 local_288;
  undefined8 local_280;
  undefined8 local_278;
  undefined8 local_270;
  undefined8 local_268;
  undefined8 local_260;
  undefined8 local_258;
  undefined8 local_250;
  undefined8 local_248;
  undefined8 local_240;
  undefined8 local_238;
  undefined8 local_228;
  code *local_220;
  longlong local_218;
  undefined **local_210 [3];
  undefined1 local_1f8 [256];
  int local_f8;
  undefined4 local_f4;
  undefined4 local_e8;
  undefined4 local_e4;
  undefined4 local_e0;
  undefined4 local_dc;
  undefined4 local_d8;
  undefined4 local_bc;
  undefined4 local_b8;
  undefined4 local_b4;
  undefined4 local_b0;
  undefined4 local_ac;
  undefined8 local_90;
  undefined8 local_88;
  undefined8 local_80;
  undefined8 local_78;
  undefined8 local_70;
  undefined8 local_68;
  undefined8 local_60;
  undefined8 local_58;
  undefined4 local_50;
  char local_48 [16];
  ulonglong local_38;
  
  local_228 = 0xfffffffffffffffe;
  local_38 = DAT_180008048 ^ (ulonglong)auStack_2d8;
  lVar1 = *(longlong *)(param_1 + 0x20);
  local_220 = FUN_180001930;
  *(undefined4 *)(param_1 + 0x28) = 0;
  local_218 = lVar1;
  if ((*(longlong *)(param_1 + 8) == 0) || (*(longlong *)(param_1 + 0x18) == 0)) {
    std::exception::exception((exception *)local_210);
    local_210[0] = VisionDesigner::IMVDException::vftable;
    local_f8 = 0x80100004;
    local_f4 = 4;
    FUN_1800011b0((longlong)local_210);
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(local_210,(ThrowInfo *)&DAT_180006638);
  }
  memset(&local_e8,0,0xa0);
  local_278 = 0;
  local_270 = 0;
  local_268 = 0;
  local_260 = 0;
  local_258 = 0;
  local_250 = 0;
  local_248 = 0;
  local_240 = 0;
  local_238 = 0;
  puVar9 = (undefined4 *)
           (**(code **)(**(longlong **)(param_1 + 0x10) + 8))
                     (*(longlong **)(param_1 + 0x10),&local_2b8);
  local_e8 = *puVar9;
  lVar10 = (**(code **)(**(longlong **)(param_1 + 0x10) + 8))
                     (*(longlong **)(param_1 + 0x10),&local_2b8);
  local_e4 = *(undefined4 *)(lVar10 + 4);
  lVar10 = (**(code **)(**(longlong **)(param_1 + 0x10) + 8))
                     (*(longlong **)(param_1 + 0x10),&local_2b8);
  local_e0 = *(undefined4 *)(lVar10 + 8);
  lVar10 = (**(code **)(**(longlong **)(param_1 + 0x10) + 8))
                     (*(longlong **)(param_1 + 0x10),&local_2b8);
  local_dc = *(undefined4 *)(lVar10 + 0xc);
  lVar10 = (**(code **)(**(longlong **)(param_1 + 0x10) + 8))
                     (*(longlong **)(param_1 + 0x10),&local_2b8);
  local_d8 = *(undefined4 *)(lVar10 + 0x10);
  puVar9 = (undefined4 *)
           (**(code **)(**(longlong **)(param_1 + 0x10) + 0x18))
                     (*(longlong **)(param_1 + 0x10),&local_2b8);
  local_bc = *puVar9;
  lVar10 = (**(code **)(**(longlong **)(param_1 + 0x10) + 0x18))
                     (*(longlong **)(param_1 + 0x10),&local_2b8);
  local_b8 = *(undefined4 *)(lVar10 + 4);
  lVar10 = (**(code **)(**(longlong **)(param_1 + 0x10) + 0x18))
                     (*(longlong **)(param_1 + 0x10),&local_2b8);
  local_b4 = *(undefined4 *)(lVar10 + 8);
  lVar10 = (**(code **)(**(longlong **)(param_1 + 0x10) + 0x18))
                     (*(longlong **)(param_1 + 0x10),&local_2b8);
  local_b0 = *(undefined4 *)(lVar10 + 0xc);
  lVar10 = (**(code **)(**(longlong **)(param_1 + 0x10) + 0x18))
                     (*(longlong **)(param_1 + 0x10),&local_2b8);
  local_ac = *(undefined4 *)(lVar10 + 0x10);
  local_50 = (**(code **)(**(longlong **)(param_1 + 0x10) + 0x28))();
  FUN_1800027d0(*(longlong **)(param_1 + 8),&local_2b8);
  local_90 = local_2b8;
  local_88 = local_2b0;
  local_80 = local_2a8;
  local_78 = local_2a0;
  local_70 = local_298;
  local_68 = local_290;
  local_60 = local_288;
  local_58 = local_280;
  if (*(longlong *)(*(longlong *)(param_1 + 0x18) + 8) == 0) {
    local_f8 = CreateImageInstance();
    if (local_f8 != 0) {
      std::exception::exception((exception *)local_210);
      local_210[0] = VisionDesigner::IMVDException::vftable;
      local_f4 = 2;
      FUN_1800011b0((longlong)local_210);
                    /* WARNING: Subroutine does not return */
      _CxxThrowException(local_210,(ThrowInfo *)&DAT_180006638);
    }
    local_48[0] = '\0';
    local_48[1] = '\0';
    local_48[2] = '\0';
    local_48[3] = '\0';
    local_48[4] = '\0';
    local_48[5] = '\0';
    local_48[6] = '\0';
    local_48[7] = '\0';
    local_48[8] = '\0';
    local_48[9] = '\0';
    local_48[10] = '\0';
    local_48[0xb] = '\0';
    local_48[0xc] = '\0';
    local_48[0xd] = '\0';
    local_48[0xe] = '\0';
    local_48[0xf] = 0;
    sprintf_s(local_48,0x10,"%d",(ulonglong)*(uint *)(param_1 + 0x38));
    plVar2 = *(longlong **)(*(longlong *)(param_1 + 0x18) + 8);
    (**(code **)(*plVar2 + 0xc0))(plVar2,"ImageBuffNum",local_48);
    plVar2 = *(longlong **)(*(longlong *)(param_1 + 0x18) + 8);
    (**(code **)(*plVar2 + 0xc0))(plVar2,"ImageMemsetFlag","false");
    lVar10 = **(longlong **)(*(longlong *)(param_1 + 0x18) + 8);
    plVar2 = *(longlong **)(param_1 + 8);
    uVar4 = (**(code **)(*plVar2 + 0x20))(plVar2);
    uVar5 = (**(code **)(*plVar2 + 0x18))(plVar2);
    uVar6 = (**(code **)(*plVar2 + 0x10))(plVar2);
    (**(code **)(lVar10 + 0x48))
              (*(undefined8 *)(*(longlong *)(param_1 + 0x18) + 8),uVar6,uVar5,uVar4);
  }
  plVar2 = *(longlong **)(*(longlong *)(param_1 + 0x18) + 8);
  iVar7 = (**(code **)(**(longlong **)(param_1 + 8) + 0x10))();
  iVar8 = (**(code **)(*plVar2 + 0x10))(plVar2);
  if (iVar7 == iVar8) {
    iVar7 = (**(code **)(**(longlong **)(param_1 + 8) + 0x18))();
    iVar8 = (**(code **)(*plVar2 + 0x18))(plVar2);
    if (iVar7 == iVar8) {
      iVar7 = (**(code **)(**(longlong **)(param_1 + 8) + 0x20))();
      iVar8 = (**(code **)(*plVar2 + 0x20))(plVar2);
      if (iVar7 == iVar8) goto LAB_1800020be;
    }
  }
  lVar10 = *plVar2;
  plVar3 = *(longlong **)(param_1 + 8);
  uVar4 = (**(code **)(*plVar3 + 0x20))(plVar3);
  uVar5 = (**(code **)(*plVar3 + 0x18))(plVar3);
  uVar6 = (**(code **)(*plVar3 + 0x10))(plVar3);
  (**(code **)(lVar10 + 0x48))(plVar2,uVar6,uVar5,uVar4);
LAB_1800020be:
  FUN_1800027d0(plVar2,&local_2b8);
  local_278 = local_2b8;
  local_270 = local_2b0;
  local_268 = local_2a8;
  local_260 = local_2a0;
  local_258 = local_298;
  local_250 = local_290;
  local_248 = local_288;
  local_240 = local_280;
  uVar11 = FUN_1800032a0(*(longlong *)(param_1 + 0x30),"ImageFixture","InputImg",
                         *(longlong **)(param_1 + 8));
  local_f8 = (int)uVar11;
  if (local_f8 != 0) {
    std::exception::exception((exception *)local_210);
    local_210[0] = VisionDesigner::IMVDException::vftable;
    memset(local_1f8,0,0x100);
    memcpy_s(local_1f8,0x100,"Failed to save input image.",0x1b);
    local_f4 = 4;
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(local_210,(ThrowInfo *)&DAT_180006638);
  }
  iVar7 = MVD_Algorithm_Process(*(undefined8 *)(param_1 + 0x20),1,&local_e8,&local_278);
  uVar11 = FUN_1800032a0(*(longlong *)(param_1 + 0x30),"ImageFixture","OutputImg",
                         *(longlong **)(*(longlong *)(param_1 + 0x18) + 8));
  if ((int)uVar11 == 0) {
    if (iVar7 != 0) {
      std::exception::exception((exception *)local_210);
      local_210[0] = VisionDesigner::IMVDException::vftable;
      local_f4 = 7;
      local_f8 = iVar7;
      FUN_1800011b0((longlong)local_210);
                    /* WARNING: Subroutine does not return */
      _CxxThrowException(local_210,(ThrowInfo *)&DAT_180006638);
    }
    *(undefined4 *)(*(longlong *)(param_1 + 0x18) + 0x10) = (undefined4)local_238;
    *(undefined4 *)(param_1 + 0x28) = 1;
    FUN_180001930(lVar1);
    return;
  }
  FUN_1800010c0((exception *)local_210,4,iVar7,"Failed to save input image.");
                    /* WARNING: Subroutine does not return */
  _CxxThrowException(local_210,(ThrowInfo *)&DAT_180006638);
}

