
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18058af70(longlong param_1,longlong *param_2)

{
  longlong lVar1;
  longlong lVar2;
  longlong lVar3;
  undefined1 auStack_68 [32];
  longlong alStack_48 [3];
  undefined *puStack_30;
  longlong alStack_28 [2];
  undefined4 uStack_18;
  uint uStack_14;
  ulonglong uStack_10;
  
  if (*(longlong *)(param_1 + 0x10) != 0) {
    lVar1 = *(longlong *)(param_1 + 8);
    lVar2 = *param_2;
    lVar3 = (*(longlong *)(param_1 + 0x10) - lVar1) + lVar1;
    puStack_30 = &UNK_18058afaf;
    memmove(lVar2,lVar1,lVar3);
    *param_2 = lVar3 + lVar2;
  }
  lVar1 = *(longlong *)(param_1 + 0x20);
  lVar2 = *param_2;
  puStack_30 = &UNK_18058afcc;
  func_0x000180746610(lVar2,(int)*(char *)(param_1 + 0x18),lVar1);
  *param_2 = lVar2 + lVar1;
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_68;
  lVar1 = *param_2;
  alStack_48[0] = param_1 + 0x30;
  alStack_28[1] = 1;
  uStack_18 = 0;
  alStack_48[1] = 1;
  alStack_48[2] = (ulonglong)uStack_14 << 0x20;
  alStack_28[0] = alStack_48[0];
  lVar2 = FUN_18058b230(alStack_28,*(undefined4 *)(param_1 + 0x28),*(undefined4 *)(param_1 + 0x2c),
                        alStack_48);
  memmove(lVar1,alStack_28,lVar2 - (longlong)alStack_28);
  *param_2 = (lVar2 - (longlong)alStack_28) + lVar1;
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_68);
  return;
}

