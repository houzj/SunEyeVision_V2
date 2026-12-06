
undefined8 FUN_1806e3f40(longlong param_1)

{
  longlong lVar1;
  undefined8 uVar2;
  
  *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x400;
  if (*(longlong *)(param_1 + 200) == 0) {
    lVar1 = func_0x000180745d1e(0x30);
    uVar2 = 0;
    if (lVar1 != 0) {
      uVar2 = func_0x000180706f70(lVar1);
    }
    *(undefined8 *)(param_1 + 200) = uVar2;
  }
  else {
    uVar2 = *(undefined8 *)(param_1 + 200);
  }
  return uVar2;
}

