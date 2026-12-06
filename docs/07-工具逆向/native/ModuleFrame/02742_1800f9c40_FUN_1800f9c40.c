
undefined8 * FUN_1800f9c40(longlong param_1,undefined8 *param_2)

{
  int *piVar1;
  undefined8 uVar2;
  
  *param_2 = 0;
  param_2[1] = 0;
  uVar2 = *(undefined8 *)(param_1 + 0x138);
  if (*(longlong *)(param_1 + 0x140) != 0) {
    LOCK();
    piVar1 = (int *)(*(longlong *)(param_1 + 0x140) + 8);
    *piVar1 = *piVar1 + 1;
    UNLOCK();
  }
  FUN_180015c40(param_2,uVar2);
  return param_2;
}

