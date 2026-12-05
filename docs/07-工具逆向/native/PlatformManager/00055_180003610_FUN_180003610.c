
void FUN_180003610(longlong param_1)

{
  undefined4 uVar1;
  byte bVar2;
  byte bVar3;
  byte *pbVar4;
  undefined1 uVar5;
  longlong lVar6;
  undefined1 uStackX_11;
  undefined1 uStackX_12;
  undefined1 uStackX_13;
  
  lVar6 = 4;
  pbVar4 = (byte *)(param_1 + 2);
  do {
    uVar1 = *(undefined4 *)(pbVar4 + -2);
    uVar5 = (undefined1)uVar1;
    uStackX_13 = (undefined1)((uint)uVar1 >> 0x18);
    bVar2 = func_0x000180003508(9,uStackX_13);
    uStackX_12 = (undefined1)((uint)uVar1 >> 0x10);
    bVar3 = func_0x000180003508(0xd,uStackX_12);
    uStackX_11 = (undefined1)((uint)uVar1 >> 8);
    bVar2 = bVar2 ^ bVar3;
    bVar3 = func_0x000180003508(0xb,uStackX_11);
    bVar2 = bVar2 ^ bVar3;
    bVar3 = func_0x000180003508(0xe,uVar5);
    pbVar4[-2] = bVar2 ^ bVar3;
    bVar2 = func_0x000180003508(0xd,uStackX_13);
    bVar3 = func_0x000180003508(0xb,uStackX_12);
    bVar2 = bVar2 ^ bVar3;
    bVar3 = func_0x000180003508(0xe,uStackX_11);
    bVar2 = bVar2 ^ bVar3;
    bVar3 = func_0x000180003508(9,uVar5);
    pbVar4[-1] = bVar2 ^ bVar3;
    bVar2 = func_0x000180003508(0xb,uStackX_13);
    bVar3 = func_0x000180003508(0xe,uStackX_12);
    bVar2 = bVar2 ^ bVar3;
    bVar3 = func_0x000180003508(9,uStackX_11);
    bVar2 = bVar2 ^ bVar3;
    bVar3 = func_0x000180003508(0xd,uVar5);
    *pbVar4 = bVar2 ^ bVar3;
    bVar2 = func_0x000180003508(0xe,uStackX_13);
    bVar3 = func_0x000180003508(9,uStackX_12);
    bVar2 = bVar2 ^ bVar3;
    bVar3 = func_0x000180003508(0xd,uStackX_11);
    bVar2 = bVar2 ^ bVar3;
    bVar3 = func_0x000180003508(0xb,uVar5);
    lVar6 = lVar6 + -1;
    pbVar4[1] = bVar2 ^ bVar3;
    pbVar4 = pbVar4 + 4;
  } while (lVar6 != 0);
  return;
}

