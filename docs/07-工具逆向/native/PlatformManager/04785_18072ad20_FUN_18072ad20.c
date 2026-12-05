
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18072ad20(longlong param_1,int param_2)

{
  int iVar1;
  undefined8 uVar2;
  uint uVar3;
  undefined1 auStack_78 [32];
  undefined1 auStack_58 [4];
  uint uStack_54;
  undefined8 uStack_50;
  undefined1 auStack_48 [56];
  ulonglong uStack_10;
  
  uStack_50 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  uStack_54 = 0;
  iVar1 = *(int *)(param_1 + 0x1c);
  if (iVar1 < 1) {
    auStack_58[0] = 0;
    uVar2 = func_0x0001806e5510(auStack_48,3,&UNK_180771270,0x55);
    uStack_54 = 1;
    uVar2 = FUN_1806e5700(uVar2,&UNK_1807712c8);
    uVar2 = FUN_1806e5700(uVar2,&UNK_1807712f8);
    func_0x0001806e5630(auStack_58,uVar2);
  }
  uVar3 = (uint)(iVar1 < 1);
  if (iVar1 < 1) {
    uVar3 = 0;
    FUN_1806e55d0(auStack_48);
  }
  if (*(int *)(param_1 + 0x1c) < param_2) {
    auStack_58[0] = 0;
    uVar2 = func_0x0001806e5510(auStack_48,3,&UNK_180771270,0x57);
    uVar3 = uVar3 | 2;
    uStack_54 = uVar3;
    uVar2 = FUN_1806e5700(uVar2,&UNK_180771330);
    func_0x0001806e5630(auStack_58,uVar2);
  }
  if ((uVar3 & 2) != 0) {
    uVar3 = uVar3 & 0xfffffffd;
    FUN_1806e55d0(auStack_48);
  }
  if (param_2 < 0) {
    auStack_58[0] = 0;
    uVar2 = func_0x0001806e5510(auStack_48,3,&UNK_180771270,0x58);
    uVar3 = uVar3 | 4;
    uStack_54 = uVar3;
    uVar2 = FUN_1806e5700(uVar2,&UNK_180771368);
    func_0x0001806e5630(auStack_58,uVar2);
  }
  if ((uVar3 & 4) != 0) {
    FUN_1806e55d0(auStack_48);
  }
  *(int *)(param_1 + 0x18) = *(int *)(param_1 + 0x18) - param_2;
  *(undefined4 *)(param_1 + 0x1c) = 0;
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_78);
  return;
}

