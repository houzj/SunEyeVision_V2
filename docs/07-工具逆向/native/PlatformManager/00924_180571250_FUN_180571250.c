
undefined4 * FUN_180571250(undefined8 param_1,undefined4 *param_2,undefined4 param_3)

{
  longlong lVar1;
  undefined8 uVar2;
  
  lVar1 = __Syserror_map_std__YAPEBDH_Z(param_3);
  *param_2 = param_3;
  uVar2 = 0x180858d50;
  if (lVar1 == 0) {
    uVar2 = 0x180858d40;
  }
  *(undefined8 *)(param_2 + 2) = uVar2;
  return param_2;
}

