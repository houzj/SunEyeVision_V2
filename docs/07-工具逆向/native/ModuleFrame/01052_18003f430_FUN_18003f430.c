
undefined2 * FUN_18003f430(undefined2 *param_1,short *param_2)

{
  longlong lVar1;
  
  *(undefined8 *)(param_1 + 0xc) = 7;
  *(undefined8 *)(param_1 + 8) = 0;
  *param_1 = 0;
  if (*param_2 != 0) {
    lVar1 = -1;
    do {
      lVar1 = lVar1 + 1;
    } while (param_2[lVar1] != 0);
  }
  FUN_18003f2e0();
  return param_1;
}

