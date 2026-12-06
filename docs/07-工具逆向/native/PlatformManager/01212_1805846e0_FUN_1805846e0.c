
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805846e0(undefined8 param_1,uint param_2,int param_3)

{
  uint uVar1;
  undefined1 *puVar2;
  ulonglong uVar3;
  undefined1 auStack_48 [32];
  undefined1 auStack_28 [16];
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_48;
  puVar2 = auStack_28 + param_3;
  uVar3 = (ulonglong)param_2;
  while (99 < param_2) {
    param_2 = (uint)(uVar3 / 100);
    uVar1 = ((int)uVar3 + param_2 * -100) * 2;
    puVar2[-1] = (&UNK_1807c8e60)[uVar1 + 1];
    puVar2[-2] = (&UNK_1807c8e60)[uVar1];
    puVar2 = puVar2 + -2;
    uVar3 = uVar3 / 100;
  }
  if (param_2 < 10) {
    puVar2[-1] = (char)param_2 + '0';
  }
  else {
    puVar2[-1] = (&UNK_1807c8e60)[param_2 * 2 + 1];
    puVar2[-2] = (&UNK_1807c8e60)[param_2 * 2];
  }
  memmove(param_1,auStack_28,(longlong)(auStack_28 + param_3) - (longlong)auStack_28);
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_48);
  return;
}

