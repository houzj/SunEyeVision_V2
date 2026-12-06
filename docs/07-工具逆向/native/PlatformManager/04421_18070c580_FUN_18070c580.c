
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18070c580(longlong param_1,undefined8 param_2,byte *param_3)

{
  uint uVar1;
  longlong *plVar2;
  undefined8 uVar3;
  byte bVar4;
  uint uVar5;
  uint uVar6;
  byte *pbVar7;
  undefined1 auStack_48 [32];
  byte *pbStack_28;
  undefined4 uStack_18;
  ulonglong uStack_10;
  
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_48;
  uVar6 = 0;
  uStack_18 = 0;
  if ((*(byte *)(param_1 + 0x28) & 1) != 0) {
    param_3 = (byte *)func_0x000180718920(1,*(undefined4 *)(param_1 + 0x30));
  }
  if ((*(uint *)(param_1 + 0x28) >> 1 & 1) != 0) {
    param_3 = (byte *)func_0x000180718820(2,*(undefined1 *)(param_1 + 0x50));
  }
  if ((*(uint *)(param_1 + 0x28) >> 4 & 1) != 0) {
    param_3 = (byte *)func_0x000180718820(3,*(undefined1 *)(param_1 + 0x52));
  }
  if ((*(uint *)(param_1 + 0x28) >> 3 & 1) != 0) {
    param_3 = (byte *)func_0x000180718820(5,*(undefined1 *)(param_1 + 0x51));
  }
  if ((*(uint *)(param_1 + 0x28) >> 2 & 1) != 0) {
    param_3 = (byte *)func_0x000180718920(6,*(undefined4 *)(param_1 + 0x34));
  }
  if ((*(uint *)(param_1 + 0x28) >> 5 & 1) != 0) {
    param_3 = (byte *)func_0x000180718820(10,*(undefined1 *)(param_1 + 0x53));
  }
  uVar1 = *(uint *)(param_1 + 0x40);
  if (uVar1 != 0) {
    do {
      plVar2 = *(longlong **)(*(longlong *)(param_1 + 0x48) + 8 + (longlong)(int)uVar6 * 8);
      uVar5 = 0x1f3a;
      do {
        pbVar7 = param_3;
        bVar4 = (byte)uVar5;
        uVar5 = uVar5 >> 7;
        *pbVar7 = bVar4 | 0x80;
        param_3 = pbVar7 + 1;
      } while (0x7f < uVar5);
      pbVar7[1] = (byte)uVar5;
      pbVar7 = pbVar7 + 2;
      for (uVar5 = *(uint *)((longlong)plVar2 + 0x14); 0x7f < uVar5; uVar5 = uVar5 >> 7) {
        *pbVar7 = (byte)uVar5 | 0x80;
        pbVar7 = pbVar7 + 1;
      }
      *pbVar7 = (byte)uVar5;
      param_3 = (byte *)(**(code **)(*plVar2 + 0x78))(plVar2,0,pbVar7 + 1);
      uVar6 = uVar6 + 1;
    } while (uVar6 < uVar1);
  }
  pbStack_28 = param_3;
  uVar3 = FUN_18072cfe0(param_1 + 8,1000,0x20000000,0);
  if ((*(byte *)(param_1 + 0x20) & 1) != 0) {
    FUN_1806f3c90(*(ulonglong *)(param_1 + 0x20) & 0xfffffffffffffffe,uVar3);
  }
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_48);
  return;
}

