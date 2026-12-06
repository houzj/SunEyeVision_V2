
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806ce6a0(longlong param_1,longlong param_2,undefined8 param_3,undefined8 *param_4)

{
  longlong lVar1;
  undefined8 uVar2;
  int iVar3;
  undefined1 auStack_78 [32];
  undefined8 *puStack_58;
  undefined4 *puStack_50;
  undefined4 auStack_48 [2];
  undefined8 *puStack_40;
  undefined4 uStack_38;
  ulonglong uStack_30;
  
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_78;
  uStack_38 = 0;
  lVar1 = FUN_1806ca240(*(undefined8 *)(param_1 + 8),
                        *(undefined8 *)(*(longlong *)(param_1 + 0x58) + 8));
  if (*(longlong *)(lVar1 + 0x10) != 0) {
    FUN_180581f70(lVar1,1,0x2e);
  }
  FUN_180581d00(lVar1,*(undefined8 *)(param_2 + 0x18),0,0xffffffffffffffff);
  FUN_1806de590(param_1,*(undefined8 *)(param_2 + 0x18),lVar1,param_2);
  uVar2 = FUN_1806ca240(*(undefined8 *)(param_1 + 8),*(undefined8 *)(param_2 + 0x18));
  param_4[1] = lVar1;
  *param_4 = uVar2;
  param_4[2] = *(undefined8 *)(param_1 + 0x58);
  *(undefined4 *)(param_4 + 4) = *(undefined4 *)(param_2 + 0x28);
  uVar2 = FUN_1806ca010(*(undefined8 *)(param_1 + 8),*(int *)(param_2 + 0x28) * 0x38);
  iVar3 = 0;
  param_4[5] = uVar2;
  if (0 < *(int *)(param_2 + 0x28)) {
    lVar1 = 0;
    do {
      FUN_1806ce330(param_1,*(undefined8 *)(*(longlong *)(param_2 + 0x30) + 8 + lVar1),param_4,
                    (longlong)iVar3 * 0x38 + param_4[5]);
      iVar3 = iVar3 + 1;
      lVar1 = lVar1 + 8;
    } while (iVar3 < *(int *)(param_2 + 0x28));
  }
  if ((*(uint *)(param_2 + 0x10) >> 2 & 1) == 0) {
    param_4[3] = 0;
  }
  else {
    lVar1 = *(longlong *)(param_2 + 0x38);
    if (lVar1 == 0) {
      lVar1 = *(longlong *)(lRam000000018085cf20 + 0x38);
    }
    puStack_58 = param_4;
    FUN_1806c1890(param_1,param_4[1],param_4[1],lVar1);
  }
  puStack_50 = auStack_48;
  auStack_48[0] = 6;
  puStack_58 = (undefined8 *)param_2;
  puStack_40 = param_4;
  FUN_1806c96c0(param_1,param_4[1],0,*param_4);
  FUN_180745b60(uStack_30 ^ (ulonglong)auStack_78);
  return;
}

