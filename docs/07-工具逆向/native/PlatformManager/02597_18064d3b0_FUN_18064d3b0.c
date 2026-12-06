
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18064d3b0(longlong *param_1,uint param_2)

{
  char cVar1;
  undefined8 *puVar2;
  longlong lVar3;
  longlong lVar4;
  char *pcVar5;
  ulonglong uVar6;
  longlong lVar7;
  char *pcVar8;
  ulonglong uVar9;
  uint uVar10;
  int iVar11;
  short *psVar12;
  char *pcVar13;
  char acStack_28 [16];
  
  puVar2 = (undefined8 *)*param_1;
  lVar3 = puVar2[2];
  iVar11 = 0x1f;
  if ((param_2 | 1) != 0) {
    for (; (param_2 | 1) >> iVar11 == 0; iVar11 = iVar11 + -1) {
    }
  }
  uVar10 = (uint)((iVar11 + 1) * 0x4d1) >> 0xc;
  iVar11 = (uVar10 - (param_2 < *(uint *)(&UNK_1807c8fd0 + (ulonglong)uVar10 * 4))) + 1;
  uVar9 = iVar11 + lVar3;
  if ((ulonglong)puVar2[3] < uVar9) {
    (**(code **)*puVar2)(puVar2,uVar9);
  }
  lVar4 = puVar2[1];
  puVar2[2] = uVar9;
  pcVar8 = acStack_28;
  uVar6 = _DAT_1808559e0 ^ (ulonglong)acStack_28;
  pcVar13 = acStack_28 + iVar11;
  pcVar5 = pcVar13;
  uVar9 = (ulonglong)param_2;
  while (99 < param_2) {
    param_2 = (uint)(uVar9 / 100);
    uVar10 = ((int)uVar9 + param_2 * -100) * 2;
    pcVar5[-1] = (&UNK_1807c8e60)[uVar10 + 1];
    pcVar5[-2] = (&UNK_1807c8e60)[uVar10];
    pcVar5 = pcVar5 + -2;
    uVar9 = uVar9 / 100;
  }
  if (param_2 < 10) {
    pcVar5[-1] = (char)param_2 + '0';
  }
  else {
    pcVar5[-1] = (&UNK_1807c8e60)[param_2 * 2 + 1];
    pcVar5[-2] = (&UNK_1807c8e60)[param_2 * 2];
  }
  lVar7 = (longlong)pcVar13 - (longlong)acStack_28;
  if (pcVar13 < acStack_28) {
    lVar7 = 0;
  }
  if (lVar7 != 0) {
    psVar12 = (short *)(lVar4 + lVar3 * 2);
    do {
      cVar1 = *pcVar8;
      pcVar8 = pcVar8 + 1;
      *psVar12 = (short)cVar1;
      psVar12 = psVar12 + 1;
    } while ((longlong)pcVar8 - (longlong)acStack_28 != lVar7);
  }
  FUN_180745b60(uVar6 ^ (ulonglong)acStack_28);
  return;
}

