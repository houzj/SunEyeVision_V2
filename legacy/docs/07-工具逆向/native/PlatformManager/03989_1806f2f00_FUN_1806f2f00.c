
ulonglong FUN_1806f2f00(undefined8 *param_1,longlong *param_2)

{
  byte *pbVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  undefined4 uStackX_8;
  int iStackX_c;
  
  pbVar1 = (byte *)*param_1;
  if ((pbVar1 < (byte *)param_1[1]) && (uVar3 = (ulonglong)*pbVar1, *pbVar1 < 0x80)) {
    *param_1 = pbVar1 + 1;
  }
  else {
    uVar2 = FUN_1806f8450();
    uVar3 = uVar2 & 0xffffffff;
    if ((int)uVar2 < 0) goto code_r0x0001806f2f75;
  }
  uVar2 = FUN_1806f7660(param_1,&uStackX_8,uVar3);
  if (-1 < iStackX_c) {
    uVar2 = (**(code **)(*param_2 + 0x50))(param_2,param_1);
    if ((char)uVar2 != '\0') {
      uVar3 = FUN_1806f75f0(param_1,uStackX_8);
      return uVar3;
    }
  }
code_r0x0001806f2f75:
  return uVar2 & 0xffffffffffffff00;
}

