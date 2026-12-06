
void FUN_18064e630(undefined8 *param_1)

{
  uint *puVar1;
  uint uVar2;
  uint uVar3;
  undefined8 uStack_58;
  uint uStack_50;
  longlong lStack_48;
  ulonglong uStack_40;
  ulonglong uStack_38;
  longlong lStack_30;
  uint uStack_28;
  undefined4 uStack_24;
  undefined2 uStack_20;
  ulonglong uStack_18;
  undefined8 uStack_10;
  
  if ((*(byte *)(param_1[1] + 0x10) & 8) != 0) {
    *(undefined1 *)((ulonglong)*(uint *)(param_1 + 3) + 0x14 + (longlong)param_1) = 0x30;
    *(int *)(param_1 + 3) = *(int *)(param_1 + 3) + 1;
    *(undefined1 *)((ulonglong)*(uint *)(param_1 + 3) + 0x14 + (longlong)param_1) =
         *(undefined1 *)(param_1[1] + 0x11);
    *(int *)(param_1 + 3) = *(int *)(param_1 + 3) + 1;
  }
  uStack_18 = 0;
  uStack_38 = uStack_18;
  uVar2 = *(uint *)(param_1 + 2);
  do {
    uVar3 = (int)uStack_38 + 1;
    uStack_38 = (ulonglong)uVar3;
    uVar2 = uVar2 >> 1;
  } while (uVar2 != 0);
  uStack_28 = *(uint *)(param_1 + 3);
  uStack_40 = (ulonglong)uStack_28;
  lStack_48 = (longlong)param_1 + 0x14;
  puVar1 = (uint *)param_1[1];
  uStack_20 = (undefined2)puVar1[1];
  uStack_38 = uStack_38 + uStack_40;
  if (puVar1[2] == 4) {
    uVar2 = *puVar1;
    if (uStack_38 < uVar2) {
      uStack_18 = uVar2 - uStack_38;
      uStack_38 = (ulonglong)uVar2;
    }
  }
  else {
    uVar2 = puVar1[3];
    if ((int)uVar3 < (int)uVar2) {
      uStack_38 = uStack_40 + uVar2;
      uStack_20 = 0x30;
      uStack_18 = (ulonglong)(uVar2 - uVar3);
    }
  }
  uStack_50 = puVar1[2];
  uStack_58 = *(undefined8 *)puVar1;
  if (uStack_50 == 0) {
    uStack_50 = 2;
  }
  uStack_10 = CONCAT44(uVar3,*(uint *)(param_1 + 2));
  uStack_24 = 0;
  lStack_30 = lStack_48;
  FUN_1806502b0(*param_1,&uStack_58,&uStack_38);
  return;
}

