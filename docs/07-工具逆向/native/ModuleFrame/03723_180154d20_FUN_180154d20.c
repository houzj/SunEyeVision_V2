
undefined8 FUN_180154d20(longlong param_1,undefined8 param_2,undefined8 param_3,undefined1 *param_4)

{
  int *piVar1;
  longlong *plVar2;
  int iVar3;
  longlong *plVar4;
  longlong lVar5;
  longlong lVar6;
  undefined8 uVar7;
  undefined8 *puVar8;
  longlong *plVar9;
  undefined8 local_res10;
  undefined8 local_res18;
  undefined1 *local_res20;
  undefined8 uStack0000000000000028;
  undefined4 local_b8;
  undefined4 local_b4;
  undefined4 local_b0;
  undefined4 local_ac;
  undefined8 local_a8;
  undefined8 local_a0;
  undefined8 local_98 [2];
  longlong *local_88;
  undefined1 local_80 [8];
  longlong *local_78;
  undefined8 local_70;
  undefined1 local_68 [8];
  longlong *local_60;
  undefined1 local_58 [8];
  longlong *local_50;
  undefined1 local_48 [24];
  undefined8 *local_30;
  
  local_70 = 0xfffffffffffffffe;
  local_a0 = 10;
  local_98[0] = 0x1400000;
  local_a8 = 0x800;
  uStack0000000000000028 = 1;
  local_res10 = param_2;
  local_res18 = param_3;
  local_res20 = param_4;
  uVar7 = FUN_180151a00(local_58,&local_res18,local_98,&local_a0);
  FUN_18001d870(param_1 + 0x18,uVar7);
  if (local_50 != (longlong *)0x0) {
    LOCK();
    plVar4 = local_50 + 1;
    *(int *)plVar4 = (int)*plVar4 + -1;
    UNLOCK();
    if ((int)*plVar4 == 0) {
      (**(code **)*local_50)(local_50);
      LOCK();
      piVar1 = (int *)((longlong)local_50 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*local_50 + 8))(local_50);
      }
    }
  }
  if (*(longlong *)(param_1 + 0x18) == 0) {
    local_ac = 0xe0000203;
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(&local_ac,(ThrowInfo *)&DAT_1802a04f8);
  }
  uVar7 = FUN_180152ae0(local_80,&local_a8,&stack0x00000028);
  FUN_18001d870(param_1 + 0x28,uVar7);
  if (local_78 != (longlong *)0x0) {
    LOCK();
    plVar4 = local_78 + 1;
    lVar5 = *plVar4;
    *(int *)plVar4 = (int)*plVar4 + -1;
    UNLOCK();
    if ((int)lVar5 == 1) {
      (**(code **)*local_78)(local_78);
      LOCK();
      piVar1 = (int *)((longlong)local_78 + 0xc);
      iVar3 = *piVar1;
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (iVar3 == 1) {
        (**(code **)(*local_78 + 8))(local_78);
      }
    }
  }
  if (*(longlong *)(param_1 + 0x28) != 0) {
    local_res20 = local_48;
    local_30 = (undefined8 *)0x0;
    puVar8 = operator_new(0x20);
    if (puVar8 == (undefined8 *)0x0) {
                    /* WARNING: Subroutine does not return */
      std::_Xbad_alloc();
    }
    *puVar8 = std::
              _Func_impl<std::_Callable_obj<std::_Bind<1,void,std::_Pmf_wrap<void_(__cdecl_CspdlogApi::*)(void)___ptr64,void,CspdlogApi>,CspdlogApi*___ptr64_const>,0>,std::allocator<std::_Func_class<void>_>,void>
              ::vftable;
    puVar8[1] = &LAB_180152ce0;
    puVar8[2] = param_1;
    local_30 = puVar8;
    FUN_180152ba0(*(undefined8 *)(param_1 + 0x28),local_48);
    local_res20 = (undefined1 *)CONCAT44(local_res20._4_4_,1);
    plVar9 = (longlong *)
             FUN_180154c40(local_68,&local_res10,param_1 + 0x18,param_1 + 0x28,&local_res20);
    lVar5 = *plVar9;
    plVar4 = (longlong *)plVar9[1];
    *plVar9 = 0;
    plVar9[1] = 0;
    if (local_60 != (longlong *)0x0) {
      LOCK();
      plVar9 = local_60 + 1;
      lVar6 = *plVar9;
      *(int *)plVar9 = (int)*plVar9 + -1;
      UNLOCK();
      if ((int)lVar6 == 1) {
        (**(code **)*local_60)(local_60);
        LOCK();
        piVar1 = (int *)((longlong)local_60 + 0xc);
        iVar3 = *piVar1;
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (iVar3 == 1) {
          (**(code **)(*local_60 + 8))(local_60);
        }
      }
    }
    if (lVar5 != 0) {
      if (plVar4 != (longlong *)0x0) {
        LOCK();
        *(int *)(plVar4 + 1) = (int)plVar4[1] + 1;
        UNLOCK();
      }
      plVar9 = *(longlong **)(param_1 + 0x10);
      *(longlong **)(param_1 + 0x10) = plVar4;
      *(longlong *)(param_1 + 8) = lVar5;
      local_88 = plVar9;
      if (plVar9 != (longlong *)0x0) {
        LOCK();
        plVar2 = plVar9 + 1;
        lVar5 = *plVar2;
        *(int *)plVar2 = (int)*plVar2 + -1;
        UNLOCK();
        if ((int)lVar5 == 1) {
          (**(code **)*plVar9)(plVar9);
          LOCK();
          piVar1 = (int *)((longlong)plVar9 + 0xc);
          iVar3 = *piVar1;
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (iVar3 == 1) {
            (**(code **)(*local_88 + 8))();
          }
        }
      }
      if (*(longlong *)(param_1 + 8) != 0) {
        if (plVar4 != (longlong *)0x0) {
          LOCK();
          plVar9 = plVar4 + 1;
          lVar5 = *plVar9;
          *(int *)plVar9 = (int)*plVar9 + -1;
          UNLOCK();
          if ((int)lVar5 == 1) {
            (**(code **)*plVar4)(plVar4);
            LOCK();
            piVar1 = (int *)((longlong)plVar4 + 0xc);
            iVar3 = *piVar1;
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (iVar3 == 1) {
              (**(code **)(*plVar4 + 8))();
            }
          }
        }
        return 0;
      }
      local_b4 = 0xe0000203;
                    /* WARNING: Subroutine does not return */
      _CxxThrowException(&local_b4,(ThrowInfo *)&DAT_1802a04f8);
    }
    local_b8 = 0xe0000203;
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(&local_b8,(ThrowInfo *)&DAT_1802a04f8);
  }
  local_b0 = 0xe0000203;
                    /* WARNING: Subroutine does not return */
  _CxxThrowException(&local_b0,(ThrowInfo *)&DAT_1802a04f8);
}

