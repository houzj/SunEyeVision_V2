
void FUN_1800839a0(longlong param_1,undefined4 param_2,undefined8 param_3,undefined8 param_4)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  void *pvVar4;
  undefined8 uVar5;
  undefined4 local_res10 [2];
  undefined8 uVar6;
  undefined8 local_20;
  longlong *plStack_18;
  
  uVar6 = 0xfffffffffffffffe;
  local_res10[0] = param_2;
  pvVar4 = operator_new(0x40);
  uVar5 = 0;
  if (pvVar4 != (void *)0x0) {
    uVar5 = FUN_1800830a0(pvVar4);
  }
  local_20 = 0;
  plStack_18 = (longlong *)0x0;
  FUN_180085670(&local_20,uVar5,param_3,param_4,uVar6);
  uVar5 = FUN_1800854d0(param_1 + 0x28,local_res10);
  FUN_18001d870(uVar5,&local_20);
  plVar3 = plStack_18;
  if (plStack_18 != (longlong *)0x0) {
    LOCK();
    plVar1 = plStack_18 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plStack_18)(plStack_18);
      LOCK();
      piVar2 = (int *)((longlong)plVar3 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plStack_18 + 8))();
      }
    }
  }
  return;
}

