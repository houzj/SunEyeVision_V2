
undefined8 FUN_1800dad80(longlong param_1)

{
  if ((DAT_1802b3fd8 & 1) == 0) {
    DAT_1802b3fd8 = DAT_1802b3fd8 | 1;
    FUN_1800c2e00();
    atexit((_func_5014 *)&LAB_180203390);
  }
  FUN_1800c30b0(&DAT_1802b3fe0);
  if (param_1 != 0) {
    FUN_1800db720(param_1);
  }
  return 0;
}

