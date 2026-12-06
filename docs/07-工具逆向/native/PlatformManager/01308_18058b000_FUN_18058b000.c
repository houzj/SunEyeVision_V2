
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18058b000(undefined4 *param_1,longlong *param_2)

{
  longlong lVar1;
  longlong lVar2;
  undefined1 auStack_68 [32];
  undefined4 *puStack_48;
  undefined8 uStack_40;
  longlong lStack_38;
  undefined4 *puStack_28;
  undefined8 uStack_20;
  undefined4 uStack_18;
  uint uStack_14;
  ulonglong uStack_10;
  
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_68;
  lVar1 = *param_2;
  puStack_48 = param_1 + 2;
  uStack_20 = 1;
  uStack_18 = 0;
  uStack_40 = 1;
  lStack_38 = (ulonglong)uStack_14 << 0x20;
  puStack_28 = puStack_48;
  lVar2 = FUN_18058b230(&puStack_28,*param_1,param_1[1],&puStack_48);
  memmove(lVar1,&puStack_28,lVar2 - (longlong)&puStack_28);
  *param_2 = (lVar2 - (longlong)&puStack_28) + lVar1;
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_68);
  return;
}

