
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18070c000(longlong param_1,undefined8 param_2,byte *param_3)

{
  uint uVar1;
  undefined8 uVar2;
  longlong *plVar3;
  byte *pbVar4;
  byte bVar5;
  uint uVar6;
  uint uVar7;
  undefined1 auStack_48 [32];
  undefined4 uStack_28;
  ulonglong uStack_20;
  
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_48;
  uVar7 = 0;
  uStack_28 = 0;
  if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
    uVar2 = *(undefined8 *)(param_1 + 0x18);
    *param_3 = 10;
    param_3 = (byte *)FUN_1806f8b90(uVar2,param_3 + 1);
  }
  uVar1 = *(uint *)(param_1 + 0x28);
  if (uVar1 != 0) {
    do {
      plVar3 = *(longlong **)(*(longlong *)(param_1 + 0x30) + 8 + (longlong)(int)uVar7 * 8);
      *param_3 = 0x12;
      uVar6 = *(uint *)((longlong)plVar3 + 0x14);
      while( true ) {
        pbVar4 = param_3 + 1;
        bVar5 = (byte)uVar6;
        if (uVar6 < 0x80) break;
        uVar6 = uVar6 >> 7;
        *pbVar4 = bVar5 | 0x80;
        param_3 = pbVar4;
      }
      *pbVar4 = bVar5;
      param_3 = (byte *)(**(code **)(*plVar3 + 0x78))(plVar3,0,param_3 + 2);
      uVar7 = uVar7 + 1;
    } while (uVar7 < uVar1);
  }
  if ((*(uint *)(param_1 + 0x10) >> 2 & 1) != 0) {
    plVar3 = *(longlong **)(param_1 + 0x38);
    *param_3 = 0x1a;
    uVar7 = *(uint *)((longlong)plVar3 + 0x2c);
    while( true ) {
      pbVar4 = param_3 + 1;
      bVar5 = (byte)uVar7;
      if (uVar7 < 0x80) break;
      uVar7 = uVar7 >> 7;
      *pbVar4 = bVar5 | 0x80;
      param_3 = pbVar4;
    }
    *pbVar4 = bVar5;
    param_3 = (byte *)(**(code **)(*plVar3 + 0x78))(plVar3,0,param_3 + 2);
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    FUN_1806f3c90(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe,param_3);
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_48);
  return;
}

