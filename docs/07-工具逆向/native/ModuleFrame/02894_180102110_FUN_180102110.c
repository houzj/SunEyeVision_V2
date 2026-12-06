
byte * FUN_180102110(undefined8 param_1,byte *param_2)

{
  byte bVar1;
  byte *pbVar2;
  int iVar3;
  
  if (((param_2 != (byte *)0x0) && (bVar1 = *param_2, bVar1 != 0)) &&
     ((0x7f < bVar1 ||
      (((iVar3 = isalpha((uint)bVar1), iVar3 != 0 || (bVar1 == 0x3a)) || (bVar1 == 0x5f)))))) {
    bVar1 = param_2[1];
    pbVar2 = param_2;
    while ((pbVar2 = pbVar2 + 1, bVar1 != 0 &&
           (((0x7f < bVar1 || (iVar3 = isalpha((uint)bVar1), iVar3 != 0)) ||
            (((bVar1 == 0x3a || ((bVar1 == 0x5f || (iVar3 = isdigit((uint)bVar1), iVar3 != 0)))) ||
             ((byte)(bVar1 - 0x2d) < 2))))))) {
      bVar1 = pbVar2[1];
    }
    FUN_180101d80(param_1,param_2,pbVar2,0);
    return pbVar2;
  }
  return (byte *)0x0;
}

