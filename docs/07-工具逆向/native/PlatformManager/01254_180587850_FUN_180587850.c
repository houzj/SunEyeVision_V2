
void FUN_180587850(undefined8 *param_1)

{
  uint uVar1;
  ulonglong uVar2;
  uint *puVar3;
  ulonglong uVar4;
  undefined8 uStack_78;
  uint uStack_70;
  undefined8 *puStack_68;
  ulonglong uStack_60;
  undefined8 uStack_58;
  uint uStack_50;
  ulonglong uStack_48;
  undefined8 *puStack_40;
  ulonglong uStack_38;
  undefined1 uStack_30;
  ulonglong uStack_28;
  undefined4 uStack_20;
  undefined4 uStack_1c;
  uint uStack_18;
  
  if ((*(byte *)(param_1[1] + 0x10) & 8) != 0) {
    *(undefined1 *)((ulonglong)*(uint *)((longlong)param_1 + 0x1c) + 0x18 + (longlong)param_1) =
         0x30;
    *(int *)((longlong)param_1 + 0x1c) = *(int *)((longlong)param_1 + 0x1c) + 1;
    *(undefined1 *)((ulonglong)*(uint *)((longlong)param_1 + 0x1c) + 0x18 + (longlong)param_1) =
         *(undefined1 *)(param_1[1] + 0x11);
    *(int *)((longlong)param_1 + 0x1c) = *(int *)((longlong)param_1 + 0x1c) + 1;
  }
  uVar2 = param_1[2];
  uStack_28 = 0;
  uVar4 = uVar2;
  uStack_48 = uStack_28;
  do {
    uStack_50 = (int)uStack_48 + 1;
    uStack_48 = (ulonglong)uStack_50;
    uVar4 = uVar4 >> 1;
  } while (uVar4 != 0);
  uStack_60 = (ulonglong)*(uint *)((longlong)param_1 + 0x1c);
  puStack_68 = param_1 + 3;
  puVar3 = (uint *)param_1[1];
  uStack_30 = (undefined1)puVar3[1];
  uStack_48 = uStack_48 + uStack_60;
  if (puVar3[2] == 4) {
    uVar1 = *puVar3;
    if (uStack_48 < uVar1) {
      uStack_28 = uVar1 - uStack_48;
      uStack_48 = (ulonglong)uVar1;
    }
  }
  else {
    uVar1 = puVar3[3];
    if ((int)uStack_50 < (int)uVar1) {
      uStack_48 = uStack_60 + uVar1;
      uStack_30 = 0x30;
      uStack_28 = (ulonglong)(uVar1 - uStack_50);
    }
  }
  uStack_78 = *(undefined8 *)puVar3;
  uStack_70 = puVar3[2];
  if (uStack_70 == 0) {
    uStack_70 = 2;
  }
  uStack_58._0_4_ = (undefined4)uVar2;
  uStack_58._4_4_ = (undefined4)(uVar2 >> 0x20);
  uStack_20 = (undefined4)uStack_58;
  uStack_1c = uStack_58._4_4_;
  uStack_58 = uVar2;
  puStack_40 = puStack_68;
  uStack_38 = uStack_60;
  uStack_18 = uStack_50;
  FUN_180589440(*param_1,&uStack_78,&uStack_48);
  return;
}

