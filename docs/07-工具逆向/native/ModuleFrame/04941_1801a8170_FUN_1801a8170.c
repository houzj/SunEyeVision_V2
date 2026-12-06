
undefined8 *
FUN_1801a8170(undefined8 *param_1,ulonglong param_2,undefined8 param_3,longlong param_4)

{
  void *_Dst;
  
  *param_1 = 0;
  param_1[4] = 0;
  param_1[2] = param_1;
  param_1[5] = param_4;
  if (param_2 < 8) {
    param_2 = 8;
  }
  if (param_4 == 0) {
    _Dst = malloc(param_2 * 8);
  }
  else {
    _Dst = (void *)FUN_1801a7550(param_4);
  }
  memset(_Dst,0,param_2 * 8);
  param_1[4] = _Dst;
  param_1[3] = param_2;
  param_1[1] = param_2;
  return param_1;
}

