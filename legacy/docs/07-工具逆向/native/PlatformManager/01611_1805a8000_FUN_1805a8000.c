
undefined8 * FUN_1805a8000(longlong param_1,undefined8 *param_2)

{
  int *piVar1;
  undefined8 uVar2;
  
  *param_2 = 0;
  param_2[1] = 0;
  uVar2 = *(undefined8 *)(param_1 + 0x20);
  if (*(longlong *)(param_1 + 0x28) != 0) {
    LOCK();
    piVar1 = (int *)(*(longlong *)(param_1 + 0x28) + 8);
    *piVar1 = *piVar1 + 1;
    UNLOCK();
  }
  FUN_180583d90(param_2,uVar2);
  return param_2;
}

