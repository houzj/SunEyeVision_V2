
undefined1 * FUN_1800c9110(longlong param_1,longlong param_2,undefined1 *param_3)

{
  undefined8 uVar1;
  
  uVar1 = 0xfffffffffffffffe;
  for (; param_1 != param_2; param_1 = param_1 + 0x40) {
    if (param_3 != (undefined1 *)0x0) {
      *(undefined8 *)(param_3 + 0x18) = 0xf;
      *(undefined8 *)(param_3 + 0x10) = 0;
      *param_3 = 0;
      FUN_180006470(param_3,param_1,0,0xffffffffffffffff,uVar1);
      *(undefined8 *)(param_3 + 0x38) = 0xf;
      *(undefined8 *)(param_3 + 0x30) = 0;
      param_3[0x20] = 0;
      FUN_180006470(param_3 + 0x20,param_1 + 0x20);
    }
    param_3 = param_3 + 0x40;
  }
  return param_3;
}

