
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806ca1c0(undefined8 param_1,undefined8 param_2,undefined8 *param_3)

{
  undefined8 uVar1;
  undefined1 auStack_78 [32];
  undefined8 *puStack_58;
  undefined8 uStack_48;
  undefined8 auStack_40 [3];
  ulonglong uStack_28;
  ulonglong uStack_20;
  
  uStack_48 = 0xfffffffffffffffe;
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  uVar1 = FUN_180583670(auStack_40,param_3[1],&UNK_180765c98);
  puStack_58 = param_3;
  FUN_1806c1470(param_1,uVar1,*param_3,param_2);
  if (0xf < uStack_28) {
    func_0x000180745cac(auStack_40[0]);
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_78);
  return;
}

