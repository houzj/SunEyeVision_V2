
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180650c20(undefined4 *param_1,longlong *param_2)

{
  longlong lVar1;
  longlong lVar2;
  undefined1 auStack_78 [32];
  undefined4 *puStack_58;
  undefined8 uStack_50;
  longlong lStack_48;
  undefined1 auStack_38 [16];
  undefined4 uStack_28;
  uint uStack_24;
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  lVar1 = *param_2;
  puStack_58 = param_1 + 2;
  uStack_28 = 0;
  uStack_50 = 1;
  lStack_48 = (ulonglong)uStack_24 << 0x20;
  lVar2 = FUN_180650e70(auStack_38,*param_1,param_1[1],&puStack_58);
  lVar2 = (lVar2 - (longlong)auStack_38 >> 1) * 2;
  memmove(lVar1,auStack_38,lVar2);
  *param_2 = lVar2 + lVar1;
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_78);
  return;
}

