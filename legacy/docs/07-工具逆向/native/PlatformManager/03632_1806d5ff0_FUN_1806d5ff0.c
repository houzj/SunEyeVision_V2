
undefined8 * FUN_1806d5ff0(longlong param_1,undefined8 *param_2,undefined8 *param_3)

{
  undefined8 uVar1;
  undefined8 *puStackX_8;
  longlong alStackX_18 [2];
  
  if (0xf < (ulonglong)param_3[3]) {
    param_3 = (undefined8 *)*param_3;
  }
  puStackX_8 = param_3;
  FUN_1806e3900((longlong *)(param_1 + 0x138),alStackX_18,&puStackX_8);
  uVar1 = uRam000000018085cdd8;
  if ((alStackX_18[0] != *(longlong *)(param_1 + 0x138)) &&
     ((undefined8 *)(alStackX_18[0] + 0x18) != (undefined8 *)0x0)) {
    uVar1 = *(undefined8 *)(alStackX_18[0] + 0x20);
    *param_2 = *(undefined8 *)(alStackX_18[0] + 0x18);
    param_2[1] = uVar1;
    return param_2;
  }
  *param_2 = uRam000000018085cdd0;
  param_2[1] = uVar1;
  return param_2;
}

