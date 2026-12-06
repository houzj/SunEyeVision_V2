
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18064e840(longlong *param_1)

{
  uint *puVar1;
  undefined2 uVar2;
  uint uVar3;
  int iVar4;
  ulonglong uVar5;
  undefined1 auStack_a8 [32];
  undefined4 uStack_88;
  uint uStack_84;
  undefined4 uStack_80;
  undefined8 uStack_78;
  uint uStack_70;
  undefined4 uStack_68;
  longlong lStack_60;
  ulonglong uStack_58;
  ulonglong uStack_50;
  longlong lStack_48;
  ulonglong uStack_40;
  undefined2 uStack_38;
  ulonglong uStack_30;
  undefined8 uStack_28;
  undefined4 uStack_20;
  ulonglong uStack_18;
  
  uStack_18 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  uVar5 = 0;
  uVar3 = *(uint *)(param_1 + 2) | 1;
  uStack_68 = 0;
  iVar4 = 0x1f;
  if (uVar3 != 0) {
    for (; uVar3 >> iVar4 == 0; iVar4 = iVar4 + -1) {
    }
  }
  uVar3 = (uint)((iVar4 + 1) * 0x4d1) >> 0xc;
  iVar4 = uVar3 - (*(uint *)(param_1 + 2) < *(uint *)(&UNK_1807c8fd0 + (ulonglong)uVar3 * 4));
  uVar2 = FUN_18063c530(*(undefined8 *)(*param_1 + 8));
  uStack_58 = (ulonglong)*(uint *)(param_1 + 3);
  uStack_80 = CONCAT22(uStack_80._2_2_,uVar2);
  uStack_88 = (undefined4)param_1[2];
  lStack_60 = (longlong)param_1 + 0x14;
  puVar1 = (uint *)param_1[1];
  uStack_70 = puVar1[2];
  uStack_38 = (undefined2)puVar1[1];
  uStack_84 = iVar4 / 3 + iVar4 + 1;
  uStack_50 = uStack_84 + uStack_58;
  if (uStack_70 == 4) {
    uVar3 = *puVar1;
    if (uStack_50 < uVar3) {
      uVar5 = uVar3 - uStack_50;
      uStack_50 = (ulonglong)uVar3;
    }
  }
  else {
    uVar3 = puVar1[3];
    if ((int)uStack_84 < (int)uVar3) {
      uStack_50 = uStack_58 + uVar3;
      uStack_38 = 0x30;
      uVar5 = (ulonglong)(uVar3 - uStack_84);
    }
  }
  uStack_78 = *(undefined8 *)puVar1;
  if (uStack_70 == 0) {
    uStack_70 = 2;
  }
  uStack_28 = CONCAT44(uStack_84,uStack_88);
  uStack_20 = uStack_80;
  lStack_48 = lStack_60;
  uStack_40 = uStack_58;
  uStack_30 = uVar5;
  FUN_180650550(*param_1,&uStack_78,&uStack_50);
  FUN_180745b60(uStack_18 ^ (ulonglong)auStack_a8);
  return;
}

