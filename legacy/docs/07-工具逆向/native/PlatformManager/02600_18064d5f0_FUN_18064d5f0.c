
void FUN_18064d5f0(undefined8 *param_1)

{
  ulonglong uVar1;
  uint *puVar2;
  longlong lVar3;
  uint uVar4;
  undefined8 uStack_78;
  uint uStack_70;
  undefined8 *puStack_68;
  ulonglong uStack_60;
  undefined8 uStack_58;
  uint uStack_50;
  ulonglong uStack_48;
  undefined8 *puStack_40;
  ulonglong uStack_38;
  undefined2 uStack_30;
  ulonglong uStack_28;
  undefined4 uStack_20;
  undefined4 uStack_1c;
  uint uStack_18;
  
  uVar1 = param_1[2];
  uStack_28 = 0;
  uStack_60 = (ulonglong)*(uint *)((longlong)param_1 + 0x1c);
  lVar3 = 0x3f;
  if ((uVar1 | 1) != 0) {
    for (; (uVar1 | 1) >> lVar3 == 0; lVar3 = lVar3 + -1) {
    }
  }
  uVar4 = (uint)(((int)lVar3 + 1) * 0x4d1) >> 0xc;
  puStack_68 = param_1 + 3;
  puVar2 = (uint *)param_1[1];
  uStack_70 = puVar2[2];
  uStack_30 = (undefined2)puVar2[1];
  uStack_50 = (uVar4 - (uVar1 < *(ulonglong *)(&UNK_1807c8f30 + (ulonglong)uVar4 * 8))) + 1;
  uStack_48 = uStack_50 + uStack_60;
  if (uStack_70 == 4) {
    uVar4 = *puVar2;
    if (uStack_48 < uVar4) {
      uStack_28 = uVar4 - uStack_48;
      uStack_48 = (ulonglong)uVar4;
    }
  }
  else {
    uVar4 = puVar2[3];
    if ((int)uStack_50 < (int)uVar4) {
      uStack_48 = uStack_60 + uVar4;
      uStack_30 = 0x30;
      uStack_28 = (ulonglong)(uVar4 - uStack_50);
    }
  }
  uStack_78 = *(undefined8 *)puVar2;
  if (uStack_70 == 0) {
    uStack_70 = 2;
  }
  uStack_58._0_4_ = (undefined4)uVar1;
  uStack_58._4_4_ = (undefined4)(uVar1 >> 0x20);
  uStack_20 = (undefined4)uStack_58;
  uStack_1c = uStack_58._4_4_;
  uStack_58 = uVar1;
  puStack_40 = puStack_68;
  uStack_38 = uStack_60;
  uStack_18 = uStack_50;
  FUN_18064f1e0(*param_1,&uStack_78,&uStack_48);
  return;
}

