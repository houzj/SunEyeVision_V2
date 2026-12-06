
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

byte * FUN_180575230(longlong param_1,undefined8 param_2,byte *param_3)

{
  longlong *plVar1;
  undefined8 uVar2;
  byte bVar3;
  int iVar4;
  undefined8 *puVar5;
  byte *pbVar6;
  uint uVar7;
  longlong lVar8;
  int iVar9;
  int *piVar10;
  undefined1 auStack_58 [32];
  undefined4 uStack_38;
  undefined8 *puStack_30;
  ulonglong uStack_28;
  
  if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
    plVar1 = *(longlong **)(param_1 + 0x18);
    *param_3 = 10;
    uVar7 = *(uint *)((longlong)plVar1 + 0x14);
    while( true ) {
      pbVar6 = param_3 + 1;
      bVar3 = (byte)uVar7;
      if (uVar7 < 0x80) break;
      uVar7 = uVar7 >> 7;
      *pbVar6 = bVar3 | 0x80;
      param_3 = pbVar6;
    }
    *pbVar6 = bVar3;
    puStack_30 = (undefined8 *)&UNK_180575285;
    param_3 = (byte *)(**(code **)(*plVar1 + 0x78))(plVar1,0,param_3 + 2);
  }
  if ((*(uint *)(param_1 + 0x10) >> 1 & 1) != 0) {
    uVar2 = *(undefined8 *)(param_1 + 0x20);
    *param_3 = 0x52;
    puStack_30 = (undefined8 *)&UNK_1805752a1;
    param_3 = (byte *)FUN_1806f8b90(uVar2,param_3 + 1);
  }
  if ((*(byte *)(param_1 + 8) & 1) == 0) {
    return param_3;
  }
  puVar5 = (undefined8 *)(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe);
  uStack_28 = _DAT_1808559e0 ^ (ulonglong)auStack_58;
  iVar9 = 0;
  uStack_38 = 0;
  puStack_30 = puVar5;
  iVar4 = func_0x0001806e3770();
  if (0 < iVar4) {
    lVar8 = 0;
    do {
      piVar10 = (int *)(*(longlong *)*puVar5 + lVar8);
      iVar4 = piVar10[1];
      if (iVar4 == 0) {
        uVar2 = *(undefined8 *)(piVar10 + 2);
        for (uVar7 = *piVar10 << 3; 0x7f < uVar7; uVar7 = uVar7 >> 7) {
          *param_3 = (byte)uVar7 | 0x80;
          param_3 = param_3 + 1;
        }
        *param_3 = (byte)uVar7;
        param_3 = (byte *)func_0x0001806f8d30(uVar2,param_3 + 1);
      }
      else if (iVar4 == 1) {
        iVar4 = piVar10[2];
        for (uVar7 = *piVar10 << 3 | 5; 0x7f < uVar7; uVar7 = uVar7 >> 7) {
          *param_3 = (byte)uVar7 | 0x80;
          param_3 = param_3 + 1;
        }
        *param_3 = (byte)uVar7;
        *(int *)(param_3 + 1) = iVar4;
        param_3 = param_3 + 5;
      }
      else if (iVar4 == 2) {
        uVar2 = *(undefined8 *)(piVar10 + 2);
        for (uVar7 = *piVar10 << 3 | 1; 0x7f < uVar7; uVar7 = uVar7 >> 7) {
          *param_3 = (byte)uVar7 | 0x80;
          param_3 = param_3 + 1;
        }
        *param_3 = (byte)uVar7;
        *(undefined8 *)(param_3 + 1) = uVar2;
        param_3 = param_3 + 9;
      }
      else if (iVar4 == 3) {
        uVar2 = *(undefined8 *)(piVar10 + 2);
        for (uVar7 = *piVar10 << 3 | 2; 0x7f < uVar7; uVar7 = uVar7 >> 7) {
          *param_3 = (byte)uVar7 | 0x80;
          param_3 = param_3 + 1;
        }
        *param_3 = (byte)uVar7;
        param_3 = (byte *)FUN_1806f8b90(uVar2,param_3 + 1);
      }
      else if (iVar4 == 4) {
        for (uVar7 = *piVar10 << 3 | 3; 0x7f < uVar7; uVar7 = uVar7 >> 7) {
          *param_3 = (byte)uVar7 | 0x80;
          param_3 = param_3 + 1;
        }
        *param_3 = (byte)uVar7;
        param_3 = (byte *)FUN_1806f3c90(*(undefined8 *)(piVar10 + 2),param_3 + 1);
        for (uVar7 = *piVar10 << 3 | 4; 0x7f < uVar7; uVar7 = uVar7 >> 7) {
          *param_3 = (byte)uVar7 | 0x80;
          param_3 = param_3 + 1;
        }
        *param_3 = (byte)uVar7;
        param_3 = param_3 + 1;
      }
      puVar5 = puStack_30;
      iVar9 = iVar9 + 1;
      lVar8 = lVar8 + 0x10;
      iVar4 = func_0x0001806e3770(puStack_30);
    } while (iVar9 < iVar4);
  }
  pbVar6 = (byte *)FUN_180745b60(uStack_28 ^ (ulonglong)auStack_58);
  return pbVar6;
}

