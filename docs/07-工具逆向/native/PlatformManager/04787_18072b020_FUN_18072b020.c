
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18072b020(longlong param_1,int param_2)

{
  undefined8 uVar1;
  undefined8 *puVar2;
  ulonglong uVar3;
  uint uVar4;
  bool bVar5;
  undefined1 auStack_78 [32];
  undefined1 auStack_58 [4];
  uint uStack_54;
  undefined8 uStack_50;
  undefined1 auStack_48 [56];
  ulonglong uStack_10;
  
  uStack_50 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  uStack_54 = 0;
  bVar5 = param_2 < 0;
  if (bVar5) {
    auStack_58[0] = 0;
    uVar1 = func_0x0001806e5510(auStack_48,3,&UNK_180771270,0xbf);
    uStack_54 = 1;
    uVar1 = FUN_1806e5700(uVar1,&UNK_180771368);
    func_0x0001806e5630(auStack_58,uVar1);
  }
  uVar4 = (uint)bVar5;
  if (bVar5) {
    uVar4 = 0;
    FUN_1806e55d0(auStack_48);
  }
  if (*(longlong *)(param_1 + 8) == 0) {
    auStack_58[0] = 0;
    uVar1 = func_0x0001806e5510(auStack_48,3,&UNK_180771270,0xc0);
    uVar4 = uVar4 | 2;
    uStack_54 = uVar4;
    uVar1 = FUN_1806e5700(uVar1,&UNK_180771388);
    func_0x0001806e5630(auStack_58,uVar1);
  }
  if ((uVar4 & 2) != 0) {
    uVar4 = uVar4 & 0xfffffffd;
    FUN_1806e55d0(auStack_48);
  }
  if (*(ulonglong *)(*(longlong *)(param_1 + 8) + 0x10) < (ulonglong)(longlong)param_2) {
    auStack_58[0] = 0;
    uVar1 = func_0x0001806e5510(auStack_48,3,&UNK_180771270,0xc1);
    uVar4 = uVar4 | 4;
    uStack_54 = uVar4;
    uVar1 = FUN_1806e5700(uVar1,&UNK_1807713f8);
    func_0x0001806e5630(auStack_58,uVar1);
  }
  if ((uVar4 & 4) != 0) {
    FUN_1806e55d0(auStack_48);
  }
  puVar2 = *(undefined8 **)(param_1 + 8);
  uVar3 = puVar2[2] - (longlong)param_2;
  if ((ulonglong)puVar2[2] < uVar3) {
    FUN_180581f70(puVar2,uVar3 - puVar2[2],0);
  }
  else {
    puVar2[2] = uVar3;
    if (0xf < (ulonglong)puVar2[3]) {
      puVar2 = (undefined8 *)*puVar2;
    }
    *(undefined1 *)((longlong)puVar2 + uVar3) = 0;
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_78);
  return;
}

