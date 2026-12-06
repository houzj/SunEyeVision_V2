
undefined8 FUN_18007d040(longlong param_1,undefined4 param_2,undefined8 param_3)

{
  longlong lVar1;
  longlong *plVar2;
  int *piVar3;
  undefined4 uVar4;
  int iVar5;
  longlong *plVar6;
  longlong lVar7;
  undefined8 uVar8;
  undefined4 uVar9;
  undefined4 local_res10 [2];
  longlong local_res20;
  longlong local_58 [3];
  longlong local_40;
  longlong *local_38;
  
  local_58[1] = 0xfffffffffffffffe;
  local_res10[0] = param_2;
  if ((DAT_1802b2888 & 1) == 0) {
    DAT_1802b2888 = DAT_1802b2888 | 1;
    FUN_180108350();
    atexit(thunk_FUN_180108610);
  }
  FUN_180108f30(&DAT_1802b2890,&local_40,local_res10[0]);
  if (local_40 == 0) {
    uVar8 = 0xe0000316;
    goto LAB_18007d1b3;
  }
  if (*(longlong *)(local_40 + 0xf0) == 0) {
    uVar9 = 0xffffffff;
  }
  else {
    uVar9 = *(undefined4 *)(*(longlong *)(local_40 + 0xf0) + 4);
  }
  lVar1 = param_1 + 0x28;
  local_58[2] = lVar1;
  iVar5 = _Mtx_lock(lVar1);
  if (iVar5 != 0) {
    std::_Throw_C_error(iVar5);
  }
  param_1 = param_1 + 8;
  plVar6 = (longlong *)FUN_18007daa0(param_1,local_res10);
  lVar7 = FUN_1800202d0(plVar6,param_3);
  if (lVar7 == *plVar6) {
LAB_18007d140:
    local_58[0] = *plVar6;
    plVar6 = local_58;
  }
  else {
    iVar5 = FUN_180020a60(param_3,lVar7 + 0x20);
    if (iVar5 < 0) goto LAB_18007d140;
    plVar6 = &local_res20;
    local_res20 = lVar7;
  }
  lVar7 = *plVar6;
  plVar6 = (longlong *)FUN_18007daa0(param_1,local_res10);
  if (lVar7 != *plVar6) {
    uVar4 = *(undefined4 *)(lVar7 + 0x40);
    uVar8 = FUN_18008e7e0(0);
    FUN_1800cbbb0(uVar8,uVar9,uVar4,param_3);
    uVar8 = FUN_18007daa0(param_1,local_res10);
    FUN_18007dcd0(uVar8,param_3);
  }
  uVar8 = 0;
  iVar5 = _Mtx_unlock(lVar1);
  if (iVar5 != 0) {
    std::_Throw_C_error(iVar5);
  }
LAB_18007d1b3:
  plVar6 = local_38;
  if (local_38 != (longlong *)0x0) {
    LOCK();
    plVar2 = local_38 + 1;
    *(int *)plVar2 = (int)*plVar2 + -1;
    UNLOCK();
    if ((int)*plVar2 == 0) {
      (**(code **)*local_38)(local_38);
      LOCK();
      piVar3 = (int *)((longlong)plVar6 + 0xc);
      *piVar3 = *piVar3 + -1;
      UNLOCK();
      if (*piVar3 == 0) {
        (**(code **)(*local_38 + 8))();
      }
    }
  }
  return uVar8;
}

