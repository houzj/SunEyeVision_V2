
undefined1 FUN_1806f4430(undefined8 *param_1,undefined8 param_2)

{
  byte *pbVar1;
  char cVar2;
  uint uVar3;
  
  while( true ) {
    pbVar1 = (byte *)*param_1;
    uVar3 = 0;
    if ((pbVar1 < (byte *)param_1[1]) && (uVar3 = (uint)*pbVar1, *pbVar1 < 0x80)) {
      *param_1 = pbVar1 + 1;
    }
    else {
      uVar3 = FUN_1806f7cc0(param_1,uVar3);
    }
    *(uint *)(param_1 + 4) = uVar3;
    if ((uVar3 == 0) || (((byte)uVar3 & 7) == 4)) break;
    cVar2 = FUN_1806f41f0(param_1,uVar3,param_2);
    if (cVar2 == '\0') {
      return 0;
    }
  }
  return 1;
}

