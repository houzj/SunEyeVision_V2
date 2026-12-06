
undefined8 * FUN_1800dc5d0(longlong param_1,undefined8 *param_2)

{
  int *piVar1;
  undefined8 uVar2;
  
  *param_2 = 0;
  param_2[1] = 0;
  uVar2 = *(undefined8 *)(param_1 + 0x158);
  if (*(longlong *)(param_1 + 0x160) != 0) {
    LOCK();
    piVar1 = (int *)(*(longlong *)(param_1 + 0x160) + 8);
    *piVar1 = *piVar1 + 1;
    UNLOCK();
  }
  FUN_180015c40(param_2,uVar2);
  return param_2;
}

