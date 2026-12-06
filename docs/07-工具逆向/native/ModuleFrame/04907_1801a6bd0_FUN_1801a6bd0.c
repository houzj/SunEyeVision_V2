
ulonglong FUN_1801a6bd0(ulonglong *param_1)

{
  ulonglong uVar1;
  ulonglong local_res8 [4];
  char local_18 [8];
  ulonglong local_10;
  
  if (((int)param_1[1] - (int)*param_1 < 10) &&
     ((param_1[1] <= *param_1 || ((*(byte *)(param_1[1] - 1) & 0x80) != 0)))) {
    uVar1 = FUN_1801a6c40();
    return uVar1;
  }
  FUN_1801a67e0(local_18,*param_1,local_res8);
  if ((local_18[0] != '\0') && (local_res8[0] < 0x80000000)) {
    *param_1 = local_10;
    return local_res8[0];
  }
  return 0xffffffff;
}

