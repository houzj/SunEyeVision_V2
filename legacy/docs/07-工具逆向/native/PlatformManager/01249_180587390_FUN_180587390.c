
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180587390(longlong *param_1,uint param_2)

{
  undefined8 *puVar1;
  longlong lVar2;
  longlong lVar3;
  undefined1 *puVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  uint uVar7;
  int iVar8;
  undefined1 auStack_48 [8];
  undefined *puStack_40;
  undefined1 auStack_28 [16];
  
  puVar1 = (undefined8 *)*param_1;
  lVar2 = puVar1[2];
  iVar8 = 0x1f;
  if ((param_2 | 1) != 0) {
    for (; (param_2 | 1) >> iVar8 == 0; iVar8 = iVar8 + -1) {
    }
  }
  uVar7 = (uint)((iVar8 + 1) * 0x4d1) >> 0xc;
  iVar8 = (uVar7 - (param_2 < *(uint *)(&UNK_1807c8fd0 + (ulonglong)uVar7 * 4))) + 1;
  uVar6 = iVar8 + lVar2;
  if ((ulonglong)puVar1[3] < uVar6) {
    puStack_40 = &UNK_1805873f0;
    (**(code **)*puVar1)(puVar1,uVar6);
  }
  lVar3 = puVar1[1];
  puVar1[2] = uVar6;
  uVar5 = _DAT_1808559e0 ^ (ulonglong)auStack_48;
  puVar4 = auStack_28 + iVar8;
  uVar6 = (ulonglong)param_2;
  while (99 < param_2) {
    param_2 = (uint)(uVar6 / 100);
    uVar7 = ((int)uVar6 + param_2 * -100) * 2;
    puVar4[-1] = (&UNK_1807c8e60)[uVar7 + 1];
    puVar4[-2] = (&UNK_1807c8e60)[uVar7];
    puVar4 = puVar4 + -2;
    uVar6 = uVar6 / 100;
  }
  if (param_2 < 10) {
    puVar4[-1] = (char)param_2 + '0';
  }
  else {
    puVar4[-1] = (&UNK_1807c8e60)[param_2 * 2 + 1];
    puVar4[-2] = (&UNK_1807c8e60)[param_2 * 2];
  }
  memmove(lVar3 + lVar2,auStack_28,(longlong)(auStack_28 + iVar8) - (longlong)auStack_28);
  FUN_180745b60(uVar5 ^ (ulonglong)auStack_48);
  return;
}

