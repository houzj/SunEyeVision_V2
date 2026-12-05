
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18064edd0(short *param_1,ulonglong param_2,int param_3)

{
  char cVar1;
  undefined1 auVar2 [16];
  uint uVar3;
  char *pcVar4;
  char *pcVar5;
  longlong lVar6;
  char *pcVar7;
  int iVar8;
  char acStack_38 [32];
  ulonglong uStack_18;
  
  pcVar5 = acStack_38;
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)acStack_38;
  pcVar7 = acStack_38 + param_3;
  pcVar4 = pcVar7;
  while (iVar8 = (int)param_2, 99 < param_2) {
    auVar2._8_8_ = 0;
    auVar2._0_8_ = param_2;
    lVar6 = SUB168(ZEXT816(0x47ae147ae147ae15) * auVar2,8);
    param_2 = (param_2 - lVar6 >> 1) + lVar6 >> 6;
    uVar3 = (iVar8 + (int)param_2 * -100) * 2;
    pcVar4[-1] = (&UNK_1807c8e60)[uVar3 + 1];
    pcVar4[-2] = (&UNK_1807c8e60)[uVar3];
    pcVar4 = pcVar4 + -2;
  }
  if (param_2 < 10) {
    pcVar4[-1] = (char)param_2 + '0';
  }
  else {
    uVar3 = iVar8 * 2;
    pcVar4[-1] = (&UNK_1807c8e60)[uVar3 + 1];
    pcVar4[-2] = (&UNK_1807c8e60)[uVar3];
  }
  lVar6 = (longlong)pcVar7 - (longlong)acStack_38;
  if (pcVar7 < acStack_38) {
    lVar6 = 0;
  }
  if (lVar6 != 0) {
    do {
      cVar1 = *pcVar5;
      pcVar5 = pcVar5 + 1;
      *param_1 = (short)cVar1;
      param_1 = param_1 + 1;
    } while ((longlong)pcVar5 - (longlong)acStack_38 != lVar6);
  }
  FUN_180745b60(uStack_18 ^ (ulonglong)acStack_38);
  return;
}

