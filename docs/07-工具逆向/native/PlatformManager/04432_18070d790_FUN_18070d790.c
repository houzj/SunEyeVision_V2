
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18070d790(longlong param_1,undefined8 param_2,byte *param_3)

{
  uint uVar1;
  longlong *plVar2;
  undefined8 uVar3;
  byte bVar4;
  uint uVar5;
  byte *pbVar6;
  uint uVar7;
  undefined1 auStack_48 [32];
  undefined4 uStack_28;
  ulonglong uStack_20;
  
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_48;
  uVar7 = 0;
  uStack_28 = 0;
  uVar1 = *(uint *)(param_1 + 0x20);
  if (uVar1 != 0) {
    do {
      plVar2 = *(longlong **)(*(longlong *)(param_1 + 0x28) + 8 + (longlong)(int)uVar7 * 8);
      *param_3 = 0x12;
      uVar5 = *(uint *)((longlong)plVar2 + 0x14);
      while( true ) {
        pbVar6 = param_3 + 1;
        bVar4 = (byte)uVar5;
        if (uVar5 < 0x80) break;
        uVar5 = uVar5 >> 7;
        *pbVar6 = bVar4 | 0x80;
        param_3 = pbVar6;
      }
      *pbVar6 = bVar4;
      param_3 = (byte *)(**(code **)(*plVar2 + 0x78))(plVar2,0,param_3 + 2);
      uVar7 = uVar7 + 1;
    } while (uVar7 < uVar1);
  }
  if ((*(uint *)(param_1 + 0x10) >> 1 & 1) != 0) {
    uVar3 = *(undefined8 *)(param_1 + 0x30);
    *param_3 = 0x1a;
    param_3 = (byte *)FUN_1806f8b90(uVar3,param_3 + 1);
  }
  if ((*(uint *)(param_1 + 0x10) >> 2 & 1) != 0) {
    uVar3 = *(undefined8 *)(param_1 + 0x38);
    *param_3 = 0x20;
    param_3 = (byte *)func_0x0001806f8d30(uVar3,param_3 + 1);
  }
  if ((*(uint *)(param_1 + 0x10) >> 3 & 1) != 0) {
    uVar3 = *(undefined8 *)(param_1 + 0x40);
    *param_3 = 0x28;
    param_3 = (byte *)func_0x0001806f8d30(uVar3,param_3 + 1);
  }
  pbVar6 = param_3;
  if ((*(uint *)(param_1 + 0x10) >> 4 & 1) != 0) {
    uVar3 = *(undefined8 *)(param_1 + 0x48);
    *param_3 = 0x31;
    pbVar6 = param_3 + 9;
    *(undefined8 *)(param_3 + 1) = uVar3;
  }
  if ((*(uint *)(param_1 + 0x10) >> 5 & 1) != 0) {
    uVar3 = *(undefined8 *)(param_1 + 0x50);
    *pbVar6 = 0x3a;
    pbVar6 = (byte *)FUN_1806f8b90(uVar3,pbVar6 + 1);
  }
  if ((*(uint *)(param_1 + 0x10) >> 6 & 1) != 0) {
    uVar3 = *(undefined8 *)(param_1 + 0x58);
    *pbVar6 = 0x42;
    pbVar6 = (byte *)FUN_1806f8b90(uVar3,pbVar6 + 1);
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    FUN_1806f3c90(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe,pbVar6);
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_48);
  return;
}

