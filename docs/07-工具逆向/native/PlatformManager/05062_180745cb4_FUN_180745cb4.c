
undefined4 * FUN_180745cb4(undefined4 *param_1,ulonglong param_2)

{
  undefined4 *puVar1;
  
  if ((param_2 & 2) == 0) {
    func_0x000180746988();
    puVar1 = param_1;
    if ((param_2 & 1) != 0) {
      func_0x000180745cac(param_1);
    }
  }
  else {
    puVar1 = param_1 + -2;
    FUN_180745f44(param_1,0x18,*puVar1,&UNK_180746988);
    if ((param_2 & 1) != 0) {
      func_0x000180745cac(puVar1);
    }
  }
  return puVar1;
}

