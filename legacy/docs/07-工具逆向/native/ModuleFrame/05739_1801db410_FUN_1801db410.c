
byte * FUN_1801db410(int param_1,longlong *param_2,undefined1 param_3,byte *param_4)

{
  byte *pbVar1;
  uint uVar2;
  
  for (uVar2 = param_1 * 8 | 3; 0x7f < uVar2; uVar2 = uVar2 >> 7) {
    *param_4 = (byte)uVar2 | 0x80;
    param_4 = param_4 + 1;
  }
  *param_4 = (byte)uVar2;
  pbVar1 = (byte *)(**(code **)(*param_2 + 0x78))(param_2,param_3,param_4 + 1);
  for (uVar2 = param_1 * 8 | 4; 0x7f < uVar2; uVar2 = uVar2 >> 7) {
    *pbVar1 = (byte)uVar2 | 0x80;
    pbVar1 = pbVar1 + 1;
  }
  *pbVar1 = (byte)uVar2;
  return pbVar1 + 1;
}

