// rea decompile_all
// name: FUN_1800195d0
// address: 0x1800195d0
// body: available
// range: 0x1800195d0-0x1800198ab inclusive
// range: 0x1800198ad-0x1800198e8 inclusive
// range: 0x1800198ee-0x18001990c inclusive
// non_contiguous: true
// provider: Ghidra 12.1.4 (ghidra)
// analysis_profile: 64922283ade10fadf28df5d1689f74f28ec027c5180b774a9d26635c0e69c554
// limitations: The session serves operations only after Ghidra reports default auto-analysis complete; incomplete analysis does not expose partial results.; The imported Program and temporary project are ephemeral and deleted on close. Annotation operations edit session database metadata; original executable bytes are never written.; Cancelling an active Ghidra request terminates its ephemeral database and discards session annotations. The selected target remains open; the next provider query imports the original artifact again.; Default-space addresses use lowercase 0x-prefixed hexadecimal; other address spaces use <percent-encoded-space>:0x<hex>.; Ghidra Listing reports a terminal call at 0x180019695 to 0x18003f88e MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x18001970c to 0x18003f88e MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x180019733 to EXTERNAL:0x49 MSVCP120.DLL::std::_Xbad_alloc (external=true, thunk=false, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x180019822 to 0x18003f88e MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Ghidra Listing reports a terminal call at 0x1800198a7 to 0x18003f88e MSVCR120.DLL::_CxxThrowException (external=false, thunk=true, hasNoReturn=true); fallthrough is excluded by Ghidra's flow model. This records Ghidra's FunctionManager flag, not an independent verification that the callee cannot return.; Windows Ghidra P0 accepts native x86, x86-64, ARMNT (Thumb-2) and ARM64 PE applications and DLLs, and explicitly selected raw 6502 images; managed, hostile, sensitive, and mutable-path targets are unsupported.; The Windows bridge uses authenticated IPv4 loopback because Node path-based IPC does not expose Java AF_UNIX sockets; the endpoint file contains no bearer token.; Windows sessions require the matching packaged Windows x64 native addon, local NTFS targets and runtimes, and Windows 10 or later. Native handles enforce path admission, private DACLs, and Job Object ownership automatically.; The Ghidra Program references PDB SMQComm.pdb (GUID 18c07ab4-b144-49e2-b05e-3060cbc643a7, age (hex) 1, signature unknown, version RSDS); Ghidra reports load state unknown. Original names and types may be missing; an empty name search does not prove a procedure is absent. Use list_procedures and address-based analysis to inspect recovered functions. REA does not admit a caller-selected PDB companion.; Pseudocode is Ghidra decompiler output, not original source and not text-equivalent to Hopper output.; External functions and functions without an analyzable body return null; other decompiler failures remain explicit.
// pseudocode: provider-specific; not original source


/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1800195d0(longlong param_1,undefined8 param_2,undefined8 param_3)

{
  int *piVar1;
  longlong *plVar2;
  int iVar3;
  longlong lVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  longlong *plVar7;
  undefined1 auStack_138 [32];
  undefined1 **local_118;
  undefined4 local_108;
  undefined4 local_104;
  undefined4 local_100;
  undefined4 local_fc;
  undefined1 *local_f8;
  undefined8 local_f0;
  undefined8 local_e8 [2];
  longlong *local_d8;
  undefined8 local_d0;
  undefined1 local_c8 [24];
  undefined8 *local_b0;
  undefined1 local_a8 [8];
  longlong *local_a0;
  undefined1 local_98 [8];
  longlong *local_90;
  undefined1 local_88 [8];
  longlong *local_80;
  undefined8 local_78;
  undefined8 local_70;
  longlong local_68;
  longlong *local_60;
  undefined8 local_58 [2];
  undefined8 local_48 [2];
  ulonglong local_38;
  
  local_d0 = 0xfffffffffffffffe;
  local_38 = DAT_18005c000 ^ (ulonglong)auStack_138;
  local_58[0] = 10;
  local_48[0] = 0x1400000;
  local_e8[0] = 0x800;
  local_f0 = 1;
  local_78 = param_3;
  local_70 = param_2;
  uVar5 = FUN_18001e7b0(local_a8,&local_78,local_48,local_58);
  FUN_180005bc0(param_1 + 0x18,uVar5);
  if (local_a0 != (longlong *)0x0) {
    LOCK();
    plVar7 = local_a0 + 1;
    *(int *)plVar7 = (int)*plVar7 + -1;
    UNLOCK();
    if ((int)*plVar7 == 0) {
      (**(code **)*local_a0)(local_a0);
      LOCK();
      piVar1 = (int *)((longlong)local_a0 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*local_a0 + 8))(local_a0);
      }
    }
  }
  if (*(longlong *)(param_1 + 0x18) == 0) {
    local_104 = 0xe0000203;
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(&local_104,(ThrowInfo *)&DAT_18005a6e8);
  }
  uVar5 = FUN_18001e8c0(local_88,local_e8,&local_f0);
  FUN_180005bc0(param_1 + 0x28,uVar5);
  if (local_80 != (longlong *)0x0) {
    LOCK();
    plVar7 = local_80 + 1;
    lVar4 = *plVar7;
    *(int *)plVar7 = (int)*plVar7 + -1;
    UNLOCK();
    if ((int)lVar4 == 1) {
      (**(code **)*local_80)(local_80);
      LOCK();
      piVar1 = (int *)((longlong)local_80 + 0xc);
      iVar3 = *piVar1;
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (iVar3 == 1) {
        (**(code **)(*local_80 + 8))(local_80);
      }
    }
  }
  if (*(longlong *)(param_1 + 0x28) != 0) {
    local_f8 = local_c8;
    local_b0 = (undefined8 *)0x0;
    puVar6 = operator_new(0x20);
    if (puVar6 == (undefined8 *)0x0) {
                    /* WARNING: Subroutine does not return */
      std::_Xbad_alloc();
    }
    *puVar6 = std::
              _Func_impl<std::_Callable_obj<std::_Bind<1,void,std::_Pmf_wrap<void_(__cdecl_CspdlogApi::*)(void)___ptr64,void,CspdlogApi>,CspdlogApi*___ptr64_const>,0>,std::allocator<std::_Func_class<void>_>,void>
              ::vftable;
    puVar6[1] = &LAB_180019a90;
    puVar6[2] = param_1;
    local_b0 = puVar6;
    FUN_180018c10(*(undefined8 *)(param_1 + 0x28),local_c8);
    local_68 = 0;
    local_60 = (longlong *)0x0;
    local_f8 = (undefined1 *)CONCAT44(local_f8._4_4_,1);
    local_118 = &local_f8;
    plVar7 = (longlong *)FUN_18001e970(local_98,&local_70,param_1 + 0x18,param_1 + 0x28);
    local_68 = *plVar7;
    local_60 = (longlong *)plVar7[1];
    *plVar7 = 0;
    plVar7[1] = 0;
    if (local_90 != (longlong *)0x0) {
      LOCK();
      plVar7 = local_90 + 1;
      lVar4 = *plVar7;
      *(int *)plVar7 = (int)*plVar7 + -1;
      UNLOCK();
      if ((int)lVar4 == 1) {
        (**(code **)*local_90)(local_90);
        LOCK();
        piVar1 = (int *)((longlong)local_90 + 0xc);
        iVar3 = *piVar1;
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (iVar3 == 1) {
          (**(code **)(*local_90 + 8))(local_90);
        }
      }
    }
    if (local_68 != 0) {
      if (local_60 != (longlong *)0x0) {
        LOCK();
        *(int *)(local_60 + 1) = (int)local_60[1] + 1;
        UNLOCK();
      }
      plVar7 = *(longlong **)(param_1 + 0x10);
      *(longlong **)(param_1 + 0x10) = local_60;
      *(longlong *)(param_1 + 8) = local_68;
      local_d8 = plVar7;
      if (plVar7 != (longlong *)0x0) {
        LOCK();
        plVar2 = plVar7 + 1;
        lVar4 = *plVar2;
        *(int *)plVar2 = (int)*plVar2 + -1;
        UNLOCK();
        if ((int)lVar4 == 1) {
          (**(code **)*plVar7)(plVar7);
          LOCK();
          piVar1 = (int *)((longlong)plVar7 + 0xc);
          iVar3 = *piVar1;
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (iVar3 == 1) {
            (**(code **)(*local_d8 + 8))();
          }
        }
      }
      plVar7 = local_60;
      if (*(longlong *)(param_1 + 8) != 0) {
        if (local_60 != (longlong *)0x0) {
          LOCK();
          plVar2 = local_60 + 1;
          lVar4 = *plVar2;
          *(int *)plVar2 = (int)*plVar2 + -1;
          UNLOCK();
          if ((int)lVar4 == 1) {
            (**(code **)*local_60)(local_60);
            LOCK();
            piVar1 = (int *)((longlong)plVar7 + 0xc);
            iVar3 = *piVar1;
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (iVar3 == 1) {
              (**(code **)(*local_60 + 8))();
            }
          }
        }
        return 0;
      }
      local_100 = 0xe0000203;
                    /* WARNING: Subroutine does not return */
      _CxxThrowException(&local_100,(ThrowInfo *)&DAT_18005a6e8);
    }
    local_fc = 0xe0000203;
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(&local_fc,(ThrowInfo *)&DAT_18005a6e8);
  }
  local_108 = 0xe0000203;
                    /* WARNING: Subroutine does not return */
  _CxxThrowException(&local_108,(ThrowInfo *)&DAT_18005a6e8);
}

