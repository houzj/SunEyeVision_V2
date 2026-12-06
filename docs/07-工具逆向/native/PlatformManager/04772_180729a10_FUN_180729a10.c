
void FUN_180729a10(longlong param_1)

{
  int iVar1;
  
  iVar1 = *(int *)(param_1 + 0xb0);
  if (*(int *)(param_1 + 0x94) != iVar1) {
    FUN_180581e20(*(undefined8 *)(param_1 + 0xa8),(longlong)iVar1 + *(longlong *)(param_1 + 0x88),
                  (longlong)(*(int *)(param_1 + 0x94) - iVar1));
  }
  *(undefined8 *)(param_1 + 0xa8) = 0;
  *(undefined4 *)(param_1 + 0xb0) = 0xffffffff;
  *(undefined4 *)(param_1 + 0x30) = *(undefined4 *)(param_1 + 0xa0);
  return;
}

