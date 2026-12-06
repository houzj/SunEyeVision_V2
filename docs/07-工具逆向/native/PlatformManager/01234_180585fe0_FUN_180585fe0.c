
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180585fe0(undefined8 *param_1,undefined8 *param_2,undefined4 param_3)

{
  longlong lVar1;
  undefined1 auStack_58 [32];
  undefined8 uStack_38;
  undefined8 *puStack_30;
  longlong lStack_28;
  undefined4 uStack_20;
  undefined1 uStack_1c;
  undefined4 uStack_18;
  ulonglong uStack_10;
  
  uStack_38 = 0xfffffffffffffffe;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_58;
  lVar1 = param_1[2];
  if (lVar1 == 0) {
    FUN_180587390(param_1,param_3);
  }
  else {
    uStack_18 = 0;
    if ((*(byte *)(lVar1 + 0x10) & 1) != 0) {
      uStack_1c = 0x20;
      if ((*(byte *)(lVar1 + 0x10) & 2) != 0) {
        uStack_1c = 0x2b;
      }
      uStack_18 = 1;
    }
    puStack_30 = param_1;
    lStack_28 = lVar1;
    uStack_20 = param_3;
    func_0x000180587bb0(*(undefined1 *)(lVar1 + 0x11),&puStack_30);
  }
  *param_2 = *param_1;
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_58);
  return;
}

