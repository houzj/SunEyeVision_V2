
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

byte * FUN_1805747e0(longlong param_1,undefined8 param_2,byte *param_3)

{
  undefined8 uVar1;
  int iVar2;
  undefined8 *puVar3;
  byte *pbVar4;
  uint uVar5;
  longlong lVar6;
  int iVar7;
  int *piVar8;
  undefined1 auStack_58 [32];
  undefined4 uStack_38;
  undefined8 *puStack_30;
  ulonglong uStack_28;
  
  if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
    puStack_30 = (undefined8 *)&UNK_180574803;
    param_3 = (byte *)func_0x000180571870(1,*(undefined4 *)(param_1 + 0x18));
  }
  if ((*(uint *)(param_1 + 0x10) >> 1 & 1) != 0) {
    puStack_30 = (undefined8 *)&UNK_18057481f;
    param_3 = (byte *)func_0x000180571870(2,*(undefined4 *)(param_1 + 0x1c),param_3);
  }
  if ((*(uint *)(param_1 + 0x10) >> 2 & 1) != 0) {
    uVar1 = *(undefined8 *)(param_1 + 0x20);
    *param_3 = 0x1a;
    puStack_30 = (undefined8 *)&UNK_18057483c;
    param_3 = (byte *)FUN_1806f8b90(uVar1,param_3 + 1);
  }
  if ((*(uint *)(param_1 + 0x10) >> 3 & 1) != 0) {
    uVar1 = *(undefined8 *)(param_1 + 0x28);
    *param_3 = 0x22;
    puStack_30 = (undefined8 *)&UNK_180574859;
    param_3 = (byte *)FUN_1806f8b90(uVar1,param_3 + 1);
  }
  if ((*(uint *)(param_1 + 0x10) >> 4 & 1) != 0) {
    uVar1 = *(undefined8 *)(param_1 + 0x30);
    *param_3 = 0x2a;
    puStack_30 = (undefined8 *)&UNK_180574876;
    param_3 = (byte *)FUN_1806f8b90(uVar1,param_3 + 1);
  }
  if ((*(uint *)(param_1 + 0x10) >> 5 & 1) != 0) {
    puStack_30 = (undefined8 *)&UNK_180574893;
    param_3 = (byte *)func_0x000180571870(6,*(undefined4 *)(param_1 + 0x40),param_3);
  }
  if ((*(uint *)(param_1 + 0x10) >> 6 & 1) != 0) {
    puStack_30 = (undefined8 *)&UNK_1805748b1;
    param_3 = (byte *)func_0x000180578870(0xf,*(undefined8 *)(param_1 + 0x38));
  }
  if ((*(byte *)(param_1 + 8) & 1) == 0) {
    return param_3;
  }
  puVar3 = (undefined8 *)(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe);
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_58;
  iVar7 = 0;
  uStack_38 = 0;
  puStack_30 = puVar3;
  iVar2 = func_0x0001806e3770();
  if (0 < iVar2) {
    lVar6 = 0;
    do {
      piVar8 = (int *)(*(longlong *)*puVar3 + lVar6);
      iVar2 = piVar8[1];
      if (iVar2 == 0) {
        uVar1 = *(undefined8 *)(piVar8 + 2);
        for (uVar5 = *piVar8 << 3; 0x7f < uVar5; uVar5 = uVar5 >> 7) {
          *param_3 = (byte)uVar5 | 0x80;
          param_3 = param_3 + 1;
        }
        *param_3 = (byte)uVar5;
        param_3 = (byte *)func_0x0001806f8d30(uVar1,param_3 + 1);
      }
      else if (iVar2 == 1) {
        iVar2 = piVar8[2];
        for (uVar5 = *piVar8 << 3 | 5; 0x7f < uVar5; uVar5 = uVar5 >> 7) {
          *param_3 = (byte)uVar5 | 0x80;
          param_3 = param_3 + 1;
        }
        *param_3 = (byte)uVar5;
        *(int *)(param_3 + 1) = iVar2;
        param_3 = param_3 + 5;
      }
      else if (iVar2 == 2) {
        uVar1 = *(undefined8 *)(piVar8 + 2);
        for (uVar5 = *piVar8 << 3 | 1; 0x7f < uVar5; uVar5 = uVar5 >> 7) {
          *param_3 = (byte)uVar5 | 0x80;
          param_3 = param_3 + 1;
        }
        *param_3 = (byte)uVar5;
        *(undefined8 *)(param_3 + 1) = uVar1;
        param_3 = param_3 + 9;
      }
      else if (iVar2 == 3) {
        uVar1 = *(undefined8 *)(piVar8 + 2);
        for (uVar5 = *piVar8 << 3 | 2; 0x7f < uVar5; uVar5 = uVar5 >> 7) {
          *param_3 = (byte)uVar5 | 0x80;
          param_3 = param_3 + 1;
        }
        *param_3 = (byte)uVar5;
        param_3 = (byte *)FUN_1806f8b90(uVar1,param_3 + 1);
      }
      else if (iVar2 == 4) {
        for (uVar5 = *piVar8 << 3 | 3; 0x7f < uVar5; uVar5 = uVar5 >> 7) {
          *param_3 = (byte)uVar5 | 0x80;
          param_3 = param_3 + 1;
        }
        *param_3 = (byte)uVar5;
        param_3 = (byte *)FUN_1806f3c90(*(undefined8 *)(piVar8 + 2),param_3 + 1);
        for (uVar5 = *piVar8 << 3 | 4; 0x7f < uVar5; uVar5 = uVar5 >> 7) {
          *param_3 = (byte)uVar5 | 0x80;
          param_3 = param_3 + 1;
        }
        *param_3 = (byte)uVar5;
        param_3 = param_3 + 1;
      }
      puVar3 = puStack_30;
      iVar7 = iVar7 + 1;
      lVar6 = lVar6 + 0x10;
      iVar2 = func_0x0001806e3770(puStack_30);
    } while (iVar7 < iVar2);
  }
  pbVar4 = (byte *)FUN_180745b60(uStack_28 ^ (ulonglong)auStack_58);
  return pbVar4;
}

