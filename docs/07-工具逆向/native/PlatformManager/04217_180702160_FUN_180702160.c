
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180702160(undefined8 param_1,longlong param_2,undefined4 *param_3)

{
  undefined1 auStack_98 [32];
  undefined1 uStack_78;
  undefined1 auStack_68 [16];
  undefined8 uStack_58;
  undefined1 uStack_50;
  undefined7 uStack_4f;
  undefined8 uStack_40;
  ulonglong uStack_38;
  undefined4 uStack_30;
  undefined4 uStack_28;
  undefined4 uStack_24;
  undefined4 uStack_20;
  undefined4 uStack_1c;
  ulonglong uStack_18;
  
  uStack_58 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_98;
  uStack_38 = 0xf;
  uStack_40 = 0;
  uStack_50 = 0;
  FUN_180577f30(&uStack_50,param_2,0,0xffffffffffffffff);
  uStack_30 = *(undefined4 *)(param_2 + 0x20);
  uStack_28 = *param_3;
  uStack_24 = param_3[1];
  uStack_20 = param_3[2];
  uStack_1c = param_3[3];
  uStack_78 = uRam000000018085cea1;
  FUN_180702fc0(param_1,auStack_68,0,&uStack_50);
  if (0xf < uStack_38) {
    func_0x000180745cac(CONCAT71(uStack_4f,uStack_50));
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_98);
  return;
}

