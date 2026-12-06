
void FUN_1800295e0(longlong param_1)

{
  ulonglong uVar1;
  
  uVar1 = (*(longlong *)(param_1 + 0x60) - *(longlong *)(param_1 + 0x58) >> 2) * 8 + 2;
  *(ulonglong *)(param_1 + 0x28) = (longlong)((int)(uVar1 / 0x2020) << 2) + uVar1;
  return;
}

