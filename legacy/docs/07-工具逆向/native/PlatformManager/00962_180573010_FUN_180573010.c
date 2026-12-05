
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180573010(longlong param_1,undefined8 param_2,byte *param_3)

{
  uint uVar1;
  longlong *plVar2;
  byte bVar3;
  byte *pbVar4;
  uint uVar5;
  uint uVar6;
  undefined1 auStack_48 [32];
  undefined4 uStack_28;
  ulonglong uStack_20;
  
  uStack_20 = _DAT_1808559e0 ^ (ulonglong)auStack_48;
  uVar6 = 0;
  uStack_28 = 0;
  uVar1 = *(uint *)(param_1 + 0x20);
  if (uVar1 != 0) {
    do {
      plVar2 = *(longlong **)(*(longlong *)(param_1 + 0x28) + 8 + (longlong)(int)uVar6 * 8);
      *param_3 = 10;
      uVar5 = *(uint *)((longlong)plVar2 + 0x14);
      while( true ) {
        pbVar4 = param_3 + 1;
        bVar3 = (byte)uVar5;
        if (uVar5 < 0x80) break;
        uVar5 = uVar5 >> 7;
        *pbVar4 = bVar3 | 0x80;
        param_3 = pbVar4;
      }
      *pbVar4 = bVar3;
      param_3 = (byte *)(**(code **)(*plVar2 + 0x78))(plVar2,0,param_3 + 2);
      uVar6 = uVar6 + 1;
    } while (uVar6 < uVar1);
  }
  if ((*(byte *)(param_1 + 8) & 1) != 0) {
    FUN_1806f3c90(*(ulonglong *)(param_1 + 8) & 0xfffffffffffffffe,param_3);
  }
  FUN_180745b60(uStack_20 ^ (ulonglong)auStack_48);
  return;
}

