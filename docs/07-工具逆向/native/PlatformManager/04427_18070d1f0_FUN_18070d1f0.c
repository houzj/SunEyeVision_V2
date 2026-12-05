
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

byte * FUN_18070d1f0(longlong param_1,undefined8 param_2,byte *param_3)

{
  undefined8 uVar1;
  int iVar2;
  byte *pbVar3;
  undefined8 *puVar4;
  uint uVar5;
  longlong lVar6;
  int iVar7;
  int *piVar8;
  undefined1 auStack_58 [32];
  undefined4 uStack_38;
  undefined8 *puStack_30;
  ulonglong uStack_28;
  
  if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
    uVar1 = *(undefined8 *)(param_1 + 0x18);
    *param_3 = 10;
    puStack_30 = (undefined8 *)&UNK_18070d217;
    param_3 = (byte *)FUN_1806f8b90(uVar1,param_3 + 1);
  }
  if ((*(uint *)(param_1 + 0x10) >> 1 & 1) != 0) {
    uVar1 = *(undefined8 *)(param_1 + 0x20);
    *param_3 = 0x12;
    puStack_30 = (undefined8 *)&UNK_18070d233;
    param_3 = (byte *)FUN_1806f8b90(uVar1,param_3 + 1);
  }
  if ((*(uint *)(param_1 + 0x10) >> 2 & 1) != 0) {
    uVar1 = *(undefined8 *)(param_1 + 0x28);
    *param_3 = 0x1a;
    puStack_30 = (undefined8 *)&UNK_18070d250;
    param_3 = (byte *)FUN_1806f8b90(uVar1,param_3 + 1);
  }
  if ((*(uint *)(param_1 + 0x10) >> 3 & 1) != 0) {
    puStack_30 = (undefined8 *)&UNK_18070d270;
    param_3 = (byte *)func_0x000180705660(4,*(undefined8 *)(param_1 + 0x30),0,param_3);
  }
  if ((*(uint *)(param_1 + 0x10) >> 4 & 1) != 0) {
    puStack_30 = (undefined8 *)&UNK_18070d28e;
    param_3 = (byte *)func_0x000180718820(5,*(undefined1 *)(param_1 + 0x38),param_3);
  }
  if ((*(uint *)(param_1 + 0x10) >> 5 & 1) != 0) {
    puStack_30 = (undefined8 *)&UNK_18070d2ac;
    param_3 = (byte *)func_0x000180718820(6,*(undefined1 *)(param_1 + 0x39),param_3);
  }
  if ((*(byte *)(param_1 + 8) & 1) == 0) {
    return param_3;
  }
  puVar4 = (undefined8 *)(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe);
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_58;
  iVar7 = 0;
  uStack_38 = 0;
  puStack_30 = puVar4;
  iVar2 = func_0x0001806e3770();
  if (0 < iVar2) {
    lVar6 = 0;
    do {
      piVar8 = (int *)(*(longlong *)*puVar4 + lVar6);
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
      puVar4 = puStack_30;
      iVar7 = iVar7 + 1;
      lVar6 = lVar6 + 0x10;
      iVar2 = func_0x0001806e3770(puStack_30);
    } while (iVar7 < iVar2);
  }
  pbVar3 = (byte *)FUN_180745b60(uStack_28 ^ (ulonglong)auStack_58);
  return pbVar3;
}

