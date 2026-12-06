
longlong FUN_180193d70(longlong param_1,char *param_2)

{
  longlong lVar1;
  
  if (*param_2 == '\0') {
    FUN_18001f5e0(param_1 + 0x18,param_2,0);
    return param_1;
  }
  lVar1 = -1;
  do {
    lVar1 = lVar1 + 1;
  } while (param_2[lVar1] != '\0');
  FUN_18001f5e0(param_1 + 0x18);
  return param_1;
}

