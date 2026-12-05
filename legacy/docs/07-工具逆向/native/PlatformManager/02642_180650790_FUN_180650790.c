
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180650790(undefined8 *param_1,longlong *param_2)

{
  longlong lVar1;
  longlong lVar2;
  undefined1 auStack_a8 [32];
  longlong alStack_88 [6];
  undefined4 uStack_58;
  uint uStack_54;
  undefined1 auStack_50 [56];
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  lVar1 = *param_2;
  alStack_88[0] = (longlong)param_1 + 0xc;
  uStack_58 = 0;
  alStack_88[1] = 1;
  alStack_88[2] = (ulonglong)uStack_54 << 0x20;
  lVar2 = FUN_180650cd0(auStack_50,*param_1,*(undefined4 *)(param_1 + 1),alStack_88);
  lVar2 = (lVar2 - (longlong)auStack_50 >> 1) * 2;
  memmove(lVar1,auStack_50,lVar2);
  *param_2 = lVar2 + lVar1;
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_a8);
  return;
}

