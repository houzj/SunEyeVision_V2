
undefined8 FUN_1806d5be0(longlong param_1,undefined8 *param_2)

{
  undefined8 *puStackX_8;
  longlong alStackX_10 [3];
  
  if (0xf < (ulonglong)param_2[3]) {
    param_2 = (undefined8 *)*param_2;
  }
  puStackX_8 = param_2;
  FUN_1806e3900((longlong *)(param_1 + 0x178),alStackX_10,&puStackX_8);
  if (alStackX_10[0] == *(longlong *)(param_1 + 0x178)) {
    return 0;
  }
  return *(undefined8 *)(alStackX_10[0] + 0x18);
}

