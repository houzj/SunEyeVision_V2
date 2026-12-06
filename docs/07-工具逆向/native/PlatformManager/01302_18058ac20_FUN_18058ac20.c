
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18058ac20(undefined8 *param_1,longlong *param_2)

{
  longlong lVar1;
  longlong lVar2;
  undefined1 auStack_78 [32];
  longlong alStack_58 [4];
  undefined1 auStack_38 [16];
  undefined4 uStack_28;
  uint uStack_24;
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  lVar1 = *param_2;
  alStack_58[0] = (longlong)param_1 + 0xc;
  uStack_28 = 0;
  alStack_58[1] = 1;
  alStack_58[2] = (ulonglong)uStack_24 << 0x20;
  lVar2 = FUN_18058b0b0(auStack_38,*param_1,*(undefined4 *)(param_1 + 1),alStack_58);
  memmove(lVar1,auStack_38,lVar2 - (longlong)auStack_38);
  *param_2 = (lVar2 - (longlong)auStack_38) + lVar1;
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_78);
  return;
}

