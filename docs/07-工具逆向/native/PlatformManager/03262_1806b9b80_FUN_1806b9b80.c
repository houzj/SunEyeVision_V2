
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806b9b80(longlong *param_1,undefined1 *param_2,undefined8 param_3,undefined4 param_4)

{
  undefined8 uVar1;
  undefined1 auStack_68 [32];
  undefined4 uStack_48;
  undefined8 uStack_40;
  undefined1 uStack_38;
  undefined7 uStack_37;
  undefined8 uStack_28;
  ulonglong uStack_20;
  ulonglong uStack_18;
  
  uStack_40 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_68;
  uStack_48 = 0;
  uStack_20 = 0xf;
  uStack_28 = 0;
  uStack_38 = 0;
  uVar1 = (**(code **)(*param_1 + 0x18))(param_1,param_3,param_4,&uStack_38);
  *(undefined8 *)(param_2 + 0x18) = 0xf;
  *(undefined8 *)(param_2 + 0x10) = 0;
  *param_2 = 0;
  FUN_180577f30(param_2,uVar1,0,0xffffffffffffffff);
  if (0xf < uStack_20) {
    func_0x000180745cac(CONCAT71(uStack_37,uStack_38));
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_68);
  return;
}

