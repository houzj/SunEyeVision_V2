
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18057a120(longlong *param_1)

{
  undefined1 auStack_68 [32];
  longlong *plStack_48;
  undefined8 uStack_40;
  ulonglong uStack_10;
  
  uStack_40 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_68;
  plStack_48 = param_1;
  (**(code **)(*param_1 + 0x18))();
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_68);
  return;
}

