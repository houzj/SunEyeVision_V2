
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18070bbc0(longlong param_1,undefined8 param_2,byte *param_3)

{
  undefined8 uVar1;
  longlong *plVar2;
  byte *pbVar3;
  byte bVar4;
  uint uVar5;
  uint uVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  undefined1 auStack_48 [32];
  undefined4 uStack_28;
  ulonglong uStack_20;
  
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_48;
  uVar8 = 0;
  uStack_28 = 0;
  if ((*(byte *)(param_1 + 0x10) & 1) != 0) {
    uVar1 = *(undefined8 *)(param_1 + 0x18);
    *param_3 = 10;
    param_3 = (byte *)FUN_1806f8b90(uVar1,param_3 + 1);
  }
  uVar6 = *(uint *)(param_1 + 0x28);
  uVar7 = uVar8;
  if (uVar6 != 0) {
    do {
      plVar2 = *(longlong **)(*(longlong *)(param_1 + 0x30) + 8 + (longlong)(int)uVar7 * 8);
      *param_3 = 0x12;
      uVar5 = *(uint *)((longlong)plVar2 + 0x14);
      while( true ) {
        pbVar3 = param_3 + 1;
        bVar4 = (byte)uVar5;
        if (uVar5 < 0x80) break;
        uVar5 = uVar5 >> 7;
        *pbVar3 = bVar4 | 0x80;
        param_3 = pbVar3;
      }
      *pbVar3 = bVar4;
      param_3 = (byte *)(**(code **)(*plVar2 + 0x78))(plVar2,0,param_3 + 2);
      uVar5 = (int)uVar7 + 1;
      uVar7 = (ulonglong)uVar5;
    } while (uVar5 < uVar6);
  }
  uVar6 = *(uint *)(param_1 + 0x58);
  uVar7 = uVar8;
  if (uVar6 != 0) {
    do {
      plVar2 = *(longlong **)(*(longlong *)(param_1 + 0x60) + 8 + (longlong)(int)uVar7 * 8);
      *param_3 = 0x1a;
      uVar5 = *(uint *)((longlong)plVar2 + 0x14);
      while( true ) {
        pbVar3 = param_3 + 1;
        bVar4 = (byte)uVar5;
        if (uVar5 < 0x80) break;
        uVar5 = uVar5 >> 7;
        *pbVar3 = bVar4 | 0x80;
        param_3 = pbVar3;
      }
      *pbVar3 = bVar4;
      param_3 = (byte *)(**(code **)(*plVar2 + 0x78))(plVar2,0,param_3 + 2);
      uVar5 = (int)uVar7 + 1;
      uVar7 = (ulonglong)uVar5;
    } while (uVar5 < uVar6);
  }
  uVar6 = *(uint *)(param_1 + 0x70);
  uVar7 = uVar8;
  if (uVar6 != 0) {
    do {
      plVar2 = *(longlong **)(*(longlong *)(param_1 + 0x78) + 8 + (longlong)(int)uVar7 * 8);
      *param_3 = 0x22;
      uVar5 = *(uint *)((longlong)plVar2 + 0x14);
      while( true ) {
        pbVar3 = param_3 + 1;
        bVar4 = (byte)uVar5;
        if (uVar5 < 0x80) break;
        uVar5 = uVar5 >> 7;
        *pbVar3 = bVar4 | 0x80;
        param_3 = pbVar3;
      }
      *pbVar3 = bVar4;
      param_3 = (byte *)(**(code **)(*plVar2 + 0x78))(plVar2,0,param_3 + 2);
      uVar5 = (int)uVar7 + 1;
      uVar7 = (ulonglong)uVar5;
    } while (uVar5 < uVar6);
  }
  uVar6 = *(uint *)(param_1 + 0x88);
  uVar7 = uVar8;
  if (uVar6 != 0) {
    do {
      plVar2 = *(longlong **)(*(longlong *)(param_1 + 0x90) + 8 + (longlong)(int)uVar7 * 8);
      *param_3 = 0x2a;
      uVar5 = *(uint *)((longlong)plVar2 + 0x14);
      while( true ) {
        pbVar3 = param_3 + 1;
        bVar4 = (byte)uVar5;
        if (uVar5 < 0x80) break;
        uVar5 = uVar5 >> 7;
        *pbVar3 = bVar4 | 0x80;
        param_3 = pbVar3;
      }
      *pbVar3 = bVar4;
      param_3 = (byte *)(**(code **)(*plVar2 + 0x78))(plVar2,0,param_3 + 2);
      uVar5 = (int)uVar7 + 1;
      uVar7 = (ulonglong)uVar5;
    } while (uVar5 < uVar6);
  }
  uVar6 = *(uint *)(param_1 + 0x40);
  uVar7 = uVar8;
  if (uVar6 != 0) {
    do {
      plVar2 = *(longlong **)(*(longlong *)(param_1 + 0x48) + 8 + (longlong)(int)uVar7 * 8);
      *param_3 = 0x32;
      uVar5 = *(uint *)((longlong)plVar2 + 0x14);
      while( true ) {
        pbVar3 = param_3 + 1;
        bVar4 = (byte)uVar5;
        if (uVar5 < 0x80) break;
        uVar5 = uVar5 >> 7;
        *pbVar3 = bVar4 | 0x80;
        param_3 = pbVar3;
      }
      *pbVar3 = bVar4;
      param_3 = (byte *)(**(code **)(*plVar2 + 0x78))(plVar2,0,param_3 + 2);
      uVar5 = (int)uVar7 + 1;
      uVar7 = (ulonglong)uVar5;
    } while (uVar5 < uVar6);
  }
  if ((*(uint *)(param_1 + 0x10) >> 7 & 1) != 0) {
    plVar2 = *(longlong **)(param_1 + 0xb0);
    *param_3 = 0x3a;
    uVar6 = *(uint *)((longlong)plVar2 + 0x2c);
    while( true ) {
      pbVar3 = param_3 + 1;
      bVar4 = (byte)uVar6;
      if (uVar6 < 0x80) break;
      uVar6 = uVar6 >> 7;
      *pbVar3 = bVar4 | 0x80;
      param_3 = pbVar3;
    }
    *pbVar3 = bVar4;
    param_3 = (byte *)(**(code **)(*plVar2 + 0x78))(plVar2,0,param_3 + 2);
  }
  uVar6 = *(uint *)(param_1 + 0xa0);
  uVar7 = uVar8;
  if (uVar6 != 0) {
    do {
      plVar2 = *(longlong **)(*(longlong *)(param_1 + 0xa8) + 8 + (longlong)(int)uVar7 * 8);
      *param_3 = 0x42;
      uVar5 = *(uint *)((longlong)plVar2 + 0x14);
      while( true ) {
        pbVar3 = param_3 + 1;
        bVar4 = (byte)uVar5;
        if (uVar5 < 0x80) break;
        uVar5 = uVar5 >> 7;
        *pbVar3 = bVar4 | 0x80;
        param_3 = pbVar3;
      }
      *pbVar3 = bVar4;
      param_3 = (byte *)(**(code **)(*plVar2 + 0x78))(plVar2,0,param_3 + 2);
      uVar5 = (int)uVar7 + 1;
      uVar7 = (ulonglong)uVar5;
    } while (uVar5 < uVar6);
  }
  uVar6 = *(uint *)(param_1 + 0xc0);
  uVar7 = uVar8;
  if (uVar6 != 0) {
    do {
      plVar2 = *(longlong **)(*(longlong *)(param_1 + 200) + 8 + (longlong)(int)uVar7 * 8);
      *param_3 = 0x4a;
      uVar5 = *(uint *)((longlong)plVar2 + 0x14);
      while( true ) {
        pbVar3 = param_3 + 1;
        bVar4 = (byte)uVar5;
        if (uVar5 < 0x80) break;
        uVar5 = uVar5 >> 7;
        *pbVar3 = bVar4 | 0x80;
        param_3 = pbVar3;
      }
      *pbVar3 = bVar4;
      param_3 = (byte *)(**(code **)(*plVar2 + 0x78))(plVar2,0,param_3 + 2);
      uVar5 = (int)uVar7 + 1;
      uVar7 = (ulonglong)uVar5;
    } while (uVar5 < uVar6);
  }
  uVar7 = uVar8;
  if (0 < *(int *)(param_1 + 0xd8)) {
    do {
      uVar1 = *(undefined8 *)(*(longlong *)(param_1 + 0xe0) + 8 + uVar8);
      *param_3 = 0x52;
      param_3 = (byte *)FUN_1806f8b90(uVar1,param_3 + 1);
      uVar6 = (int)uVar7 + 1;
      uVar8 = uVar8 + 8;
      uVar7 = (ulonglong)uVar6;
    } while ((int)uVar6 < *(int *)(param_1 + 0xd8));
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    FUN_1806f3c90(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe,param_3);
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_48);
  return;
}

