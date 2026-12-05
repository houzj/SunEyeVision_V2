
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18064d440(longlong *param_1,ulonglong param_2)

{
  char cVar1;
  undefined8 *puVar2;
  longlong lVar3;
  longlong lVar4;
  undefined1 auVar5 [16];
  char *pcVar6;
  char *pcVar7;
  longlong lVar8;
  ulonglong uVar9;
  uint uVar10;
  int iVar11;
  char *pcVar12;
  short *psVar13;
  char acStack_38 [32];
  
  pcVar7 = acStack_38;
  puVar2 = (undefined8 *)*param_1;
  lVar3 = puVar2[2];
  lVar4 = 0x3f;
  if ((param_2 | 1) != 0) {
    for (; (param_2 | 1) >> lVar4 == 0; lVar4 = lVar4 + -1) {
    }
  }
  uVar10 = (uint)(((int)lVar4 + 1) * 0x4d1) >> 0xc;
  iVar11 = (uVar10 - (param_2 < *(ulonglong *)(&UNK_1807c8f30 + (ulonglong)uVar10 * 8))) + 1;
  uVar9 = iVar11 + lVar3;
  if ((ulonglong)puVar2[3] < uVar9) {
    (**(code **)*puVar2)(puVar2,uVar9);
  }
  lVar4 = puVar2[1];
  puVar2[2] = uVar9;
  uVar9 = _DAT_1808559e0 ^ (ulonglong)acStack_38;
  pcVar12 = acStack_38 + iVar11;
  pcVar6 = pcVar12;
  while (iVar11 = (int)param_2, 99 < param_2) {
    auVar5._8_8_ = 0;
    auVar5._0_8_ = param_2;
    lVar8 = SUB168(ZEXT816(0x47ae147ae147ae15) * auVar5,8);
    param_2 = (param_2 - lVar8 >> 1) + lVar8 >> 6;
    uVar10 = (iVar11 + (int)param_2 * -100) * 2;
    pcVar6[-1] = (&UNK_1807c8e60)[uVar10 + 1];
    pcVar6[-2] = (&UNK_1807c8e60)[uVar10];
    pcVar6 = pcVar6 + -2;
  }
  if (param_2 < 10) {
    pcVar6[-1] = (char)param_2 + '0';
  }
  else {
    uVar10 = iVar11 * 2;
    pcVar6[-1] = (&UNK_1807c8e60)[uVar10 + 1];
    pcVar6[-2] = (&UNK_1807c8e60)[uVar10];
  }
  lVar8 = (longlong)pcVar12 - (longlong)acStack_38;
  if (pcVar12 < acStack_38) {
    lVar8 = 0;
  }
  if (lVar8 != 0) {
    psVar13 = (short *)(lVar4 + lVar3 * 2);
    do {
      cVar1 = *pcVar7;
      pcVar7 = pcVar7 + 1;
      *psVar13 = (short)cVar1;
      psVar13 = psVar13 + 1;
    } while ((longlong)pcVar7 - (longlong)acStack_38 != lVar8);
  }
  FUN_180745b60(uVar9 ^ (ulonglong)acStack_38);
  return;
}

