
void FUN_1806cf890(longlong *param_1,longlong param_2)

{
  longlong lVar1;
  longlong lVar2;
  undefined8 uVar3;
  
  lVar1 = *param_1;
  *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 1;
  lVar2 = *(longlong *)(param_2 + 0x18);
  if (lVar2 == lRam000000018085ce30) {
    FUN_180571410(param_2 + 0x18);
  }
  else if (lVar2 != lVar1) {
    FUN_180577f30(lVar2,lVar1,0,0xffffffffffffffff,0xfffffffffffffffe);
  }
  lVar1 = param_1[5];
  lVar2 = FUN_180718b00();
  if (lVar1 != lVar2) {
    lVar1 = param_1[5];
    *(uint *)(param_2 + 0x10) = *(uint *)(param_2 + 0x10) | 2;
    if (*(longlong *)(param_2 + 0x20) == 0) {
      lVar2 = func_0x000180745d1e(0x48);
      uVar3 = 0;
      if (lVar2 != 0) {
        uVar3 = FUN_180706e80(lVar2);
      }
      *(undefined8 *)(param_2 + 0x20) = uVar3;
    }
    FUN_18070ae60(*(undefined8 *)(param_2 + 0x20),lVar1);
  }
  return;
}

