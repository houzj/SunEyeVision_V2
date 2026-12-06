
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805cc210(void)

{
  int iVar1;
  undefined8 in_stack_00000038;
  undefined8 in_stack_00000040;
  undefined1 auStack_a8 [32];
  undefined8 uStack_88;
  undefined8 uStack_80;
  undefined8 uStack_78;
  undefined8 uStack_70;
  undefined8 uStack_68;
  undefined1 uStack_60;
  undefined7 uStack_5f;
  undefined8 uStack_50;
  ulonglong uStack_48;
  ulonglong uStack_40;
  
  uStack_68 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  uStack_78 = in_stack_00000038;
  uStack_70 = in_stack_00000040;
  uStack_48 = 0xf;
  uStack_50 = 0;
  uStack_60 = 0;
  iVar1 = FUN_1805c27d0();
  if (((iVar1 == 0) && (iVar1 = FUN_1805c2bf0(), iVar1 == 0)) &&
     (iVar1 = FUN_1805cbad0(), iVar1 == 0)) {
    uStack_80 = uStack_70;
    uStack_88 = uStack_78;
    iVar1 = FUN_1805c2de0();
    if (((iVar1 == 0) && (iVar1 = FUN_1805cbdd0(), iVar1 == 0)) &&
       (iVar1 = FUN_1805d07b0(), iVar1 == 0)) {
      FUN_1805d1800();
    }
  }
  if (0xf < uStack_48) {
    __3_YAXPEAX_Z(CONCAT71(uStack_5f,uStack_60));
  }
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_a8);
  return;
}

