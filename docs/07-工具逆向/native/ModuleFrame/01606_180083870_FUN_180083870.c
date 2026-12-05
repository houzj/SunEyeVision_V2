
void FUN_180083870(longlong param_1,undefined4 param_2)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  undefined4 *puVar4;
  undefined8 uVar5;
  undefined4 *puVar6;
  undefined4 local_res10 [2];
  undefined8 local_20;
  longlong *plStack_18;
  
  local_res10[0] = param_2;
  puVar4 = operator_new(0x88);
  if (puVar4 == (undefined4 *)0x0) {
    puVar6 = (undefined4 *)0x0;
  }
  else {
    *puVar4 = 2;
    puVar6 = puVar4 + 2;
    FUN_1801e9048(puVar6,0x40,2,FUN_1800830a0,FUN_180083950);
  }
  local_20 = 0;
  plStack_18 = (longlong *)0x0;
  FUN_1800856e0(&local_20,puVar6,(ulonglong)puVar4 & 0xff);
  uVar5 = FUN_1800854d0(param_1 + 0x18,local_res10);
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

