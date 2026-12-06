
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18064d2e0(longlong *param_1,ulonglong param_2)

{
  short *psVar1;
  char cVar2;
  undefined8 *puVar3;
  longlong lVar4;
  undefined1 auVar5 [16];
  char *pcVar6;
  short *psVar7;
  char *pcVar8;
  longlong lVar9;
  uint uVar10;
  int iVar11;
  char *pcVar12;
  ulonglong uVar13;
  bool bVar14;
  char acStack_38 [32];
  
  pcVar8 = acStack_38;
  bVar14 = (longlong)param_2 < 0;
  if (bVar14) {
    param_2 = -param_2;
  }
  puVar3 = (undefined8 *)*param_1;
  lVar9 = puVar3[2];
  lVar4 = 0x3f;
  if ((param_2 | 1) != 0) {
    for (; (param_2 | 1) >> lVar4 == 0; lVar4 = lVar4 + -1) {
    }
  }
  uVar10 = (uint)(((int)lVar4 + 1) * 0x4d1) >> 0xc;
  iVar11 = (uVar10 - (param_2 < *(ulonglong *)(&UNK_1807c8f30 + (ulonglong)uVar10 * 8))) + 1;
  uVar13 = (longlong)iVar11 + lVar9 + (ulonglong)bVar14;
  if ((ulonglong)puVar3[3] < uVar13) {
    (**(code **)*puVar3)(puVar3,uVar13);
  }
  puVar3[2] = uVar13;
  psVar1 = (short *)(puVar3[1] + lVar9 * 2);
  psVar7 = psVar1;
  if (bVar14) {
    psVar7 = psVar1 + 1;
    *psVar1 = 0x2d;
  }
  uVar13 = _DAT_1808559e0 ^ (ulonglong)acStack_38;
  pcVar12 = acStack_38 + iVar11;
  pcVar6 = pcVar12;
  while (iVar11 = (int)param_2, 99 < param_2) {
    auVar5._8_8_ = 0;
    auVar5._0_8_ = param_2;
    lVar9 = SUB168(ZEXT816(0x47ae147ae147ae15) * auVar5,8);
    param_2 = (param_2 - lVar9 >> 1) + lVar9 >> 6;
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
  lVar9 = (longlong)pcVar12 - (longlong)acStack_38;
  if (pcVar12 < acStack_38) {
    lVar9 = 0;
  }
  if (lVar9 != 0) {
    do {
      cVar2 = *pcVar8;
      pcVar8 = pcVar8 + 1;
      *psVar7 = (short)cVar2;
      psVar7 = psVar7 + 1;
    } while ((longlong)pcVar8 - (longlong)acStack_38 != lVar9);
  }
  FUN_180745b60(uVar13 ^ (ulonglong)acStack_38);
  return;
}

