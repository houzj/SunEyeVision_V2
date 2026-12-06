
void FUN_180003534(longlong param_1)

{
  undefined4 uVar1;
  byte bVar2;
  byte bVar3;
  byte *pbVar4;
  byte bVar5;
  longlong lVar6;
  byte bStackX_11;
  byte bStackX_12;
  byte bStackX_13;
  
  lVar6 = 4;
  pbVar4 = (byte *)(param_1 + 2);
  do {
    uVar1 = *(undefined4 *)(pbVar4 + -2);
    bVar5 = (byte)uVar1;
    bStackX_11 = (byte)((uint)uVar1 >> 8);
    bVar2 = func_0x000180003508(3,bStackX_11);
    bVar3 = func_0x000180003508(2,bVar5);
    bStackX_12 = (byte)((uint)uVar1 >> 0x10);
    bStackX_13 = (byte)((uint)uVar1 >> 0x18);
    pbVar4[-2] = bVar2 ^ bVar3 ^ bStackX_13 ^ bStackX_12;
    bVar2 = func_0x000180003508(3,bStackX_12);
    bVar3 = func_0x000180003508(2,bStackX_11);
    pbVar4[-1] = bVar2 ^ bVar3 ^ bStackX_13 ^ bVar5;
    bVar2 = func_0x000180003508(3,bStackX_13);
    bVar3 = func_0x000180003508(2,bStackX_12);
    *pbVar4 = bVar2 ^ bVar3 ^ bStackX_11 ^ bVar5;
    bVar2 = func_0x000180003508(2,bStackX_13);
    bVar3 = func_0x000180003508(3,bVar5);
    lVar6 = lVar6 + -1;
    pbVar4[1] = bVar2 ^ bVar3 ^ bStackX_12 ^ bStackX_11;
    pbVar4 = pbVar4 + 4;
  } while (lVar6 != 0);
  return;
}

