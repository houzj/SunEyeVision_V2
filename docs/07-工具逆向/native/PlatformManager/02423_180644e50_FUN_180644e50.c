
undefined2 * FUN_180644e50(longlong param_1,undefined2 *param_2)

{
  short *psVar1;
  longlong lVar2;
  
  psVar1 = *(short **)(param_1 + 0x20);
  *(undefined8 *)(param_2 + 0xc) = 7;
  *(undefined8 *)(param_2 + 8) = 0;
  *param_2 = 0;
  if (*psVar1 != 0) {
    lVar2 = -1;
    do {
      lVar2 = lVar2 + 1;
    } while (psVar1[lVar2] != 0);
  }
  FUN_180582c10(param_2);
  return param_2;
}

