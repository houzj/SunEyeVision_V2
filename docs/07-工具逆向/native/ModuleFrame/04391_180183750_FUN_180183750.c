
longlong FUN_180183750(longlong param_1,undefined8 *param_2)

{
  longlong lVar1;
  longlong local_res8 [4];
  longlong local_18;
  undefined8 *local_10;
  
  lVar1 = *(longlong *)(*(longlong *)(param_1 + 0x10) + 0x98);
  if (0xf < (ulonglong)param_2[3]) {
    param_2 = (undefined8 *)*param_2;
  }
  local_18 = param_1;
  local_10 = param_2;
  FUN_180191fd0(lVar1 + 0x40,local_res8,&local_18);
  if (((local_res8[0] == *(longlong *)(lVar1 + 0x40)) ||
      (lVar1 = *(longlong *)(local_res8[0] + 0x20), lVar1 == 0)) ||
     (*(char *)(lVar1 + 0x44) != '\0')) {
    lVar1 = 0;
  }
  return lVar1;
}

