
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180587a50(longlong *param_1)

{
  uint *puVar1;
  longlong lVar2;
  undefined1 uVar3;
  ulonglong uVar4;
  uint uVar5;
  int iVar6;
  ulonglong uVar7;
  undefined1 auStack_a8 [32];
  undefined8 uStack_88;
  uint uStack_80;
  undefined4 uStack_7c;
  undefined4 uStack_78;
  undefined8 uStack_70;
  uint uStack_68;
  longlong *plStack_60;
  ulonglong uStack_58;
  ulonglong uStack_50;
  longlong *plStack_48;
  ulonglong uStack_40;
  undefined1 uStack_38;
  ulonglong uStack_30;
  undefined4 uStack_28;
  undefined4 uStack_24;
  uint uStack_20;
  undefined4 uStack_1c;
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  uVar7 = 0;
  uVar4 = param_1[2] | 1;
  uStack_78 = 0;
  lVar2 = 0x3f;
  if (uVar4 != 0) {
    for (; uVar4 >> lVar2 == 0; lVar2 = lVar2 + -1) {
    }
  }
  uVar5 = (uint)(((int)lVar2 + 1) * 0x4d1) >> 0xc;
  iVar6 = uVar5 - ((ulonglong)param_1[2] < *(ulonglong *)(&UNK_1807c8f30 + (ulonglong)uVar5 * 8));
  uVar3 = FUN_180588630(*(undefined8 *)(*param_1 + 8));
  uStack_58 = (ulonglong)*(uint *)((longlong)param_1 + 0x1c);
  uStack_7c = CONCAT31(uStack_7c._1_3_,uVar3);
  lVar2 = param_1[2];
  plStack_60 = param_1 + 3;
  puVar1 = (uint *)param_1[1];
  uStack_68 = puVar1[2];
  uStack_38 = (undefined1)puVar1[1];
  uStack_80 = iVar6 / 3 + iVar6 + 1;
  uStack_50 = uStack_80 + uStack_58;
  if (uStack_68 == 4) {
    uVar5 = *puVar1;
    if (uStack_50 < uVar5) {
      uVar7 = uVar5 - uStack_50;
      uStack_50 = (ulonglong)uVar5;
    }
  }
  else {
    uVar5 = puVar1[3];
    if ((int)uStack_80 < (int)uVar5) {
      uStack_50 = uStack_58 + uVar5;
      uStack_38 = 0x30;
      uVar7 = (ulonglong)(uVar5 - uStack_80);
    }
  }
  uStack_70 = *(undefined8 *)puVar1;
  if (uStack_68 == 0) {
    uStack_68 = 2;
  }
  uStack_88._0_4_ = (undefined4)lVar2;
  uStack_88._4_4_ = (undefined4)((ulonglong)lVar2 >> 0x20);
  uStack_28 = (undefined4)uStack_88;
  uStack_24 = uStack_88._4_4_;
  uStack_1c = uStack_7c;
  uStack_88 = lVar2;
  plStack_48 = plStack_60;
  uStack_40 = uStack_58;
  uStack_30 = uVar7;
  uStack_20 = uStack_80;
  FUN_1805897a0(*param_1,&uStack_70,&uStack_50);
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_a8);
  return;
}

