
undefined2 * FUN_1800dc450(longlong param_1,longlong param_2,undefined2 *param_3)

{
  undefined8 uVar1;
  
  uVar1 = 0xfffffffffffffffe;
  for (; param_1 != param_2; param_1 = param_1 + 0x20) {
    if (param_3 != (undefined2 *)0x0) {
      *(undefined8 *)(param_3 + 0xc) = 7;
      *(undefined8 *)(param_3 + 8) = 0;
      *param_3 = 0;
      FUN_18003efa0(param_3,param_1,0,0xffffffffffffffff,uVar1);
    }
    param_3 = param_3 + 0x10;
  }
  return param_3;
}

