
void FUN_180029200(longlong *param_1)

{
  ulonglong uVar1;
  
  uVar1 = (**(code **)(*param_1 + 0x18))();
  param_1[6] = uVar1 + 4 + (uVar1 / 0x2020) * 4;
  return;
}

