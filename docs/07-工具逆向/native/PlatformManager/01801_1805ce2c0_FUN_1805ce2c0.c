
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805ce2c0(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4,
                  undefined8 param_5,undefined8 param_6,undefined8 param_7,undefined8 param_8)

{
  int iVar1;
  undefined1 auStack_c8 [32];
  undefined8 uStack_a8;
  undefined8 uStack_a0;
  undefined8 uStack_98;
  undefined8 uStack_90;
  undefined8 uStack_88;
  undefined8 uStack_80;
  undefined8 uStack_78;
  undefined8 uStack_70;
  undefined1 uStack_68;
  undefined7 uStack_67;
  undefined8 uStack_58;
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  uStack_70 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_c8;
  uStack_88 = param_5;
  uStack_98 = param_6;
  uStack_80 = param_7;
  uStack_78 = param_8;
  uStack_50 = 0xf;
  uStack_58 = 0;
  uStack_68 = 0;
  uStack_90 = param_4;
  iVar1 = FUN_1805c2bf0(param_1,param_2,&uStack_68);
  if (((iVar1 == 0) && (iVar1 = FUN_1805cd510(), iVar1 == 0)) &&
     (iVar1 = FUN_1805cddb0(), iVar1 == 0)) {
    uStack_a0 = uStack_78;
    uStack_a8 = uStack_80;
    iVar1 = FUN_1805c2de0();
    if (((iVar1 == 0) && (iVar1 = FUN_1805cbdd0(), iVar1 == 0)) &&
       ((iVar1 = FUN_1805cac30(), iVar1 == 0 &&
        ((iVar1 = FUN_1805cedc0(), iVar1 == 0 && (iVar1 = FUN_1805d07b0(), iVar1 == 0)))))) {
      FUN_1805d1800();
    }
  }
  if (0xf < uStack_50) {
    __3_YAXPEAX_Z(CONCAT71(uStack_67,uStack_68));
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_c8);
  return;
}

