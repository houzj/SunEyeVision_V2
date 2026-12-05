
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180587420(longlong *param_1,ulonglong param_2)

{
  undefined8 *puVar1;
  longlong lVar2;
  longlong lVar3;
  undefined1 auVar4 [16];
  undefined1 *puVar5;
  longlong lVar6;
  ulonglong uVar7;
  uint uVar8;
  int iVar9;
  int iVar10;
  undefined1 auStack_58 [24];
  undefined *puStack_40;
  undefined1 auStack_38 [32];
  
  puVar1 = (undefined8 *)*param_1;
  lVar2 = puVar1[2];
  lVar3 = 0x3f;
  if ((param_2 | 1) != 0) {
    for (; (param_2 | 1) >> lVar3 == 0; lVar3 = lVar3 + -1) {
    }
  }
  uVar8 = (uint)(((int)lVar3 + 1) * 0x4d1) >> 0xc;
  iVar9 = (uVar8 - (param_2 < *(ulonglong *)(&UNK_1807c8f30 + (ulonglong)uVar8 * 8))) + 1;
  uVar7 = iVar9 + lVar2;
  if ((ulonglong)puVar1[3] < uVar7) {
    puStack_40 = &UNK_180587485;
    (**(code **)*puVar1)(puVar1,uVar7);
  }
  lVar3 = puVar1[1];
  puVar1[2] = uVar7;
  uVar7 = _DAT_1808559e0 ^ (ulonglong)auStack_58;
  puVar5 = auStack_38 + iVar9;
  while (iVar10 = (int)param_2, 99 < param_2) {
    auVar4._8_8_ = 0;
    auVar4._0_8_ = param_2;
    lVar6 = SUB168(ZEXT816(0x47ae147ae147ae15) * auVar4,8);
    param_2 = (param_2 - lVar6 >> 1) + lVar6 >> 6;
    uVar8 = (iVar10 + (int)param_2 * -100) * 2;
    puVar5[-1] = (&UNK_1807c8e60)[uVar8 + 1];
    puVar5[-2] = (&UNK_1807c8e60)[uVar8];
    puVar5 = puVar5 + -2;
  }
  if (param_2 < 10) {
    puVar5[-1] = (char)param_2 + '0';
  }
  else {
    uVar8 = iVar10 * 2;
    puVar5[-1] = (&UNK_1807c8e60)[uVar8 + 1];
    puVar5[-2] = (&UNK_1807c8e60)[uVar8];
  }
  memmove(lVar3 + lVar2,auStack_38,(longlong)(auStack_38 + iVar9) - (longlong)auStack_38);
  FUN_180745b60(uVar7 ^ (ulonglong)auStack_58);
  return;
}

