
byte * FUN_180001db0(int param_1,int param_2,byte *param_3)

{
  byte *pbVar1;
  byte bVar2;
  uint uVar3;
  
  for (uVar3 = param_1 * 8; 0x7f < uVar3; uVar3 = uVar3 >> 7) {
    *param_3 = (byte)uVar3 | 0x80;
    param_3 = param_3 + 1;
  }
  *param_3 = (byte)uVar3;
  uVar3 = param_2 >> 0x1f ^ param_2 * 2;
  while( true ) {
    pbVar1 = param_3 + 1;
    bVar2 = (byte)uVar3;
    if (uVar3 < 0x80) break;
    uVar3 = uVar3 >> 7;
    *pbVar1 = bVar2 | 0x80;
    param_3 = pbVar1;
  }
  *pbVar1 = bVar2;
  return param_3 + 2;
}

