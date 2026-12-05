
longlong FUN_1806d5a10(longlong param_1,undefined8 *param_2)

{
  longlong lVar1;
  longlong alStackX_8 [4];
  longlong lStack_18;
  undefined8 *puStack_10;
  
  lVar1 = *(longlong *)(*(longlong *)(param_1 + 0x10) + 0x98);
  if (0xf < (ulonglong)param_2[3]) {
    param_2 = (undefined8 *)*param_2;
  }
  lStack_18 = param_1;
  puStack_10 = param_2;
  FUN_1806e3a00(lVar1 + 0x40,alStackX_8,&lStack_18);
  if (((alStackX_8[0] == *(longlong *)(lVar1 + 0x40)) ||
      (lVar1 = *(longlong *)(alStackX_8[0] + 0x20), lVar1 == 0)) ||
     (*(char *)(lVar1 + 0x44) != '\0')) {
    lVar1 = 0;
  }
  return lVar1;
}

