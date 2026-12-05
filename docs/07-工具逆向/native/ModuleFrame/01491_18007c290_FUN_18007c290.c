
undefined8 * FUN_18007c290(undefined4 *param_1,undefined8 *param_2,undefined8 param_3)

{
  int *piVar1;
  undefined8 uVar2;
  int iVar3;
  longlong *plVar4;
  longlong lVar5;
  longlong *plVar6;
  longlong local_res8;
  longlong local_res20;
  undefined8 local_28;
  longlong *local_20;
  
  if ((DAT_1802b3d60 & 1) == 0) {
    DAT_1802b3d60 = DAT_1802b3d60 | 1;
    FUN_18007cb00();
    atexit((_func_5014 *)&LAB_180203080);
  }
  plVar4 = (longlong *)FUN_18007d700(&DAT_1802b3d68,*param_1);
  if (plVar4[1] != 0) {
    lVar5 = FUN_1800202d0(plVar4,param_3);
    if ((lVar5 == *plVar4) || (iVar3 = FUN_180020a60(param_3,lVar5 + 0x20), iVar3 < 0)) {
      local_res20 = *plVar4;
      plVar6 = &local_res20;
    }
    else {
      local_res8 = lVar5;
      plVar6 = &local_res8;
    }
    lVar5 = *plVar6;
    if (lVar5 != *plVar4) {
      local_20 = *(longlong **)(lVar5 + 0x50);
      uVar2 = *(undefined8 *)(lVar5 + 0x48);
      if (local_20 != (longlong *)0x0) {
        LOCK();
        *(int *)(local_20 + 1) = (int)local_20[1] + 1;
        UNLOCK();
      }
      *param_2 = 0;
      param_2[1] = 0;
      if (param_2 != &local_28) {
        param_2[1] = local_20;
        local_20 = (longlong *)0x0;
        *param_2 = uVar2;
      }
      plVar4 = local_20;
      if (local_20 == (longlong *)0x0) {
        return param_2;
      }
      LOCK();
      plVar6 = local_20 + 1;
      *(int *)plVar6 = (int)*plVar6 + -1;
      UNLOCK();
      if ((int)*plVar6 != 0) {
        return param_2;
      }
      (**(code **)*local_20)(local_20);
      LOCK();
      piVar1 = (int *)((longlong)plVar4 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 != 0) {
        return param_2;
      }
      (**(code **)(*local_20 + 8))();
      return param_2;
    }
  }
  *param_2 = 0;
  param_2[1] = 0;
  return param_2;
}

