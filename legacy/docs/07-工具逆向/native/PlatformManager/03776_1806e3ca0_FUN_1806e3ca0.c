
undefined8 FUN_1806e3ca0(longlong param_1)

{
  longlong lVar1;
  undefined8 uVar2;
  
  *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x80;
  if (*(longlong *)(param_1 + 0xb0) == 0) {
    lVar1 = func_0x000180745d1e(0x50);
    uVar2 = 0;
    if (lVar1 != 0) {
      uVar2 = FUN_180706d60(lVar1);
    }
    *(undefined8 *)(param_1 + 0xb0) = uVar2;
  }
  else {
    uVar2 = *(undefined8 *)(param_1 + 0xb0);
  }
  return uVar2;
}

