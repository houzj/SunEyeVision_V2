
byte * FUN_1801c6db0(int param_1,char param_2,byte *param_3)

{
  uint uVar1;
  byte *pbVar2;
  bool bVar3;
  
  for (uVar1 = param_1 * 8; 0x7f < uVar1; uVar1 = uVar1 >> 7) {
    *param_3 = (byte)uVar1 | 0x80;
    param_3 = param_3 + 1;
  }
  bVar3 = param_2 != '\0';
  *param_3 = (byte)uVar1;
  pbVar2 = param_3 + 1;
  if (0x7fU < bVar3) {
    pbVar2 = param_3 + 2;
    param_3[1] = bVar3 | 0x80;
  }
  *pbVar2 = 0x7fU >= bVar3 && bVar3;
  return pbVar2 + 1;
}

