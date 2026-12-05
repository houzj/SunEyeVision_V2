
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805c5750(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4,
                  undefined8 param_5,undefined8 param_6,undefined8 param_7,undefined8 param_8,
                  undefined8 param_9)

{
  int iVar1;
  undefined8 in_stack_00000068;
  undefined8 in_stack_00000070;
  undefined8 in_stack_00000088;
  undefined1 auStack_108 [32];
  undefined8 uStack_e8;
  undefined8 uStack_e0;
  undefined8 uStack_d8;
  undefined8 uStack_d0;
  undefined8 uStack_c8;
  undefined8 uStack_c0;
  undefined8 uStack_b8;
  undefined8 uStack_b0;
  undefined8 uStack_a8;
  undefined8 uStack_a0;
  undefined8 uStack_98;
  undefined8 uStack_90;
  undefined1 uStack_88;
  undefined7 uStack_87;
  undefined8 uStack_78;
  ulonglong uStack_70;
  undefined1 uStack_68;
  undefined7 uStack_67;
  undefined8 uStack_58;
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  uStack_90 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_108;
  uStack_98 = param_5;
  uStack_c8 = param_6;
  uStack_a8 = param_7;
  uStack_c0 = param_8;
  uStack_d0 = param_9;
  uStack_d8 = in_stack_00000068;
  uStack_a0 = in_stack_00000070;
  uStack_b0 = in_stack_00000088;
  uStack_50 = 0xf;
  uStack_58 = 0;
  uStack_68 = 0;
  uStack_70 = 0xf;
  uStack_78 = 0;
  uStack_88 = 0;
  uStack_b8 = param_4;
  iVar1 = FUN_1805c27d0(param_1,param_2,&uStack_68);
  if (iVar1 == 0) {
    iVar1 = FUN_1805c29c0();
    if (iVar1 == 0) {
      iVar1 = FUN_1805c2bf0();
      if (iVar1 == 0) {
        uStack_e0 = uStack_a8;
        uStack_e8 = uStack_c8;
        iVar1 = FUN_1805c2de0();
        if (iVar1 == 0) {
          uStack_e0 = uStack_a0;
          uStack_e8 = uStack_d8;
          iVar1 = FUN_1805c43d0();
          if (iVar1 == 0) {
            iVar1 = FUN_1805c53b0();
            if (iVar1 == 0) {
              iVar1 = FUN_1805cac30();
              if (iVar1 == 0) {
                iVar1 = FUN_1805cbdd0();
                if (iVar1 == 0) {
                  iVar1 = FUN_1805d07b0();
                  if (iVar1 == 0) {
                    iVar1 = FUN_1805d1800();
                    if (iVar1 == 0) {
                      FUN_1805d20c0();
                    }
                  }
                }
              }
            }
          }
        }
      }
    }
  }
  if (0xf < uStack_70) {
    __3_YAXPEAX_Z(CONCAT71(uStack_87,uStack_88));
  }
  uStack_70 = 0xf;
  uStack_78 = 0;
  uStack_88 = 0;
  if (0xf < uStack_50) {
    __3_YAXPEAX_Z(CONCAT71(uStack_67,uStack_68));
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_108);
  return;
}

