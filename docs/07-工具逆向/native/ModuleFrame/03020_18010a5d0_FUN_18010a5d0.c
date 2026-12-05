
int FUN_18010a5d0(undefined8 param_1,undefined4 *param_2,int param_3)

{
  int *piVar1;
  longlong *plVar2;
  undefined1 auVar3 [16];
  longlong lVar4;
  __uint64 _Var5;
  void *_Dst;
  undefined8 uVar6;
  longlong *plVar7;
  undefined4 *puVar8;
  int iVar9;
  undefined1 local_res18;
  longlong local_d8;
  longlong *local_d0;
  longlong local_c8;
  longlong *local_c0;
  undefined8 local_b8;
  longlong *plStack_b0;
  undefined1 *local_a8;
  undefined1 local_a0 [24];
  longlong *local_88;
  undefined8 local_80;
  longlong *local_78;
  undefined1 local_70 [32];
  undefined1 local_50 [24];
  longlong *local_38;
  
  local_80 = 0xfffffffffffffffe;
  puVar8 = param_2;
  iVar9 = 0;
  if (0 < param_3) {
    do {
      FUN_180108f30(param_1,&local_d8,*puVar8);
      plVar7 = local_d0;
      if (local_d8 == 0) {
        if (local_d0 != (longlong *)0x0) {
          LOCK();
          plVar2 = local_d0 + 1;
          *(int *)plVar2 = (int)*plVar2 + -1;
          UNLOCK();
          if ((int)*plVar2 == 0) {
            (**(code **)*local_d0)(local_d0);
            LOCK();
            piVar1 = (int *)((longlong)plVar7 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*local_d0 + 8))();
            }
          }
        }
        return -0x1ffffcea;
      }
      if (local_d0 != (longlong *)0x0) {
        LOCK();
        plVar2 = local_d0 + 1;
        *(int *)plVar2 = (int)*plVar2 + -1;
        UNLOCK();
        if ((int)*plVar2 == 0) {
          (**(code **)*local_d0)(local_d0);
          LOCK();
          piVar1 = (int *)((longlong)plVar7 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*local_d0 + 8))();
          }
        }
      }
      FUN_18010aa90(param_1,&local_c8,puVar8[1]);
      plVar7 = local_c0;
      if (local_c8 != 0) {
        if (local_c0 != (longlong *)0x0) {
          LOCK();
          plVar2 = local_c0 + 1;
          *(int *)plVar2 = (int)*plVar2 + -1;
          UNLOCK();
          if ((int)*plVar2 == 0) {
            (**(code **)*local_c0)(local_c0);
            LOCK();
            piVar1 = (int *)((longlong)plVar7 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*local_c0 + 8))();
            }
          }
        }
        return -0x1ffffcfd;
      }
      if (local_c0 != (longlong *)0x0) {
        LOCK();
        plVar2 = local_c0 + 1;
        *(int *)plVar2 = (int)*plVar2 + -1;
        UNLOCK();
        if ((int)*plVar2 == 0) {
          (**(code **)*local_c0)(local_c0);
          LOCK();
          piVar1 = (int *)((longlong)plVar7 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*local_c0 + 8))();
          }
        }
      }
      iVar9 = iVar9 + 1;
      puVar8 = puVar8 + 0x15c;
    } while (iVar9 < param_3);
  }
  auVar3._8_8_ = 0;
  auVar3._0_8_ = (longlong)param_3;
  _Var5 = SUB168(ZEXT816(0x570) * auVar3,0);
  if (SUB168(ZEXT816(0x570) * auVar3,8) != 0) {
    _Var5 = 0xffffffffffffffff;
  }
  _Dst = operator_new(_Var5);
  memcpy(_Dst,param_2,(longlong)param_3 * 0x570);
  local_b8 = 0;
  plStack_b0 = (longlong *)0x0;
  local_res18 = (undefined1)param_3;
  FUN_18011c400(&local_b8,_Dst,local_res18);
  local_a8 = local_70;
  uVar6 = FUN_18011bbe0(local_50);
  plVar7 = (longlong *)FUN_18011bc30(local_70,uVar6);
  local_78 = plVar7;
  if ((DAT_1802b3980 & 1) == 0) {
    DAT_1802b3980 = DAT_1802b3980 | 1;
    FUN_18015adb0();
    atexit(FUN_180202e30);
  }
  local_a8 = local_a0;
  local_88 = (longlong *)0x0;
  plVar2 = (longlong *)plVar7[3];
  if (plVar2 == (longlong *)0x0) {
    local_88 = (longlong *)0x0;
  }
  else {
    if (plVar2 == plVar7) {
      local_88 = (longlong *)(**(code **)(*plVar2 + 8))(plVar2,local_a0);
      plVar2 = (longlong *)plVar7[3];
      if (plVar2 == (longlong *)0x0) goto LAB_18010a85c;
      (**(code **)(*plVar2 + 0x20))(plVar2,plVar2 != plVar7);
      plVar2 = local_88;
    }
    local_88 = plVar2;
    plVar7[3] = 0;
  }
LAB_18010a85c:
  FUN_1800fbd60(&DAT_1802b3998,local_a0);
  plVar2 = (longlong *)plVar7[3];
  if (plVar2 != (longlong *)0x0) {
    (**(code **)(*plVar2 + 0x20))(plVar2,plVar2 != plVar7);
    plVar7[3] = 0;
  }
  plVar2 = (longlong *)plVar7[3];
  if (plVar2 != (longlong *)0x0) {
    (**(code **)(*plVar2 + 0x20))(plVar2,plVar2 != plVar7);
    plVar7[3] = 0;
  }
  if (local_38 != (longlong *)0x0) {
    LOCK();
    plVar7 = local_38 + 1;
    lVar4 = *plVar7;
    *(int *)plVar7 = (int)*plVar7 + -1;
    UNLOCK();
    if ((int)lVar4 == 1) {
      (**(code **)*local_38)(local_38);
      LOCK();
      piVar1 = (int *)((longlong)local_38 + 0xc);
      iVar9 = *piVar1;
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (iVar9 == 1) {
        (**(code **)(*local_38 + 8))(local_38);
      }
    }
  }
  plVar7 = plStack_b0;
  if (plStack_b0 != (longlong *)0x0) {
    LOCK();
    plVar2 = plStack_b0 + 1;
    lVar4 = *plVar2;
    *(int *)plVar2 = (int)*plVar2 + -1;
    UNLOCK();
    if ((int)lVar4 == 1) {
      (**(code **)*plStack_b0)(plStack_b0);
      LOCK();
      piVar1 = (int *)((longlong)plVar7 + 0xc);
      iVar9 = *piVar1;
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (iVar9 == 1) {
        (**(code **)(*plStack_b0 + 8))();
      }
    }
  }
  return 0;
}

