
undefined8 FUN_18000f16c(undefined4 *param_1)

{
  longlong lVar1;
  undefined8 uVar2;
  longlong lVar3;
  
  lVar1 = func_0x000180746094(0x80);
  lVar3 = 0;
  *(longlong *)(param_1 + 4) = lVar1;
  if (lVar1 == 0) {
    uVar2 = 0xfffffffe;
  }
  else {
    do {
      *(undefined4 *)(lVar3 + *(longlong *)(param_1 + 4)) = 0;
      lVar3 = lVar3 + 4;
    } while (lVar3 < 0x80);
    *param_1 = 0;
    *(undefined8 *)(param_1 + 1) = 0x20;
    uVar2 = 0;
  }
  return uVar2;
}

