
void FUN_18014f2b8(longlong param_1)

{
  uint uVar1;
  
  uVar1 = GetTickCount();
  if (uVar1 < *(uint *)(param_1 + 0x48)) {
    *(int *)(param_1 + 0x4c) = *(int *)(param_1 + 0x4c) + 1;
  }
  *(uint *)(param_1 + 0x48) = uVar1;
  return;
}

