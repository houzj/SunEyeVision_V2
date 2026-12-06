
void FUN_180035060(longlong param_1)

{
  longlong lVar1;
  undefined8 uVar2;
  
  if (**(longlong **)(param_1 + 0x18) == param_1 + 0x80) {
    lVar1 = *(longlong *)(param_1 + 0x68);
    uVar2 = *(undefined8 *)(param_1 + 0x70);
    **(longlong **)(param_1 + 0x18) = lVar1;
    **(longlong **)(param_1 + 0x38) = lVar1;
    **(int **)(param_1 + 0x50) = (int)uVar2 - (int)lVar1;
  }
  return;
}

