
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806c9c40(undefined8 param_1,longlong param_2,int param_3)

{
  undefined8 uVar1;
  undefined1 auStack_98 [32];
  undefined8 uStack_78;
  undefined4 uStack_68;
  undefined8 uStack_60;
  undefined1 uStack_58;
  undefined7 uStack_57;
  undefined8 uStack_48;
  ulonglong uStack_40;
  undefined8 auStack_38 [3];
  ulonglong uStack_20;
  ulonglong uStack_18;
  
  uStack_60 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  uStack_68 = 0;
  uVar1 = FUN_1805fb7b0(auStack_38,&UNK_180765ce8,
                        *(undefined8 *)(*(longlong *)(param_2 + 0x38) + 8 + (longlong)param_3 * 8));
  uStack_78 = FUN_180583260(&uStack_58,uVar1,&UNK_180765cd0);
  FUN_1806c8710(param_1,*(undefined8 *)(param_2 + 0x18),param_2,9);
  if (0xf < uStack_40) {
    func_0x000180745cac(CONCAT71(uStack_57,uStack_58));
  }
  uStack_40 = 0xf;
  uStack_48 = 0;
  uStack_58 = 0;
  if (0xf < uStack_20) {
    func_0x000180745cac(auStack_38[0]);
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_98);
  return;
}

