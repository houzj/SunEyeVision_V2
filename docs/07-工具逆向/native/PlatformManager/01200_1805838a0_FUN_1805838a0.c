
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805838a0(longlong *param_1,uint param_2)

{
  undefined8 *puVar1;
  longlong lVar2;
  undefined1 *puVar3;
  ulonglong uVar4;
  undefined1 *puVar5;
  uint uVar6;
  int iVar7;
  ulonglong uVar8;
  bool bVar9;
  undefined1 auStack_48 [8];
  undefined *puStack_40;
  undefined1 auStack_28 [16];
  
  bVar9 = (int)param_2 < 0;
  if (bVar9) {
    param_2 = -param_2;
  }
  puVar1 = (undefined8 *)*param_1;
  lVar2 = puVar1[2];
  iVar7 = 0x1f;
  if ((param_2 | 1) != 0) {
    for (; (param_2 | 1) >> iVar7 == 0; iVar7 = iVar7 + -1) {
    }
  }
  uVar6 = (uint)((iVar7 + 1) * 0x4d1) >> 0xc;
  iVar7 = (uVar6 - (param_2 < *(uint *)(&UNK_1807c8fd0 + (ulonglong)uVar6 * 4))) + 1;
  uVar8 = (longlong)iVar7 + lVar2 + (ulonglong)bVar9;
  if ((ulonglong)puVar1[3] < uVar8) {
    puStack_40 = &UNK_18058391f;
    (**(code **)*puVar1)(puVar1,uVar8);
  }
  puVar1[2] = uVar8;
  puVar5 = (undefined1 *)(puVar1[1] + lVar2);
  if (bVar9) {
    *puVar5 = 0x2d;
    puVar5 = puVar5 + 1;
  }
  uVar4 = _DAT_1808559e0 ^ (ulonglong)auStack_48;
  puVar3 = auStack_28 + iVar7;
  uVar8 = (ulonglong)param_2;
  while (99 < param_2) {
    param_2 = (uint)(uVar8 / 100);
    uVar6 = ((int)uVar8 + param_2 * -100) * 2;
    puVar3[-1] = (&UNK_1807c8e60)[uVar6 + 1];
    puVar3[-2] = (&UNK_1807c8e60)[uVar6];
    puVar3 = puVar3 + -2;
    uVar8 = uVar8 / 100;
  }
  if (param_2 < 10) {
    puVar3[-1] = (char)param_2 + '0';
  }
  else {
    puVar3[-1] = (&UNK_1807c8e60)[param_2 * 2 + 1];
    puVar3[-2] = (&UNK_1807c8e60)[param_2 * 2];
  }
  memmove(puVar5,auStack_28,(longlong)(auStack_28 + iVar7) - (longlong)auStack_28);
  FUN_180745b60(uVar4 ^ (ulonglong)auStack_48);
  return;
}

