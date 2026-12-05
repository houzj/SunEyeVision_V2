
undefined8 FUN_1806ef7b0(undefined8 *param_1,undefined8 param_2)

{
  byte *pbVar1;
  char cVar2;
  ulonglong uVar3;
  
  pbVar1 = (byte *)*param_1;
  uVar3 = 0;
  if ((pbVar1 < (byte *)param_1[1]) && (uVar3 = (ulonglong)*pbVar1, *pbVar1 < 0x80)) {
    *param_1 = pbVar1 + 1;
  }
  else {
    uVar3 = FUN_1806f7de0(param_1,uVar3);
    if ((longlong)uVar3 < 0) {
      return 0;
    }
  }
  cVar2 = FUN_1806ef6f0(param_1,param_2,uVar3);
  if (cVar2 == '\0') {
    return 0;
  }
  return 1;
}

