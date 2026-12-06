
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806ec040(longlong param_1,longlong param_2,undefined8 param_3,int param_4)

{
  int iVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  undefined8 uVar4;
  undefined1 auStack_a8 [32];
  undefined1 auStack_88 [8];
  undefined8 uStack_80;
  undefined1 auStack_78 [56];
  ulonglong uStack_40;
  
  uStack_80 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  auStack_88[0] = 0;
  uVar2 = func_0x0001806e5510(auStack_78,3,&UNK_1807685a0,0x74);
  uVar4 = *(undefined8 *)(param_2 + 8);
  uVar3 = *(undefined8 *)(param_1 + 8);
  iVar1 = *(int *)(&UNK_180762cf0 + (longlong)*(int *)(param_2 + 0x3c) * 4);
  uVar2 = FUN_1806e5700(uVar2,&UNK_1807685f0);
  uVar2 = FUN_1806e5700(uVar2,param_3);
  uVar2 = FUN_1806e5700(uVar2,&UNK_180768648);
  uVar3 = FUN_1806e5640(uVar2,uVar3);
  uVar3 = FUN_1806e5700(uVar3,&UNK_180768660);
  uVar4 = FUN_1806e5640(uVar3,uVar4);
  uVar4 = FUN_1806e5700(uVar4,&UNK_180768690);
  uVar4 = FUN_1806e5700(uVar4,*(undefined8 *)((longlong)param_4 * 8 + 0x180852010));
  uVar4 = FUN_1806e5700(uVar4,&UNK_1807686e0);
  uVar4 = FUN_1806e5700(uVar4,*(undefined8 *)((longlong)iVar1 * 8 + 0x180852010));
  func_0x0001806e5630(auStack_88,uVar4);
  FUN_1806e55d0(auStack_78);
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_a8);
  return;
}

