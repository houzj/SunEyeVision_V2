
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18064ecc0(short *param_1,uint param_2,int param_3)

{
  char cVar1;
  uint uVar2;
  char *pcVar3;
  ulonglong uVar4;
  longlong lVar5;
  char *pcVar6;
  char *pcVar7;
  char acStack_28 [16];
  ulonglong uStack_18;
  
  pcVar6 = acStack_28;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)acStack_28;
  pcVar7 = acStack_28 + param_3;
  pcVar3 = pcVar7;
  uVar4 = (ulonglong)param_2;
  while (99 < param_2) {
    param_2 = (uint)(uVar4 / 100);
    uVar2 = ((int)uVar4 + param_2 * -100) * 2;
    pcVar3[-1] = (&UNK_1807c8e60)[uVar2 + 1];
    pcVar3[-2] = (&UNK_1807c8e60)[uVar2];
    pcVar3 = pcVar3 + -2;
    uVar4 = uVar4 / 100;
  }
  if (param_2 < 10) {
    pcVar3[-1] = (char)param_2 + '0';
  }
  else {
    pcVar3[-1] = (&UNK_1807c8e60)[param_2 * 2 + 1];
    pcVar3[-2] = (&UNK_1807c8e60)[param_2 * 2];
  }
  lVar5 = (longlong)pcVar7 - (longlong)acStack_28;
  if (pcVar7 < acStack_28) {
    lVar5 = 0;
  }
  if (lVar5 != 0) {
    do {
      cVar1 = *pcVar6;
      pcVar6 = pcVar6 + 1;
      *param_1 = (short)cVar1;
      param_1 = param_1 + 1;
    } while ((longlong)pcVar6 - (longlong)acStack_28 != lVar5);
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)acStack_28);
  return;
}

