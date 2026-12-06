
undefined8 *
FUN_1806483b0(undefined8 *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4,
             undefined8 param_5)

{
  longlong lVar1;
  int *piVar2;
  longlong *plVar3;
  longlong lVar4;
  
  lVar4 = __2_YAPEAX_K_Z(0xa0);
  if (lVar4 == 0) {
    lVar4 = 0;
  }
  else {
    lVar4 = FUN_1806493b0(lVar4,param_2,param_3,param_4,param_5);
  }
  *param_1 = 0;
  param_1[1] = 0;
  lVar1 = lVar4 + 0x10;
  FUN_180583d90(param_1,lVar1,lVar4);
  if (lVar1 != 0) {
    if (lVar4 != 0) {
      LOCK();
      *(int *)(lVar4 + 0xc) = *(int *)(lVar4 + 0xc) + 1;
      UNLOCK();
    }
    plVar3 = *(longlong **)(lVar4 + 0x80);
    if (plVar3 != (longlong *)0x0) {
      LOCK();
      piVar2 = (int *)((longlong)plVar3 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plVar3 + 8))();
      }
    }
    *(longlong *)(lVar4 + 0x80) = lVar4;
    *(longlong *)(lVar4 + 0x78) = lVar1;
  }
  return param_1;
}

