
ulonglong FUN_180199fd0(longlong param_1,longlong param_2)

{
  ulonglong uVar1;
  ulonglong *puVar2;
  
  if (*(int *)(param_1 + 0x30) != -1) {
    return *(int *)(param_1 + 0x30) + param_2;
  }
  puVar2 = (ulonglong *)(*(int *)(param_1 + 0x38) + param_2);
  if ((*puVar2 & 1) != 0) {
    return *puVar2 & 0xfffffffffffffffe;
  }
  uVar1 = FUN_180001be0();
  return uVar1;
}

