
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180702230(undefined8 param_1,undefined8 param_2,undefined4 *param_3)

{
  undefined1 auStack_88 [32];
  undefined1 uStack_68;
  undefined1 auStack_58 [16];
  undefined8 uStack_48;
  undefined1 uStack_40;
  undefined7 uStack_3f;
  undefined8 uStack_30;
  ulonglong uStack_28;
  undefined4 uStack_20;
  undefined4 uStack_1c;
  undefined4 uStack_18;
  undefined4 uStack_14;
  ulonglong uStack_10;
  
  uStack_48 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  uStack_28 = 0xf;
  uStack_30 = 0;
  uStack_40 = 0;
  FUN_180577f30(&uStack_40,param_2,0,0xffffffffffffffff);
  uStack_20 = *param_3;
  uStack_1c = param_3[1];
  uStack_18 = param_3[2];
  uStack_14 = param_3[3];
  uStack_68 = uRam000000018085cea1;
  FUN_180703320(param_1,auStack_58,0,&uStack_40);
  if (0xf < uStack_28) {
    func_0x000180745cac(CONCAT71(uStack_3f,uStack_40));
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_88);
  return;
}

