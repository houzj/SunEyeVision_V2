
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806ef600(undefined8 param_1,undefined4 param_2)

{
  code *pcVar1;
  undefined8 uVar2;
  undefined1 auStack_78 [32];
  undefined1 auStack_58 [4];
  undefined4 uStack_54;
  undefined8 uStack_50;
  undefined1 auStack_48 [56];
  ulonglong uStack_10;
  
  uStack_50 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  uStack_54 = 0;
  auStack_58[0] = 0;
  uVar2 = func_0x0001806e5510(auStack_48,3,&UNK_1807692a0,0x4d);
  uStack_54 = 1;
  uVar2 = FUN_1806e5700(uVar2,&UNK_1807692f0);
  uVar2 = FUN_1806e5700(uVar2,param_1);
  uVar2 = FUN_1806e5700(uVar2,&UNK_1807ebe90);
  uVar2 = FUN_1806e5670(uVar2,param_2);
  func_0x0001806e5630(auStack_58,uVar2);
  FUN_1806e55d0(auStack_48);
  exit(1);
  pcVar1 = (code *)swi(3);
  (*pcVar1)();
  return;
}

