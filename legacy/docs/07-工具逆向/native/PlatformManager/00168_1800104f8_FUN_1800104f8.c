
undefined8 FUN_1800104f8(undefined8 param_1,undefined4 *param_2)

{
  undefined8 uVar1;
  undefined4 *puVar2;
  int aiStackX_10 [2];
  
  *param_2 = 0;
  puVar2 = (undefined4 *)&UNK_180777d60;
  while( true ) {
    uVar1 = func_0x00018000fed0(param_1,*puVar2,aiStackX_10);
    if ((int)uVar1 != 0) {
      return uVar1;
    }
    if (aiStackX_10[0] == 0) break;
    puVar2 = puVar2 + 1;
    if (0x18077815f < (longlong)puVar2) {
      return 0;
    }
  }
  *param_2 = 1;
  return 0;
}

