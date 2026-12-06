
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806f8c00(undefined8 param_1,uint param_2)

{
  byte *pbVar1;
  undefined1 auStack_38 [32];
  byte abStack_18 [8];
  ulonglong uStack_10;
  
  uStack_10 = _DAT_1808559e0 ^ (ulonglong)auStack_38;
  pbVar1 = abStack_18;
  for (; 0x7f < param_2; param_2 = param_2 >> 7) {
    *pbVar1 = (byte)param_2 | 0x80;
    pbVar1 = pbVar1 + 1;
  }
  *pbVar1 = (byte)param_2;
  FUN_1806f8ae0(param_1,abStack_18,((int)pbVar1 - (int)abStack_18) + 1);
  FUN_180745b60(uStack_10 ^ (ulonglong)auStack_38);
  return;
}

