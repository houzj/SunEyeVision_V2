
undefined8 * FUN_1801a6740(ulonglong *param_1,undefined8 *param_2)

{
  undefined1 uVar1;
  undefined8 local_res8;
  char local_18 [8];
  ulonglong local_10;
  
  if (((int)param_1[1] - (int)*param_1 < 10) &&
     ((param_1[1] <= *param_1 || ((*(byte *)(param_1[1] - 1) & 0x80) != 0)))) {
    uVar1 = FUN_1801a6930(param_1,&local_res8);
    *(undefined1 *)(param_2 + 1) = uVar1;
    *param_2 = local_res8;
    return param_2;
  }
  FUN_1801a67e0(local_18,*param_1,&local_res8);
  if (local_18[0] == '\0') {
    *param_2 = 0;
    *(undefined1 *)(param_2 + 1) = 0;
    return param_2;
  }
  *(undefined1 *)(param_2 + 1) = 1;
  *param_1 = local_10;
  *param_2 = local_res8;
  return param_2;
}

