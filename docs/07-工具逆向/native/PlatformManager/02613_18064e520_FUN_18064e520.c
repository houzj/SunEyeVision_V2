
void FUN_18064e520(undefined8 *param_1)

{
  uint *puVar1;
  uint uVar2;
  uint uVar3;
  undefined8 uStack_78;
  uint uStack_70;
  longlong lStack_68;
  ulonglong uStack_60;
  undefined8 uStack_58;
  uint uStack_50;
  ulonglong uStack_48;
  longlong lStack_40;
  ulonglong uStack_38;
  undefined2 uStack_30;
  ulonglong uStack_28;
  undefined4 uStack_20;
  undefined4 uStack_1c;
  uint uStack_18;
  
  if ((*(byte *)(param_1[1] + 0x10) & 8) != 0) {
    *(undefined1 *)((ulonglong)*(uint *)(param_1 + 3) + 0x14 + (longlong)param_1) = 0x30;
    *(int *)(param_1 + 3) = *(int *)(param_1 + 3) + 1;
    *(undefined1 *)((ulonglong)*(uint *)(param_1 + 3) + 0x14 + (longlong)param_1) =
         *(undefined1 *)(param_1[1] + 0x11);
    *(int *)(param_1 + 3) = *(int *)(param_1 + 3) + 1;
  }
  uStack_28 = 0;
  uStack_48 = uStack_28;
  uVar3 = *(uint *)(param_1 + 2);
  do {
    uStack_50 = (int)uStack_48 + 1;
    uStack_48 = (ulonglong)uStack_50;
    uVar2 = uVar3 >> 4;
    uVar3 = uVar3 >> 4;
  } while (uVar2 != 0);
  puVar1 = (uint *)param_1[1];
  uStack_60 = (ulonglong)*(uint *)(param_1 + 3);
  uStack_30 = (undefined2)puVar1[1];
  lStack_68 = (longlong)param_1 + 0x14;
  uStack_48 = uStack_48 + uStack_60;
  if (puVar1[2] == 4) {
    uVar3 = *puVar1;
    if (uStack_48 < uVar3) {
      uStack_28 = uVar3 - uStack_48;
      uStack_48 = (ulonglong)uVar3;
    }
  }
  else {
    uVar3 = puVar1[3];
    if ((int)uStack_50 < (int)uVar3) {
      uStack_48 = uStack_60 + uVar3;
      uStack_30 = 0x30;
      uStack_28 = (ulonglong)(uVar3 - uStack_50);
    }
  }
  uStack_78 = *(undefined8 *)puVar1;
  uStack_70 = puVar1[2];
  if (uStack_70 == 0) {
    uStack_70 = 2;
  }
  uStack_58._0_4_ = SUB84(param_1,0);
  uStack_58._4_4_ = (undefined4)((ulonglong)param_1 >> 0x20);
  uStack_20 = (undefined4)uStack_58;
  uStack_1c = uStack_58._4_4_;
  uStack_58 = param_1;
  lStack_40 = lStack_68;
  uStack_38 = uStack_60;
  uStack_18 = uStack_50;
  FUN_180650160(*param_1,&uStack_78,&uStack_48);
  return;
}

