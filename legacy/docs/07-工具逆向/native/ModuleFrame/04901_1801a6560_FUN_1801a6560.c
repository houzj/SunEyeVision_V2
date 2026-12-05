
ulonglong FUN_1801a6560(ulonglong *param_1,undefined8 param_2)

{
  char cVar1;
  uint local_28 [2];
  char local_20 [8];
  ulonglong local_18;
  
  local_28[0] = 0;
  if (((int)param_1[1] - (int)*param_1 < 10) &&
     ((param_1[1] <= *param_1 || ((*(byte *)(param_1[1] - 1) & 0x80) != 0)))) {
    cVar1 = FUN_1801a6690(param_1,local_28);
    if (cVar1 != '\0') {
      return (ulonglong)local_28[0];
    }
  }
  else {
    FUN_1801a65e0(local_20,param_2,*param_1,local_28);
    if (local_20[0] != '\0') {
      *param_1 = local_18;
      return (ulonglong)local_28[0];
    }
  }
  return 0xffffffffffffffff;
}

