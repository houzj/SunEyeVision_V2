
longlong * FUN_180158cf0(longlong *param_1,ulonglong param_2,longlong *param_3,longlong param_4)

{
  int iVar1;
  longlong lVar2;
  
  *param_1 = (longlong)param_3;
  param_1[1] = param_4;
  param_1[4] = 0x80;
  param_1[3] = (longlong)
               "                                                                                                                                "
  ;
  if (*(ulonglong *)*param_1 <= param_2) {
    param_1[2] = 0;
    return param_1;
  }
  param_2 = *param_3 - param_2;
  param_1[2] = param_2;
  iVar1 = (int)((ulonglong *)*param_1)[1];
  if (iVar1 == 0) {
    lVar2 = param_1[3];
    if (lVar2 != 0) {
      FUN_180159fb0(param_4,lVar2,param_2 + lVar2);
    }
    param_1[2] = 0;
    return param_1;
  }
  if (iVar1 == 2) {
    lVar2 = param_1[3];
    if (lVar2 != 0) {
      FUN_180159fb0(param_4,lVar2,lVar2 + (param_2 >> 1));
    }
    param_1[2] = (ulonglong)((uint)param_2 & 1) + (param_2 >> 1);
  }
  return param_1;
}

