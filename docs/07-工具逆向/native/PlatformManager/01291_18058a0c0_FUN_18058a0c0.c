
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18058a0c0(longlong param_1,longlong *param_2)

{
  longlong lVar1;
  longlong lVar2;
  longlong lVar3;
  undefined1 auStack_78 [32];
  longlong alStack_58 [4];
  undefined1 auStack_38 [8];
  undefined *puStack_30;
  undefined4 uStack_28;
  uint uStack_24;
  ulonglong uStack_18;
  
  if (*(longlong *)(param_1 + 0x10) != 0) {
    lVar1 = *(longlong *)(param_1 + 8);
    lVar2 = *param_2;
    lVar3 = (*(longlong *)(param_1 + 0x10) - lVar1) + lVar1;
    puStack_30 = &UNK_18058a0ff;
    memmove(lVar2,lVar1,lVar3);
    *param_2 = lVar3 + lVar2;
  }
  lVar1 = *(longlong *)(param_1 + 0x20);
  lVar2 = *param_2;
  puStack_30 = &UNK_18058a11c;
  func_0x000180746610(lVar2,(int)*(char *)(param_1 + 0x18),lVar1);
  *param_2 = lVar2 + lVar1;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  lVar1 = *param_2;
  alStack_58[0] = param_1 + 0x34;
  uStack_28 = 0;
  alStack_58[1] = 1;
  alStack_58[2] = (ulonglong)uStack_24 << 0x20;
  lVar2 = FUN_18058b0b0(auStack_38,*(undefined8 *)(param_1 + 0x28),*(undefined4 *)(param_1 + 0x30),
                        alStack_58);
  memmove(lVar1,auStack_38,lVar2 - (longlong)auStack_38);
  *param_2 = (lVar2 - (longlong)auStack_38) + lVar1;
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_78);
  return;
}

