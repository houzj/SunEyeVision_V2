
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180704250(undefined8 param_1,longlong param_2,undefined4 *param_3)

{
  char cVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  uint uVar4;
  ulonglong uVar5;
  undefined1 auStack_78 [32];
  undefined8 uStack_58;
  undefined4 *puStack_50;
  undefined4 uStack_48;
  undefined4 uStack_38;
  undefined4 uStack_34;
  undefined4 uStack_30;
  undefined4 uStack_2c;
  ulonglong uStack_28;
  
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  uVar2 = 0;
  uStack_48 = 0;
  uVar3 = uVar2;
  uVar5 = uVar2;
  uStack_58 = param_1;
  puStack_50 = param_3;
  if (0 < *(int *)(param_2 + 0x58)) {
    do {
      uStack_38 = *puStack_50;
      uStack_34 = puStack_50[1];
      uStack_30 = puStack_50[2];
      uStack_2c = puStack_50[3];
      cVar1 = FUN_180704250(uStack_58,*(undefined8 *)(*(longlong *)(param_2 + 0x60) + 8 + uVar3),
                            &uStack_38);
      if (cVar1 == '\0') goto code_r0x000180704306;
      uVar4 = (int)uVar5 + 1;
      uVar3 = uVar3 + 8;
      uVar5 = (ulonglong)uVar4;
    } while ((int)uVar4 < *(int *)(param_2 + 0x58));
  }
  uVar3 = uVar2;
  if (0 < *(int *)(param_2 + 0x40)) {
    do {
      uStack_38 = *puStack_50;
      uStack_34 = puStack_50[1];
      uStack_30 = puStack_50[2];
      uStack_2c = puStack_50[3];
      cVar1 = FUN_180703be0(uStack_58,*(undefined8 *)(uVar3 + 8 + *(longlong *)(param_2 + 0x48)),
                            &uStack_38);
      if (cVar1 == '\0') break;
      uVar4 = (int)uVar2 + 1;
      uVar2 = (ulonglong)uVar4;
      uVar3 = uVar3 + 8;
    } while ((int)uVar4 < *(int *)(param_2 + 0x40));
  }
code_r0x000180704306:
  FUN_180745b60(uStack_28 ^ (ulonglong)auStack_78);
  return;
}

