
void FUN_1805887a0(undefined8 *param_1)

{
  uint uVar1;
  uint uVar2;
  uint *puVar3;
  int iVar4;
  uint uVar5;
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
  
  uVar1 = *(uint *)(param_1 + 2);
  uStack_18 = 0;
  iVar4 = 0x1f;
  if ((uVar1 | 1) != 0) {
    for (; (uVar1 | 1) >> iVar4 == 0; iVar4 = iVar4 + -1) {
    }
  }
  lStack_48 = (longlong)param_1 + 0x14;
  uVar5 = (uint)((iVar4 + 1) * 0x4d1) >> 0xc;
  uStack_28 = *(uint *)(param_1 + 3);
  uStack_40 = (ulonglong)uStack_28;
  puVar3 = (uint *)param_1[1];
  uStack_50 = puVar3[2];
  uStack_20 = (undefined1)puVar3[1];
  uVar5 = (uVar5 - (uVar1 < *(uint *)(&UNK_1807c8fd0 + (ulonglong)uVar5 * 4))) + 1;
  uStack_38 = uVar5 + uStack_40;
  if (uStack_50 == 4) {
    uVar2 = *puVar3;
    if (uStack_38 < uVar2) {
      uStack_18 = uVar2 - uStack_38;
      uStack_38 = (ulonglong)uVar2;
    }
  }
  else {
    uVar2 = puVar3[3];
    if ((int)uVar5 < (int)uVar2) {
      uStack_38 = uStack_40 + uVar2;
      uStack_20 = 0x30;
      uStack_18 = (ulonglong)(uVar2 - uVar5);
    }
  }
  uStack_58 = *(undefined8 *)puVar3;
  if (uStack_50 == 0) {
    uStack_50 = 2;
  }
  uStack_10 = CONCAT44(uVar5,uVar1);
  uStack_24 = 0;
  lStack_30 = lStack_48;
  FUN_18058a150(*param_1,&uStack_58,&uStack_38);
  return;
}

