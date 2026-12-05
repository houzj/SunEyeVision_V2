
void FUN_180588ac0(undefined8 *param_1)

{
  uint *puVar1;
  uint uVar2;
  uint uVar3;
  uint uVar4;
  undefined8 uStack_58;
  uint uStack_50;
  longlong lStack_48;
  ulonglong uStack_40;
  ulonglong uStack_38;
  longlong lStack_30;
  uint uStack_28;
  undefined4 uStack_24;
  undefined1 uStack_20;
  ulonglong uStack_18;
  undefined8 uStack_10;
  
  uStack_18 = 0;
  uStack_38 = uStack_18;
  uVar3 = *(uint *)(param_1 + 2);
  do {
    uVar4 = (int)uStack_38 + 1;
    uStack_38 = (ulonglong)uVar4;
    uVar2 = uVar3 >> 3;
    uVar3 = uVar3 >> 3;
  } while (uVar2 != 0);
  if (((*(byte *)(param_1[1] + 0x10) & 8) != 0) && (*(int *)(param_1[1] + 0xc) <= (int)uVar4)) {
    *(undefined1 *)((ulonglong)*(uint *)(param_1 + 3) + 0x14 + (longlong)param_1) = 0x30;
    *(int *)(param_1 + 3) = *(int *)(param_1 + 3) + 1;
  }
  puVar1 = (uint *)param_1[1];
  uStack_28 = *(uint *)(param_1 + 3);
  uStack_40 = (ulonglong)uStack_28;
  uStack_20 = (undefined1)puVar1[1];
  lStack_48 = (longlong)param_1 + 0x14;
  uStack_38 = uStack_38 + uStack_40;
  if (puVar1[2] == 4) {
    uVar3 = *puVar1;
    if (uStack_38 < uVar3) {
      uStack_18 = uVar3 - uStack_38;
      uStack_38 = (ulonglong)uVar3;
    }
  }
  else {
    uVar3 = puVar1[3];
    if ((int)uVar4 < (int)uVar3) {
      uStack_38 = uStack_40 + uVar3;
      uStack_20 = 0x30;
      uStack_18 = (ulonglong)(uVar3 - uVar4);
    }
  }
  uStack_50 = puVar1[2];
  uStack_58 = *(undefined8 *)puVar1;
  if (uStack_50 == 0) {
    uStack_50 = 2;
  }
  uStack_10 = CONCAT44(uVar4,*(undefined4 *)(param_1 + 2));
  uStack_24 = 0;
  lStack_30 = lStack_48;
  FUN_18058a5f0(*param_1,&uStack_58,&uStack_38);
  return;
}

