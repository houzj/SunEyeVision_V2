
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806fbb90(undefined8 param_1)

{
  int iVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  undefined8 uVar4;
  undefined1 auStack_78 [32];
  undefined1 auStack_58 [8];
  undefined8 uStack_50;
  undefined1 auStack_48 [56];
  ulonglong uStack_10;
  
  uStack_50 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  iVar1 = FUN_1807003a0();
  if (iVar1 != 10) {
    auStack_58[0] = 0;
    uVar2 = func_0x0001806e5510(auStack_48,3,&UNK_18076ab40,0x18c);
    iVar1 = FUN_1807003a0(param_1);
    uVar3 = _UNK_180762e30;
    uVar4 = *(undefined8 *)(&UNK_180762de0 + (longlong)iVar1 * 8);
    uVar2 = FUN_1806e5700(uVar2,&UNK_18076ab78);
    uVar2 = FUN_1806e5700(uVar2,&UNK_18076ae10);
    uVar2 = FUN_1806e5700(uVar2,&UNK_18076ac10);
    uVar2 = FUN_1806e5700(uVar2,&UNK_18076ac28);
    uVar3 = FUN_1806e5700(uVar2,uVar3);
    uVar3 = FUN_1806e5700(uVar3,&UNK_1807d1954);
    uVar3 = FUN_1806e5700(uVar3,&UNK_18076ac38);
    uVar4 = FUN_1806e5700(uVar3,uVar4);
    func_0x0001806e5630(auStack_58,uVar4);
    FUN_1806e55d0(auStack_48);
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_78);
  return;
}

