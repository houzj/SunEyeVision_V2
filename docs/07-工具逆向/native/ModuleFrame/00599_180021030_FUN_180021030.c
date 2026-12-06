
void FUN_180021030(undefined8 param_1,longlong param_2,undefined8 *param_3)

{
  longlong *plVar1;
  int *piVar2;
  undefined8 *puVar3;
  longlong *plVar4;
  undefined8 uVar5;
  
  plVar4 = *(longlong **)(param_2 + 0x18);
  if (plVar4 != (longlong *)0x0) {
    LOCK();
    plVar1 = plVar4 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plVar4)(plVar4);
      LOCK();
      piVar2 = (int *)((longlong)plVar4 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plVar4 + 8))(plVar4);
      }
    }
  }
  puVar3 = (undefined8 *)(param_2 + 0x10);
  if (puVar3 != (undefined8 *)0x0) {
    *puVar3 = 0;
    *(undefined8 *)(param_2 + 0x18) = 0;
    uVar5 = *param_3;
    if (param_3[1] != 0) {
      LOCK();
      piVar2 = (int *)(param_3[1] + 8);
      *piVar2 = *piVar2 + 1;
      UNLOCK();
    }
    FUN_180015c40(puVar3,uVar5);
  }
  return;
}

