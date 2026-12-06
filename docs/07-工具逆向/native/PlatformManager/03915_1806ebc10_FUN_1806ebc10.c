
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806ebc10(longlong param_1,longlong param_2,longlong param_3,int param_4,longlong param_5)

{
  undefined4 uVar1;
  int iVar2;
  undefined1 uVar3;
  undefined8 uVar4;
  uint uVar5;
  bool bVar6;
  undefined1 auStack_a8 [32];
  longlong lStack_88;
  undefined1 auStack_78 [4];
  uint uStack_74;
  undefined8 uStack_70;
  undefined1 auStack_68 [56];
  ulonglong uStack_30;
  
  uStack_70 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  uStack_74 = 0;
  bVar6 = *(int *)(param_3 + 0x40) != 3;
  if (bVar6) {
    auStack_78[0] = 0;
    uVar4 = func_0x0001806e5510(auStack_68,3,&UNK_1807685a0,0x8bf);
    uStack_74 = 1;
    uVar4 = FUN_1806e5700(uVar4,&UNK_1807626b8);
    func_0x0001806e5630(auStack_78,uVar4);
  }
  uVar5 = (uint)bVar6;
  if (bVar6) {
    uVar5 = 0;
    FUN_1806e55d0(auStack_68);
  }
  if ((*(int *)(&UNK_180762cf0 + (longlong)*(int *)(param_3 + 0x3c) * 4) != param_4) &&
     ((*(int *)(&UNK_180762cf0 + (longlong)*(int *)(param_3 + 0x3c) * 4) != 8 || (param_4 != 1)))) {
    auStack_78[0] = 0;
    uVar4 = func_0x0001806e5510(auStack_68,3,&UNK_1807685a0,0x8c2);
    uVar5 = uVar5 | 2;
    uStack_74 = uVar5;
    uVar4 = FUN_1806e5700(uVar4,&UNK_1807690f0);
    uVar4 = FUN_1806e5700(uVar4,&UNK_180769188);
    uVar4 = FUN_1806e5700(uVar4,&UNK_1807691d0);
    uVar4 = FUN_1806e5700(uVar4,&UNK_180769218);
    func_0x0001806e5630(auStack_78,uVar4);
  }
  if ((uVar5 & 2) != 0) {
    uVar5 = uVar5 & 0xfffffffd;
    FUN_1806e55d0(auStack_68);
  }
  if (param_5 != 0) {
    if (param_5 != *(longlong *)(param_3 + 0x68)) {
      auStack_78[0] = 0;
      uVar4 = func_0x0001806e5510(auStack_68,3,&UNK_1807685a0,0x8c7);
      uVar5 = uVar5 | 4;
      uStack_74 = uVar5;
      uVar4 = FUN_1806e5700(uVar4,&UNK_180769228);
      func_0x0001806e5630(auStack_78,uVar4);
    }
    if ((uVar5 & 4) != 0) {
      FUN_1806e55d0(auStack_68);
    }
  }
  if (*(char *)(param_3 + 0x44) != '\0') {
    uVar5 = *(uint *)(param_3 + 0x3c);
    uVar1 = *(undefined4 *)(param_3 + 0x38);
    iVar2 = *(int *)(param_1 + 0x34);
    uVar3 = func_0x0001806e38b0(param_3);
    lStack_88 = param_3;
    FUN_180731b70(iVar2 + param_2,uVar1,uVar5 & 0xff,uVar3);
  }
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_a8);
  return;
}

