
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806ca400(longlong param_1,longlong param_2,longlong param_3,undefined8 *param_4)

{
  longlong lVar1;
  undefined8 uVar2;
  int iVar3;
  undefined1 auStack_88 [32];
  undefined8 *puStack_68;
  undefined4 *puStack_60;
  undefined4 auStack_58 [2];
  undefined8 *puStack_50;
  undefined4 uStack_48;
  ulonglong uStack_40;
  
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  uStack_48 = 0;
  if (param_3 == 0) {
    uVar2 = *(undefined8 *)(*(longlong *)(param_1 + 0x58) + 8);
  }
  else {
    uVar2 = *(undefined8 *)(param_3 + 8);
  }
  lVar1 = FUN_1806ca240(*(undefined8 *)(param_1 + 8),uVar2);
  if (*(longlong *)(lVar1 + 0x10) != 0) {
    FUN_180581f70(lVar1,1,0x2e);
  }
  FUN_180581d00(lVar1,*(undefined8 *)(param_2 + 0x18),0,0xffffffffffffffff);
  FUN_1806de590(param_1,*(undefined8 *)(param_2 + 0x18),lVar1,param_2);
  uVar2 = FUN_1806ca240(*(undefined8 *)(param_1 + 8),*(undefined8 *)(param_2 + 0x18));
  param_4[1] = lVar1;
  *param_4 = uVar2;
  uVar2 = *(undefined8 *)(param_1 + 0x58);
  param_4[3] = param_3;
  param_4[2] = uVar2;
  *(undefined2 *)(param_4 + 5) = 0;
  if (*(int *)(param_2 + 0x28) == 0) {
    puStack_68 = (undefined8 *)&UNK_1807662c8;
    FUN_1806c8860(param_1,lVar1,param_2,0);
  }
  *(undefined4 *)((longlong)param_4 + 0x2c) = *(undefined4 *)(param_2 + 0x28);
  uVar2 = FUN_1806ca010(*(undefined8 *)(param_1 + 8),*(int *)(param_2 + 0x28) * 0x28);
  iVar3 = 0;
  param_4[6] = uVar2;
  if (0 < *(int *)(param_2 + 0x28)) {
    lVar1 = 0;
    do {
      FUN_1806ca5d0(param_1,*(undefined8 *)(lVar1 + 8 + *(longlong *)(param_2 + 0x30)),param_4,
                    param_4[6] + (longlong)iVar3 * 0x28);
      iVar3 = iVar3 + 1;
      lVar1 = lVar1 + 8;
    } while (iVar3 < *(int *)(param_2 + 0x28));
  }
  if ((*(uint *)(param_2 + 0x10) >> 2 & 1) == 0) {
    param_4[4] = 0;
  }
  else {
    lVar1 = *(longlong *)(param_2 + 0x38);
    if (lVar1 == 0) {
      lVar1 = *(longlong *)(lRam000000018085ced8 + 0x38);
    }
    puStack_68 = param_4;
    FUN_1806c1050(param_1,param_4[1],param_4[1],lVar1);
  }
  puStack_60 = auStack_58;
  auStack_58[0] = 4;
  puStack_68 = (undefined8 *)param_2;
  puStack_50 = param_4;
  FUN_1806c96c0(param_1,param_4[1],param_3,*param_4);
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_88);
  return;
}

