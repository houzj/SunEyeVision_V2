
ulonglong FUN_18008d820(longlong *param_1,ulonglong param_2)

{
  ulonglong uVar1;
  
  uVar1 = (param_1[2] - *param_1) / 0x28;
  if (0x666666666666666 - (uVar1 >> 1) < uVar1) {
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

