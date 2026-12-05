
undefined4 * FUN_1801542b0(undefined4 *param_1,undefined4 *param_2)

{
  longlong *plVar1;
  int *piVar2;
  undefined8 *puVar3;
  longlong *plVar4;
  undefined8 uVar5;
  undefined8 local_18;
  longlong *plStack_10;
  
  *param_1 = *param_2;
  param_1[1] = param_2[1];
  *(undefined8 *)(param_1 + 2) = *(undefined8 *)(param_2 + 2);
  *(undefined8 *)(param_1 + 4) = *(undefined8 *)(param_2 + 4);
  if (*(undefined4 **)(param_1 + 8) != param_1 + 0xe) {
    operator_delete(*(undefined4 **)(param_1 + 8));
  }
  FUN_180154230(param_1 + 6,param_2 + 6);
  puVar3 = (undefined8 *)(param_2 + 0x40);
  uVar5 = *(undefined8 *)(param_2 + 0x3c);
  *(undefined8 *)(param_1 + 0x3a) = *(undefined8 *)(param_2 + 0x3a);
  *(undefined8 *)(param_1 + 0x3c) = uVar5;
  local_18 = 0;
  *(undefined8 *)(param_1 + 0x3e) = *(undefined8 *)(param_2 + 0x3e);
  if (&local_18 == puVar3) {
    uVar5 = 0;
  }
  else {
    uVar5 = *(undefined8 *)(param_2 + 0x42);
    *(undefined8 *)(param_2 + 0x42) = 0;
    local_18 = *puVar3;
    *puVar3 = 0;
  }
  plVar4 = *(longlong **)(param_1 + 0x42);
  *(undefined8 *)(param_1 + 0x42) = uVar5;
  *(undefined8 *)(param_1 + 0x40) = local_18;
  if (plVar4 != (longlong *)0x0) {
    LOCK();
    plVar1 = plVar4 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      plStack_10 = plVar4;
      (**(code **)*plVar4)(plVar4);
      LOCK();
      piVar2 = (int *)((longlong)plVar4 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plStack_10 + 8))();
      }
    }
  }
  return param_1;
}

