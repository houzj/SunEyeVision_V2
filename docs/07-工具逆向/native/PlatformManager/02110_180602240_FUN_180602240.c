
undefined8 * FUN_180602240(longlong param_1,undefined8 *param_2)

{
  int *piVar1;
  undefined8 uVar2;
  
  *param_2 = 0;
  param_2[1] = 0;
  uVar2 = *(undefined8 *)(param_1 + 0x7fc08);
  if (*(longlong *)(param_1 + 0x7fc10) != 0) {
    LOCK();
    piVar1 = (int *)(*(longlong *)(param_1 + 0x7fc10) + 8);
    *piVar1 = *piVar1 + 1;
    UNLOCK();
  }
  FUN_180583d90(param_2,uVar2);
  return param_2;
}

