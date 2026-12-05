
void FUN_18009a650(longlong param_1,int param_2)

{
  int *piVar1;
  longlong *plVar2;
  code *pcVar3;
  int iVar4;
  longlong lVar5;
  undefined8 uVar6;
  longlong lVar7;
  longlong *plVar8;
  int local_res10 [2];
  longlong *local_res18;
  longlong *local_res20;
  int **ppiVar9;
  int *local_68;
  longlong local_60;
  undefined8 local_58;
  longlong *local_50 [2];
  undefined1 local_40 [8];
  longlong *local_38;
  undefined1 local_30 [8];
  longlong *local_28;
  
  local_58 = 0xfffffffffffffffe;
  if (((param_2 - 24000U < 2000) || (param_2 - 13000U < 1000)) || (param_2 - 31000U < 3000)) {
    local_60 = param_1 + 8;
    local_res10[0] = param_2;
    iVar4 = _Mtx_lock();
    if (iVar4 != 0) {
      std::_Throw_C_error(iVar4);
    }
    plVar8 = (longlong *)(param_1 + 0x18);
    plVar2 = (longlong *)*plVar8;
    FUN_18009ac40(plVar8,&local_res20,local_res10);
    if (local_res20 == plVar2) {
      FUN_18009ac40(plVar8,&local_res18,local_res10);
      if (local_res18 == plVar2) {
        local_68 = local_res10;
        lVar7 = *plVar2;
        ppiVar9 = &local_68;
        lVar5 = FUN_18009b420(local_68,lVar7,*(undefined8 *)(lVar7 + 8));
        if (*(longlong *)(param_1 + 0x20) == 0x3fffffffffffffe) {
          std::_Xlength_error("list<T> too long");
          pcVar3 = (code *)swi(3);
          (*pcVar3)();
          return;
        }
        *(longlong *)(param_1 + 0x20) = *(longlong *)(param_1 + 0x20) + 1;
        *(longlong *)(lVar7 + 8) = lVar5;
        **(longlong **)(lVar5 + 8) = lVar5;
        FUN_18009b130(plVar8,local_50,*(longlong *)*plVar8 + 0x10,*(longlong *)*plVar8,ppiVar9);
        local_res18 = local_50[0];
      }
      plVar2 = local_res18;
      *(undefined2 *)(local_res18 + 3) = 0;
      uVar6 = FUN_18009afa0(local_40);
      FUN_18001d870(plVar2 + 4,uVar6);
      if (local_38 != (longlong *)0x0) {
        LOCK();
        plVar8 = local_38 + 1;
        *(int *)plVar8 = (int)*plVar8 + -1;
        UNLOCK();
        if ((int)*plVar8 == 0) {
          (**(code **)*local_38)(local_38);
          LOCK();
          piVar1 = (int *)((longlong)local_38 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*local_38 + 8))(local_38);
          }
        }
      }
      uVar6 = FUN_18009b050(local_30);
      plVar2 = plVar2 + 6;
      FUN_18001d870(plVar2,uVar6);
      if (local_28 != (longlong *)0x0) {
        LOCK();
        plVar8 = local_28 + 1;
        *(int *)plVar8 = (int)*plVar8 + -1;
        UNLOCK();
        if ((int)*plVar8 == 0) {
          (**(code **)*local_28)(local_28);
          LOCK();
          piVar1 = (int *)((longlong)local_28 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*local_28 + 8))(local_28);
          }
        }
      }
      iVar4 = local_res10[0];
      lVar7 = FUN_180007490(*plVar2);
      *(uint *)(lVar7 + 0x10) = *(uint *)(lVar7 + 0x10) | 1;
      *(int *)(lVar7 + 0x28) = iVar4;
    }
    iVar4 = _Mtx_unlock(local_60);
    if (iVar4 != 0) {
      std::_Throw_C_error(iVar4);
    }
  }
  return;
}

