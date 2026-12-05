
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806ebf50(longlong param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 uVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  undefined1 auStack_98 [32];
  undefined1 auStack_78 [8];
  undefined8 uStack_70;
  undefined1 auStack_68 [56];
  ulonglong uStack_30;
  
  uStack_70 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  auStack_78[0] = 0;
  uVar1 = func_0x0001806e5510(auStack_68,3,&UNK_1807685a0,0x5a);
  uVar3 = *(undefined8 *)(param_2 + 8);
  uVar2 = *(undefined8 *)(param_1 + 8);
  uVar1 = FUN_1806e5700(uVar1,&UNK_1807685f0);
  uVar1 = FUN_1806e5700(uVar1,param_3);
  uVar1 = FUN_1806e5700(uVar1,&UNK_180768648);
  uVar2 = FUN_1806e5640(uVar1,uVar2);
  uVar2 = FUN_1806e5700(uVar2,&UNK_180768660);
  uVar3 = FUN_1806e5640(uVar2,uVar3);
  uVar3 = FUN_1806e5700(uVar3,&UNK_180768678);
  uVar3 = FUN_1806e5700(uVar3,param_4);
  func_0x0001806e5630(auStack_78,uVar3);
  FUN_1806e55d0(auStack_68);
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_98);
  return;
}

