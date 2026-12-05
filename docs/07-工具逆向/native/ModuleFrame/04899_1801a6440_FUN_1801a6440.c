
ulonglong FUN_1801a6440(longlong *param_1,int param_2)

{
  ulonglong uVar1;
  int iVar2;
  uint local_28 [2];
  char local_20 [8];
  longlong local_18;
  
  local_28[0] = 0;
  iVar2 = (int)param_1[1] - (int)*param_1;
  if ((9 < iVar2) || ((0 < iVar2 && ((*(byte *)(param_1[1] + -1) & 0x80) == 0)))) {
    if (param_2 == 0) {
      *param_1 = *param_1 + 1;
    }
    else {
      FUN_1801a65e0(local_20,param_2,*param_1,local_28);
      if (local_20[0] != '\0') {
        *param_1 = local_18;
        return (ulonglong)local_28[0];
      }
    }
    return 0;
  }
  if (((int)param_1[1] == (int)*param_1) &&
     (((0 < *(int *)((longlong)param_1 + 0x2c) || ((int)param_1[3] == (int)param_1[5])) &&
      ((int)param_1[3] - *(int *)((longlong)param_1 + 0x2c) < (int)param_1[6])))) {
    *(undefined1 *)((longlong)param_1 + 0x24) = 1;
    return 0;
  }
  uVar1 = FUN_1801a64e0(param_1);
  return uVar1;
}

