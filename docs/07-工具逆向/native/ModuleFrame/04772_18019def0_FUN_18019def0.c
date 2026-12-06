
ulonglong FUN_18019def0(ulonglong *param_1)

{
  ulonglong *puVar1;
  ulonglong uVar2;
  
  uVar2 = param_1[3];
  puVar1 = param_1 + 4;
  if (0xf < uVar2) {
    if ((ulonglong *)*param_1 < param_1) {
      return uVar2;
    }
    if (0xf < uVar2) {
      param_1 = (ulonglong *)*param_1;
    }
  }
  if (param_1 < puVar1) {
    uVar2 = 0;
  }
  return uVar2;
}

