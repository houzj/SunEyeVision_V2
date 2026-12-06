
byte * FUN_1806aea20(byte *param_1,undefined8 param_2)

{
  byte bVar1;
  int iVar2;
  byte *pbVar3;
  
  FUN_1806aba90(param_2,&UNK_1807c90ad,0);
  if (((param_1 == (byte *)0x0) || (bVar1 = *param_1, bVar1 == 0)) ||
     ((pbVar3 = param_1, bVar1 < 0x7f &&
      ((iVar2 = isalpha(bVar1), iVar2 == 0 && (*param_1 != 0x5f)))))) {
    return (byte *)0x0;
  }
  while (bVar1 = *pbVar3, bVar1 != 0) {
    if ((((bVar1 < 0x7f) && (iVar2 = isalnum(bVar1), iVar2 == 0)) &&
        ((0x32 < (byte)(*pbVar3 - 0x2d) ||
         ((0x4000000002003U >> ((longlong)(char)(*pbVar3 - 0x2d) & 0x3fU) & 1) == 0)))) ||
       (pbVar3 = pbVar3 + 1, pbVar3 == (byte *)0x0)) break;
  }
  if (0 < (longlong)pbVar3 - (longlong)param_1) {
    FUN_1806aba90(param_2,param_1);
  }
  return pbVar3;
}

