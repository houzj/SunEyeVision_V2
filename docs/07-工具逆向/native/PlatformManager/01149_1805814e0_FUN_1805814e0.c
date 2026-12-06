
undefined8 * FUN_1805814e0(undefined8 *param_1,undefined8 *param_2)

{
  if (param_1 != param_2) {
    if (0xf < (ulonglong)param_1[3]) {
      __3_YAXPEAX_Z(*param_1);
    }
    param_1[3] = 0xf;
    param_1[2] = 0;
    *(undefined1 *)param_1 = 0;
    FUN_180581c90(param_1,param_2);
  }
  return param_1;
}

