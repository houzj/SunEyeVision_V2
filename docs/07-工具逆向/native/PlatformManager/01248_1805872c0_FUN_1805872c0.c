
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805872c0(longlong *param_1,ulonglong param_2)

{
  undefined8 *puVar1;
  longlong lVar2;
  undefined1 auVar3 [16];
  undefined1 *puVar4;
  undefined1 *puVar5;
  longlong lVar6;
  uint uVar7;
  int iVar8;
  int iVar9;
  ulonglong uVar10;
  bool bVar11;
  undefined1 auStack_58 [24];
  undefined *puStack_40;
  undefined1 auStack_38 [32];
  
  bVar11 = (longlong)param_2 < 0;
  if (bVar11) {
    param_2 = -param_2;
  }
  puVar1 = (undefined8 *)*param_1;
  lVar6 = puVar1[2];
  lVar2 = 0x3f;
  if ((param_2 | 1) != 0) {
    for (; (param_2 | 1) >> lVar2 == 0; lVar2 = lVar2 + -1) {
    }
  }
  uVar7 = (uint)(((int)lVar2 + 1) * 0x4d1) >> 0xc;
  iVar8 = (uVar7 - (param_2 < *(ulonglong *)(&UNK_1807c8f30 + (ulonglong)uVar7 * 8))) + 1;
  uVar10 = (longlong)iVar8 + lVar6 + (ulonglong)bVar11;
  if ((ulonglong)puVar1[3] < uVar10) {
    puStack_40 = &UNK_180587345;
    (**(code **)*puVar1)(puVar1,uVar10);
  }
  puVar1[2] = uVar10;
  puVar5 = (undefined1 *)(puVar1[1] + lVar6);
  if (bVar11) {
    *puVar5 = 0x2d;
    puVar5 = puVar5 + 1;
  }
  uVar10 = _DAT_1808559e0 ^ (ulonglong)auStack_58;
  puVar4 = auStack_38 + iVar8;
  while (iVar9 = (int)param_2, 99 < param_2) {
    auVar3._8_8_ = 0;
    auVar3._0_8_ = param_2;
    lVar6 = SUB168(ZEXT816(0x47ae147ae147ae15) * auVar3,8);
    param_2 = (param_2 - lVar6 >> 1) + lVar6 >> 6;
    uVar7 = (iVar9 + (int)param_2 * -100) * 2;
    puVar4[-1] = (&UNK_1807c8e60)[uVar7 + 1];
    puVar4[-2] = (&UNK_1807c8e60)[uVar7];
    puVar4 = puVar4 + -2;
  }
  if (param_2 < 10) {
    puVar4[-1] = (char)param_2 + '0';
  }
  else {
    uVar7 = iVar9 * 2;
    puVar4[-1] = (&UNK_1807c8e60)[uVar7 + 1];
    puVar4[-2] = (&UNK_1807c8e60)[uVar7];
  }
  memmove(puVar5,auStack_38,(longlong)(auStack_38 + iVar8) - (longlong)auStack_38);
  FUN_180745b60(uVar10 ^ (ulonglong)auStack_58);
  return;
}

