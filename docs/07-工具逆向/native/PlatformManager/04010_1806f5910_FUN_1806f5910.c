
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806f5910(int param_1,int param_2,int param_3,longlong *param_4)

{
  undefined8 uVar1;
  undefined8 uVar2;
  uint uVar3;
  undefined1 auStack_a8 [32];
  undefined1 auStack_88 [4];
  uint uStack_84;
  undefined8 uStack_80;
  undefined8 auStack_78 [3];
  ulonglong uStack_60;
  undefined1 auStack_58 [56];
  ulonglong uStack_20;
  
  uStack_80 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  uVar3 = 0;
  uStack_84 = 0;
  if (param_1 != param_2) {
    auStack_88[0] = 0;
    uVar1 = (**(code **)(*param_4 + 8))(param_4,auStack_78);
    uStack_84 = 1;
    uVar2 = func_0x0001806e5510(auStack_58,3,&UNK_180769c40,0x41);
    uVar3 = 3;
    uStack_84 = 3;
    uVar2 = FUN_1806e5700(uVar2,&UNK_180769c80);
    uVar1 = FUN_1806e5640(uVar2,uVar1);
    uVar1 = FUN_1806e5700(uVar1,&UNK_180769cd8);
    func_0x0001806e5630(auStack_88,uVar1);
  }
  if ((uVar3 & 2) != 0) {
    uVar3 = uVar3 & 0xfffffffd;
    uStack_84 = uVar3;
    FUN_1806e55d0(auStack_58);
  }
  if (((uVar3 & 1) != 0) && (uVar3 = uVar3 & 0xfffffffe, 0xf < uStack_60)) {
    func_0x000180745cac(auStack_78[0]);
  }
  if (param_3 != param_1) {
    auStack_88[0] = 0;
    uVar1 = (**(code **)(*param_4 + 8))(param_4,auStack_78);
    uStack_84 = uVar3 | 4;
    uVar2 = func_0x0001806e5510(auStack_58,3,&UNK_180769c40);
    uVar3 = uVar3 | 0xc;
    uStack_84 = uVar3;
    uVar2 = FUN_1806e5700(uVar2,&UNK_180769d10);
    uVar2 = FUN_1806e5700(uVar2,&UNK_180769d70);
    uVar1 = FUN_1806e5640(uVar2,uVar1);
    uVar1 = FUN_1806e5700(uVar1,&UNK_1807cfcb0);
    func_0x0001806e5630(auStack_88,uVar1);
  }
  if ((uVar3 & 8) != 0) {
    uVar3 = uVar3 & 0xfffffff7;
    uStack_84 = uVar3;
    FUN_1806e55d0(auStack_58);
  }
  if (((uVar3 & 4) != 0) && (0xf < uStack_60)) {
    func_0x000180745cac(auStack_78[0]);
  }
  auStack_88[0] = 0;
  uVar1 = func_0x0001806e5510(auStack_58,3,&UNK_180769c40,0x48);
  uVar1 = FUN_1806e5700(uVar1,&UNK_180769e10);
  func_0x0001806e5630(auStack_88,uVar1);
  FUN_1806e55d0(auStack_58);
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_a8);
  return;
}

