
ulonglong FUN_18018d5d0(longlong *param_1,ulonglong param_2)

{
  ulonglong uVar1;
  
  uVar1 = (param_1[2] - *param_1) / 0x50;
  if (0x333333333333333 - (uVar1 >> 1) < uVar1) {
    uVar1 = 0;
    if (param_2 != 0) {
      uVar1 = param_2;
    }
    return uVar1;
  }
  uVar1 = uVar1 + (uVar1 >> 1);
  if (uVar1 < param_2) {
    uVar1 = param_2;
  }
  return uVar1;
}

