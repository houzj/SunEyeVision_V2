
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18064d210(longlong *param_1,uint param_2)

{
  short *psVar1;
  char cVar2;
  undefined8 *puVar3;
  char *pcVar4;
  ulonglong uVar5;
  longlong lVar6;
  short *psVar7;
  char *pcVar8;
  uint uVar9;
  int iVar10;
  char *pcVar11;
  ulonglong uVar12;
  bool bVar13;
  char acStack_28 [16];
  
  bVar13 = (int)param_2 < 0;
  if (bVar13) {
    param_2 = -param_2;
  }
  puVar3 = (undefined8 *)*param_1;
  lVar6 = puVar3[2];
  iVar10 = 0x1f;
  if ((param_2 | 1) != 0) {
    for (; (param_2 | 1) >> iVar10 == 0; iVar10 = iVar10 + -1) {
    }
  }
  uVar9 = (uint)((iVar10 + 1) * 0x4d1) >> 0xc;
  iVar10 = (uVar9 - (param_2 < *(uint *)(&UNK_1807c8fd0 + (ulonglong)uVar9 * 4))) + 1;
  uVar12 = (longlong)iVar10 + lVar6 + (ulonglong)bVar13;
  if ((ulonglong)puVar3[3] < uVar12) {
    (**(code **)*puVar3)(puVar3,uVar12);
  }
  puVar3[2] = uVar12;
  psVar1 = (short *)(puVar3[1] + lVar6 * 2);
  psVar7 = psVar1;
  if (bVar13) {
    psVar7 = psVar1 + 1;
    *psVar1 = 0x2d;
  }
  pcVar8 = acStack_28;
  uVar5 = _DAT_1808559e0 ^ (ulonglong)acStack_28;
  pcVar11 = acStack_28 + iVar10;
  pcVar4 = pcVar11;
  uVar12 = (ulonglong)param_2;
  while (99 < param_2) {
    param_2 = (uint)(uVar12 / 100);
    uVar9 = ((int)uVar12 + param_2 * -100) * 2;
    pcVar4[-1] = (&UNK_1807c8e60)[uVar9 + 1];
    pcVar4[-2] = (&UNK_1807c8e60)[uVar9];
    pcVar4 = pcVar4 + -2;
    uVar12 = uVar12 / 100;
  }
  if (param_2 < 10) {
    pcVar4[-1] = (char)param_2 + '0';
  }
  else {
    pcVar4[-1] = (&UNK_1807c8e60)[param_2 * 2 + 1];
    pcVar4[-2] = (&UNK_1807c8e60)[param_2 * 2];
  }
  lVar6 = (longlong)pcVar11 - (longlong)acStack_28;
  if (pcVar11 < acStack_28) {
    lVar6 = 0;
  }
  if (lVar6 != 0) {
    do {
      cVar2 = *pcVar8;
      pcVar8 = pcVar8 + 1;
      *psVar7 = (short)cVar2;
      psVar7 = psVar7 + 1;
    } while ((longlong)pcVar8 - (longlong)acStack_28 != lVar6);
  }
  FUN_180745b60(uVar5 ^ (ulonglong)acStack_28);
  return;
}

