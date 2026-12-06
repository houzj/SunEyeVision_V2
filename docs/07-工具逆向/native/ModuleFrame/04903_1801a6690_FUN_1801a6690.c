
undefined8 FUN_1801a6690(ulonglong *param_1,undefined4 *param_2)

{
  undefined8 uVar1;
  undefined4 local_res8 [2];
  char local_18 [8];
  ulonglong local_10;
  
  if (((int)param_1[1] - (int)*param_1 < 10) &&
     ((param_1[1] <= *param_1 || ((*(byte *)(param_1[1] - 1) & 0x80) != 0)))) {
    uVar1 = FUN_1801a6930(param_1,local_res8);
    *param_2 = local_res8[0];
    return uVar1;
  }
  FUN_1801a67e0(local_18,*param_1,local_res8);
  if (local_18[0] == '\0') {
    *param_2 = 0;
    return 0;
  }
  *param_1 = local_10;
  *param_2 = local_res8[0];
  return 1;
}

