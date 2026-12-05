
undefined8 FUN_1800b6e80(longlong param_1,int param_2,undefined8 param_3,undefined8 param_4)

{
  longlong *plVar1;
  int *piVar2;
  char cVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  longlong *plVar6;
  int iVar7;
  undefined8 **ppuVar8;
  undefined8 uVar9;
  undefined8 *puVar10;
  undefined8 *puVar11;
  undefined8 *local_res18;
  undefined8 *local_res20;
  undefined8 uVar12;
  longlong local_30;
  longlong *local_28;
  
  uVar12 = 0xfffffffffffffffe;
  iVar7 = _Mtx_lock(param_1 + 0x38);
  if (iVar7 != 0) {
    std::_Throw_C_error(iVar7);
  }
  uVar9 = 0;
  puVar4 = *(undefined8 **)(param_1 + 0x18);
  cVar3 = *(char *)((longlong)puVar4[1] + 0x19);
  puVar5 = puVar4;
  puVar11 = (undefined8 *)puVar4[1];
  while (cVar3 == '\0') {
    if (*(int *)(puVar11 + 4) < param_2) {
      puVar10 = (undefined8 *)puVar11[2];
      puVar11 = puVar5;
    }
    else {
      puVar10 = (undefined8 *)*puVar11;
    }
    puVar5 = puVar11;
    puVar11 = puVar10;
    cVar3 = *(char *)((longlong)puVar10 + 0x19);
  }
  if ((puVar5 == puVar4) || (param_2 < *(int *)(puVar5 + 4))) {
    local_res20 = puVar4;
    ppuVar8 = &local_res20;
  }
  else {
    local_res18 = puVar5;
    ppuVar8 = &local_res18;
  }
  if (*ppuVar8 == *(undefined8 **)(param_1 + 0x18)) {
    if ((DAT_1802b2888 & 1) == 0) {
      DAT_1802b2888 = DAT_1802b2888 | 1;
      FUN_180108350();
      atexit(thunk_FUN_180108610);
    }
    FUN_1801115d0(&DAT_1802b2890,&local_30,param_2,param_4,uVar12);
    if (local_30 != 0) {
      uVar9 = FUN_1800a30c0();
    }
    plVar6 = local_28;
    if (local_28 != (longlong *)0x0) {
      LOCK();
      plVar1 = local_28 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*local_28)(local_28);
        LOCK();
        piVar2 = (int *)((longlong)plVar6 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*local_28 + 8))();
        }
      }
    }
  }
  else {
    uVar9 = (*ppuVar8)[5];
  }
  iVar7 = _Mtx_unlock(param_1 + 0x38);
  if (iVar7 != 0) {
    std::_Throw_C_error(iVar7);
  }
  return uVar9;
}

