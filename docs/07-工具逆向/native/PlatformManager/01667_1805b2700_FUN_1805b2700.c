
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805b2700(undefined8 param_1,undefined8 param_2)

{
  undefined2 *puVar1;
  undefined1 auStack_68 [32];
  undefined4 uStack_48;
  undefined8 uStack_40;
  undefined2 uStack_38;
  undefined6 uStack_36;
  undefined8 uStack_28;
  ulonglong uStack_20;
  ulonglong uStack_18;
  
  uStack_40 = 0xfffffffffffffffe;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_68;
  uStack_48 = 0;
  uStack_20 = 7;
  uStack_28 = 0;
  uStack_38 = 0;
  FUN_1805921b0(param_1,&uStack_38);
  puVar1 = &uStack_38;
  if (7 < uStack_20) {
    puVar1 = (undefined2 *)CONCAT62(uStack_36,uStack_38);
  }
  FUN_1806ab720(param_2,puVar1);
  if (7 < uStack_20) {
    __3_YAXPEAX_Z(CONCAT62(uStack_36,uStack_38));
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_68);
  return;
}

