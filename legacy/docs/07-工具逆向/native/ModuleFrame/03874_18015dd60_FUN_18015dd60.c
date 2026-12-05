
undefined8
FUN_18015dd60(undefined8 param_1,longlong param_2,int param_3,undefined8 param_4,undefined8 param_5,
             undefined4 param_6)

{
  byte bVar1;
  byte bVar2;
  int iVar3;
  __time64_t _Var4;
  longlong lVar5;
  longlong lVar6;
  byte *pbVar7;
  byte local_28 [16];
  
  if (param_3 < 0xc) {
    return 0;
  }
  DAT_1802b1480 = DAT_1802b1480 + 1;
  if (DAT_1802b1480 == 1) {
    _Var4 = _time64((__time64_t *)0x0);
    srand((uint)_Var4 ^ 0xbb40e64e);
  }
  FUN_18015df20(param_1,param_4,param_5);
  lVar5 = 0;
  lVar6 = lVar5;
  do {
    iVar3 = rand();
    bVar2 = (byte)(iVar3 >> 7);
    bVar1 = FUN_18015f730(param_4,param_5);
    FUN_180161210();
    local_28[lVar6] = bVar2 ^ bVar1;
    lVar6 = lVar6 + 1;
  } while (lVar6 < 10);
  FUN_18015df20(param_1,param_4,param_5);
  do {
    bVar2 = FUN_18015f730(param_4,param_5);
    pbVar7 = local_28 + lVar5;
    bVar1 = *pbVar7;
    FUN_180161210();
    lVar5 = lVar5 + 1;
    pbVar7[param_2 - (longlong)local_28] = bVar1 ^ bVar2;
  } while (lVar5 < 10);
  bVar1 = FUN_18015f730(param_4,param_5);
  FUN_180161210();
  *(byte *)(param_2 + 10) = (byte)((uint)param_6 >> 0x10) ^ bVar1;
  bVar1 = FUN_18015f730(param_4,param_5);
  FUN_180161210();
  *(byte *)(param_2 + 0xb) = (byte)((uint)param_6 >> 0x18) ^ bVar1;
  return 0xc;
}

