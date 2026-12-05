
longlong FUN_1801c70f0(longlong param_1)

{
  longlong *plVar1;
  
  *(uint *)(param_1 + 0x28) = *(uint *)(param_1 + 0x28) | 0x1000;
  plVar1 = (longlong *)(param_1 + 0x50);
  if (*plVar1 == DAT_1802b15e8) {
    FUN_180001ac0(plVar1);
  }
  return *plVar1;
}

