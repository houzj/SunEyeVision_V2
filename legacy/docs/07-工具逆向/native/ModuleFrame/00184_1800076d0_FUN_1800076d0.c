
byte * FUN_1800076d0(int param_1,uint param_2,byte *param_3)

{
  byte *pbVar1;
  uint uVar2;
  
  for (uVar2 = param_1 * 8; 0x7f < uVar2; uVar2 = uVar2 >> 7) {
    *param_3 = (byte)uVar2 | 0x80;
    param_3 = param_3 + 1;
  }
  *param_3 = (byte)uVar2;
  param_3 = param_3 + 1;
  if ((int)param_2 < 0) {
    pbVar1 = (byte *)thunk_FUN_1801a7420((longlong)(int)param_2,param_3);
    return pbVar1;
  }
  for (; 0x7f < param_2; param_2 = param_2 >> 7) {
    *param_3 = (byte)param_2 | 0x80;
    param_3 = param_3 + 1;
  }
  *param_3 = (byte)param_2;
  return param_3 + 1;
}

