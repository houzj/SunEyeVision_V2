
longlong FUN_180191bd0(longlong *param_1)

{
  param_1 = (longlong *)*param_1;
  if (param_1 != (longlong *)0x0) {
    return param_1[1] - *param_1 >> 4;
  }
  return 0;
}

