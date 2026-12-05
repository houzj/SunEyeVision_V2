
byte * FUN_180007740(int param_1,uint param_2,byte *param_3)

{
  byte bVar1;
  uint uVar2;
  
  for (uVar2 = param_1 * 8; 0x7f < uVar2; uVar2 = uVar2 >> 7) {
    *param_3 = (byte)uVar2 | 0x80;
    param_3 = param_3 + 1;
  }
  *param_3 = (byte)uVar2;
  while( true ) {
    param_3 = param_3 + 1;
    bVar1 = (byte)param_2;
    if (param_2 < 0x80) break;
    param_2 = param_2 >> 7;
    *param_3 = bVar1 | 0x80;
  }
  *param_3 = bVar1;
  return param_3 + 1;
}

