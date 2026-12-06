
ulonglong FUN_1801a6c40(ulonglong *param_1)

{
  char cVar1;
  ulonglong local_res8 [4];
  char local_18 [8];
  ulonglong local_10;
  
  if (((int)param_1[1] - (int)*param_1 < 10) &&
     ((param_1[1] <= *param_1 || ((*(byte *)(param_1[1] - 1) & 0x80) != 0)))) {
    cVar1 = FUN_1801a6930(param_1,local_res8);
    if (cVar1 == '\0') {
      return 0xffffffff;
    }
  }
  else {
    FUN_1801a67e0(local_18,*param_1,local_res8);
    if (local_18[0] == '\0') {
      return 0xffffffff;
    }
    *param_1 = local_10;
  }
  if (0x7fffffff < local_res8[0]) {
    return 0xffffffff;
  }
  return local_res8[0] & 0xffffffff;
}

