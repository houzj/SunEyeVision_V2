
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18070cbf0(longlong param_1,undefined8 param_2,byte *param_3)

{
  uint uVar1;
  longlong *plVar2;
  byte *pbVar3;
  undefined8 uVar4;
  byte bVar5;
  uint uVar6;
  uint uVar7;
  ulonglong uVar8;
  undefined1 auStack_48 [32];
  byte *pbStack_28;
  undefined4 uStack_18;
  ulonglong uStack_10;
  
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_48;
  uVar7 = 0;
  uStack_18 = 0;
  if ((*(byte *)(param_1 + 0x28) & 1) != 0) {
    uVar4 = *(undefined8 *)(param_1 + 0x30);
    *param_3 = 10;
    param_3 = (byte *)FUN_1806f8b90(uVar4,param_3 + 1);
  }
  if ((*(uint *)(param_1 + 0x28) >> 1 & 1) != 0) {
    uVar4 = *(undefined8 *)(param_1 + 0x38);
    *param_3 = 0x42;
    param_3 = (byte *)FUN_1806f8b90(uVar4,param_3 + 1);
  }
  if ((*(uint *)(param_1 + 0x28) >> 5 & 1) != 0) {
    param_3 = (byte *)func_0x000180718920(9,*(undefined4 *)(param_1 + 0x44),param_3);
  }
  if ((*(uint *)(param_1 + 0x28) >> 2 & 1) != 0) {
    param_3 = (byte *)func_0x000180718820(10,*(undefined1 *)(param_1 + 0x40),param_3);
  }
  if ((*(uint *)(param_1 + 0x28) >> 6 & 1) != 0) {
    uVar4 = *(undefined8 *)(param_1 + 0x48);
    *param_3 = 0x5a;
    param_3 = (byte *)FUN_1806f8b90(uVar4,param_3 + 1);
  }
  if ((*(uint *)(param_1 + 0x28) >> 7 & 1) != 0) {
    param_3 = (byte *)func_0x000180718820(0x10,*(undefined1 *)(param_1 + 0x43),param_3);
  }
  if ((*(uint *)(param_1 + 0x28) >> 8 & 1) != 0) {
    param_3 = (byte *)func_0x000180718820(0x11,*(undefined1 *)(param_1 + 0x78),param_3);
  }
  if ((*(uint *)(param_1 + 0x28) >> 9 & 1) != 0) {
    param_3 = (byte *)func_0x000180718820(0x12,*(undefined1 *)(param_1 + 0x79),param_3);
  }
  if ((*(uint *)(param_1 + 0x28) >> 3 & 1) != 0) {
    param_3 = (byte *)func_0x000180718820(0x14,*(undefined1 *)(param_1 + 0x41),param_3);
  }
  if ((*(uint *)(param_1 + 0x28) >> 10 & 1) != 0) {
    param_3 = (byte *)func_0x000180718820(0x17,*(undefined1 *)(param_1 + 0x7a),param_3);
  }
  if ((*(uint *)(param_1 + 0x28) >> 4 & 1) != 0) {
    param_3 = (byte *)func_0x000180718820(0x1b,*(undefined1 *)(param_1 + 0x42),param_3);
  }
  if ((*(uint *)(param_1 + 0x28) >> 0xb & 1) != 0) {
    param_3 = (byte *)func_0x000180718820(0x1f,*(undefined1 *)(param_1 + 0x7b),param_3);
  }
  if ((*(uint *)(param_1 + 0x28) >> 0xc & 1) != 0) {
    uVar4 = *(undefined8 *)(param_1 + 0x50);
    uVar8 = 0x122;
    do {
      pbVar3 = param_3;
      bVar5 = (byte)uVar8;
      uVar8 = uVar8 >> 7;
      *pbVar3 = bVar5 | 0x80;
      param_3 = pbVar3 + 1;
    } while (0x7f < (uint)uVar8);
    pbVar3[1] = (byte)uVar8;
    param_3 = (byte *)FUN_1806f8b90(uVar4,pbVar3 + 2);
  }
  if ((*(uint *)(param_1 + 0x28) >> 0xd & 1) != 0) {
    uVar4 = *(undefined8 *)(param_1 + 0x58);
    uVar8 = 0x12a;
    do {
      pbVar3 = param_3;
      bVar5 = (byte)uVar8;
      uVar8 = uVar8 >> 7;
      *pbVar3 = bVar5 | 0x80;
      param_3 = pbVar3 + 1;
    } while (0x7f < (uint)uVar8);
    pbVar3[1] = (byte)uVar8;
    param_3 = (byte *)FUN_1806f8b90(uVar4,pbVar3 + 2);
  }
  uVar1 = *(uint *)(param_1 + 0x68);
  if (uVar1 != 0) {
    do {
      plVar2 = *(longlong **)(*(longlong *)(param_1 + 0x70) + 8 + (longlong)(int)uVar7 * 8);
      uVar6 = 0x1f3a;
      do {
        pbVar3 = param_3;
        bVar5 = (byte)uVar6;
        uVar6 = uVar6 >> 7;
        *pbVar3 = bVar5 | 0x80;
        param_3 = pbVar3 + 1;
      } while (0x7f < uVar6);
      pbVar3[1] = (byte)uVar6;
      pbVar3 = pbVar3 + 2;
      for (uVar6 = *(uint *)((longlong)plVar2 + 0x14); 0x7f < uVar6; uVar6 = uVar6 >> 7) {
        *pbVar3 = (byte)uVar6 | 0x80;
        pbVar3 = pbVar3 + 1;
      }
      *pbVar3 = (byte)uVar6;
      param_3 = (byte *)(**(code **)(*plVar2 + 0x78))(plVar2,0,pbVar3 + 1);
      uVar7 = uVar7 + 1;
    } while (uVar7 < uVar1);
  }
  pbStack_28 = param_3;
  uVar4 = FUN_18072cfe0(param_1 + 8,1000,0x20000000,0);
  if ((*(byte *)(param_1 + 0x20) & 1) != 0) {
    FUN_1806f3c90(*(ulonglong *)(param_1 + 0x20) & 0xfffffffffffffffe,uVar4);
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_48);
  return;
}

