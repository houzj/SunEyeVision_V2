
undefined8 FUN_1800e4160(longlong param_1,undefined4 param_2,int param_3)

{
  longlong *plVar1;
  int *piVar2;
  char cVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  longlong *plVar6;
  int iVar7;
  longlong lVar8;
  undefined8 **ppuVar9;
  undefined8 *puVar10;
  undefined8 uVar11;
  undefined8 *puVar12;
  undefined8 *local_res8;
  undefined4 local_res10 [2];
  int local_res18 [2];
  undefined8 *local_res20;
  longlong local_48;
  longlong *local_40;
  longlong local_38;
  longlong *local_30;
  
  local_res10[0] = param_2;
  local_res18[0] = param_3;
  iVar7 = _Mtx_lock();
  if (iVar7 != 0) {
    std::_Throw_C_error(iVar7);
  }
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  FUN_180108f30(&DAT_1802b2890,&local_38,local_res10[0]);
  if (local_38 == 0) {
    uVar11 = 0xe0000316;
  }
  else {
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    FUN_180108f30(&DAT_1802b2890,&local_48,local_res18[0]);
    if (local_48 == 0) {
      uVar11 = 0xe0000316;
    }
    else {
      uVar11 = FUN_18009e380(param_1 + 8,local_res10);
      lVar8 = FUN_18007ca20(uVar11,local_res18);
      if (lVar8 != 0) {
        uVar11 = FUN_18009e380(param_1 + 8,local_res10);
        FUN_18006ded0(uVar11,local_res18);
        puVar4 = *(undefined8 **)(param_1 + 0x18);
        cVar3 = *(char *)((longlong)puVar4[1] + 0x19);
        puVar5 = puVar4;
        puVar12 = (undefined8 *)puVar4[1];
        while (cVar3 == '\0') {
          if (*(int *)(puVar12 + 4) < local_res18[0]) {
            puVar10 = (undefined8 *)puVar12[2];
            puVar12 = puVar5;
          }
          else {
            puVar10 = (undefined8 *)*puVar12;
          }
          puVar5 = puVar12;
          puVar12 = puVar10;
          cVar3 = *(char *)((longlong)puVar10 + 0x19);
        }
        if ((puVar5 == puVar4) || (local_res18[0] < *(int *)(puVar5 + 4))) {
          local_res20 = puVar4;
          ppuVar9 = &local_res20;
        }
        else {
          local_res8 = puVar5;
          ppuVar9 = &local_res8;
        }
        if (*ppuVar9 != puVar4) {
          uVar11 = FUN_1800e4900(param_1 + 0x18,local_res18);
          FUN_18006ded0(uVar11,local_res10);
          lVar8 = FUN_1800e4900(param_1 + 0x18,local_res18);
          FUN_18006ded0(lVar8 + 0x10,local_res10);
        }
      }
      uVar11 = 0;
    }
    plVar6 = local_40;
    if (local_40 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_40 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_40)(local_40);
        LOCK();
        piVar2 = (int *)((longlong)plVar6 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_40 + 8))();
        }
      }
    }
  }
  plVar6 = local_30;
  if (local_30 != (longlong *)0x0) {
    LOCK();
    plVar1 = local_30 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*local_30)(local_30);
      LOCK();
      piVar2 = (int *)((longlong)plVar6 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*local_30 + 8))();
      }
    }
  }
  iVar7 = _Mtx_unlock(param_1 + 0x28);
  if (iVar7 != 0) {
    std::_Throw_C_error(iVar7);
  }
  return uVar11;
}

