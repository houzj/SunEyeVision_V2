
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806c95a0(longlong param_1,longlong param_2,int param_3)

{
  longlong *plVar1;
  uint uVar2;
  ulonglong uVar3;
  undefined1 auStack_78 [32];
  undefined1 *puStack_58;
  undefined8 uStack_48;
  undefined1 uStack_40;
  undefined7 uStack_3f;
  undefined8 uStack_30;
  ulonglong uStack_28;
  ulonglong uStack_20;
  ulonglong uVar4;
  
  uStack_48 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  uVar3 = (ulonglong)param_3;
  uStack_28 = 0xf;
  uStack_30 = 0;
  uStack_40 = 0;
  FUN_180577de0(&uStack_40,&UNK_180765ca0,0x21);
  plVar1 = *(longlong **)(param_1 + 8);
  uVar4 = uVar3;
  if (uVar3 < (ulonglong)(plVar1[1] - *plVar1 >> 5)) {
    do {
      FUN_180581d00(&uStack_40,uVar3 * 0x20 + *plVar1,0,0xffffffffffffffff);
      FUN_180581e20(&uStack_40,&UNK_180765cc4);
      uVar2 = (int)uVar4 + 1;
      uVar4 = (ulonglong)uVar2;
      plVar1 = *(longlong **)(param_1 + 8);
      uVar3 = (ulonglong)(int)uVar2;
    } while (uVar3 < (ulonglong)(plVar1[1] - *plVar1 >> 5));
  }
  FUN_180581d00(&uStack_40,*(undefined8 *)(param_2 + 0x18),0,0xffffffffffffffff);
  puStack_58 = &uStack_40;
  FUN_1806c8710(param_1,*(undefined8 *)(param_2 + 0x18),param_2,9);
  if (0xf < uStack_28) {
    func_0x000180745cac(CONCAT71(uStack_3f,uStack_40));
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_78);
  return;
}

