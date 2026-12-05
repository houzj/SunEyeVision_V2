
undefined8 FUN_1801605d0(longlong param_1,undefined8 *param_2)

{
  undefined8 uVar1;
  
  if (param_1 == 0) {
    return 0xffffff9a;
  }
  uVar1 = *(undefined8 *)(param_1 + 0x70);
  *param_2 = *(undefined8 *)(param_1 + 0x68);
  param_2[1] = uVar1;
  return 0;
}

