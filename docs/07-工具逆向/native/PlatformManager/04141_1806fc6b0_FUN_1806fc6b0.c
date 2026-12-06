
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806fc6b0(undefined8 param_1,undefined8 *param_2)

{
  undefined4 *puVar1;
  undefined4 *puVar2;
  undefined8 uVar3;
  undefined1 auStack_78 [32];
  undefined1 auStack_58 [4];
  undefined4 uStack_54;
  undefined8 uStack_50;
  undefined1 auStack_48 [56];
  ulonglong uStack_10;
  
  uStack_50 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  puVar2 = (undefined4 *)0x0;
  uStack_54 = 0;
  puVar1 = (undefined4 *)func_0x000180745d1e(0x30);
  if (puVar1 != (undefined4 *)0x0) {
    *puVar1 = 0;
    *(undefined8 *)(puVar1 + 2) = 0;
    *(undefined8 *)(puVar1 + 8) = 0;
    *(undefined8 *)(puVar1 + 10) = 0;
    puVar2 = puVar1;
  }
  *param_2 = puVar2;
  if (puVar2 == (undefined4 *)0x0) {
    auStack_58[0] = 0;
    uVar3 = func_0x0001806e5510(auStack_48,3,&UNK_18076afc0,0x8c);
    uStack_54 = 1;
    uVar3 = FUN_1806e5700(uVar3,&UNK_18076b000);
    func_0x0001806e5630(auStack_58,uVar3);
    FUN_1806e55d0(auStack_48);
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_78);
  return;
}

