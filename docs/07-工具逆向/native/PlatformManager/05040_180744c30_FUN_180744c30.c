
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180744c30(longlong *param_1)

{
  longlong lVar1;
  longlong lVar2;
  undefined1 auStack_48 [32];
  longlong lStack_28;
  ushort uStack_20;
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_48;
  lVar2 = ((longlong)(int)param_1[1] + 500000) / 1000000 + *param_1 * 1000;
  _ftime64_s(&lStack_28);
  lVar1 = lStack_28 * 1000 + (ulonglong)uStack_20;
  if (lVar2 <= lVar1) {
    FUN_180745b60(uStack_18 ^ (ulonglong)auStack_48);
    return;
  }
  if ((int)lVar2 - (int)lVar1 == -1) {
    FUN_180745b60(uStack_18 ^ (ulonglong)auStack_48);
    return;
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_48);
  return;
}

