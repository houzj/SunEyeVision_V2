
undefined8
FUN_180738170(undefined8 param_1,longlong param_2,int param_3,undefined8 param_4,undefined8 param_5,
             undefined4 param_6)

{
  byte bVar1;
  byte bVar2;
  uint uVar3;
  int iVar4;
  longlong lVar5;
  longlong lVar6;
  byte *pbVar7;
  byte abStack_28 [16];
  
  if (param_3 < 0xc) {
    return 0;
  }
  iRam000000018085d1d8 = iRam000000018085d1d8 + 1;
  if (iRam000000018085d1d8 == 1) {
    uVar3 = _time64(0);
    srand(uVar3 ^ 0xbb40e64e);
  }
  FUN_180735a70(param_1,param_4,param_5);
  lVar5 = 0;
  lVar6 = lVar5;
  do {
    iVar4 = rand();
    bVar2 = (byte)(iVar4 >> 7);
    bVar1 = func_0x000180735a50(param_4,param_5);
    FUN_1807376b0();
    abStack_28[lVar6] = bVar2 ^ bVar1;
    lVar6 = lVar6 + 1;
  } while (lVar6 < 10);
  FUN_180735a70(param_1,param_4,param_5);
  do {
    bVar2 = func_0x000180735a50(param_4,param_5);
    pbVar7 = abStack_28 + lVar5;
    bVar1 = *pbVar7;
    FUN_1807376b0();
    lVar5 = lVar5 + 1;
    pbVar7[param_2 - (longlong)abStack_28] = bVar1 ^ bVar2;
  } while (lVar5 < 10);
  bVar1 = func_0x000180735a50(param_4,param_5);
  FUN_1807376b0();
  *(byte *)(param_2 + 10) = (byte)((uint)param_6 >> 0x10) ^ bVar1;
  bVar1 = func_0x000180735a50(param_4,param_5);
  FUN_1807376b0();
  *(byte *)(param_2 + 0xb) = (byte)((uint)param_6 >> 0x18) ^ bVar1;
  return 0xc;
}

