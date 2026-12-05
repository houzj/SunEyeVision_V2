
undefined1 * FUN_1806c6670(undefined8 *param_1,undefined8 *param_2,undefined1 *param_3)

{
  undefined8 uVar1;
  undefined1 *puVar2;
  undefined8 uVar3;
  
  uVar3 = 0xfffffffffffffffe;
  puVar2 = param_3;
  for (; param_1 != param_2; param_1 = param_1 + 1) {
    uVar1 = *param_1;
    if (param_3 != (undefined1 *)0x0) {
      *(undefined8 *)(param_3 + 0x18) = 0xf;
      *(undefined8 *)(param_3 + 0x10) = 0;
      *param_3 = 0;
      FUN_180577f30(param_3,uVar1,0,0xffffffffffffffff,puVar2,uVar3,param_3);
    }
    param_3 = param_3 + 0x20;
  }
  return param_3;
}

