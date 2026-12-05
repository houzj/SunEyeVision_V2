
longlong FUN_180718ba0(longlong param_1)

{
  longlong *plVar1;
  
  *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 0x2000;
  plVar1 = (longlong *)(param_1 + 0x58);
  if (*plVar1 == lRam000000018085ce30) {
    FUN_180571410(plVar1);
  }
  return *plVar1;
}

