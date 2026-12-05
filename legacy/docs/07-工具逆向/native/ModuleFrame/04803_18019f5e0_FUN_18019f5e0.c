
undefined8 FUN_18019f5e0(undefined8 *param_1,undefined8 param_2)

{
  byte *pbVar1;
  ulonglong local_18;
  char local_10;
  
  pbVar1 = (byte *)*param_1;
  if (pbVar1 < (byte *)param_1[1]) {
    if (*pbVar1 < 0x80) {
      local_18 = (ulonglong)*pbVar1;
      *param_1 = pbVar1 + 1;
      goto LAB_18019f606;
    }
  }
  FUN_1801a6740(param_1,&local_18);
  if (local_10 == '\0') {
    return 0;
  }
LAB_18019f606:
  *(bool *)param_2 = local_18 != 0;
  return 1;
}

