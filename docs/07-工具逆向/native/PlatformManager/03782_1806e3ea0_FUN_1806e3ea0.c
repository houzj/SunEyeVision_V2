
undefined8 FUN_1806e3ea0(longlong param_1)

{
  longlong lVar1;
  undefined8 uVar2;
  
  *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 2;
  if (*(longlong *)(param_1 + 0x20) == 0) {
    lVar1 = func_0x000180745d1e(0x48);
    uVar2 = 0;
    if (lVar1 != 0) {
      uVar2 = FUN_180706e80(lVar1);
    }
    *(undefined8 *)(param_1 + 0x20) = uVar2;
  }
  else {
    uVar2 = *(undefined8 *)(param_1 + 0x20);
  }
  return uVar2;
}

