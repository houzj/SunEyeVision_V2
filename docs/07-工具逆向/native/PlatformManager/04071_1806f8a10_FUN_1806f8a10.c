
void FUN_1806f8a10(longlong param_1,undefined4 param_2)

{
  undefined4 *puVar1;
  bool bVar2;
  undefined4 auStackX_10 [6];
  
  bVar2 = *(uint *)(param_1 + 0x10) < 4;
  if (bVar2) {
    puVar1 = auStackX_10;
  }
  else {
    puVar1 = *(undefined4 **)(param_1 + 8);
  }
  *puVar1 = param_2;
  if (!bVar2) {
    *(longlong *)(param_1 + 8) = *(longlong *)(param_1 + 8) + 4;
    *(int *)(param_1 + 0x10) = *(int *)(param_1 + 0x10) + -4;
    return;
  }
  FUN_1806f8ae0(param_1,auStackX_10,4);
  return;
}

