
undefined8
FUN_1800de2c0(undefined4 *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  longlong *plVar1;
  int *piVar2;
  undefined8 *puVar3;
  undefined8 uVar4;
  undefined1 local_20 [8];
  longlong *local_18;
  
  uVar4 = 0xfffffffffffffffe;
  puVar3 = (undefined8 *)FUN_1800d3740(local_20);
  FUN_1800d5b00(*puVar3,*param_1,*(undefined8 *)(param_1 + 2),param_4,uVar4);
  if (local_18 != (longlong *)0x0) {
    LOCK();
    plVar1 = local_18 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*local_18)(local_18);
      LOCK();
      piVar2 = (int *)((longlong)local_18 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*local_18 + 8))(local_18);
      }
    }
  }
  FUN_1800df750(*(undefined8 *)(param_1 + 4),*param_1);
  *(undefined1 *)(*(longlong *)(param_1 + 4) + 0x1a8) = 0;
  return 0;
}

