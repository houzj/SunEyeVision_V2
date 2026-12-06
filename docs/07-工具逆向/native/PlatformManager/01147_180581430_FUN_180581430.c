
undefined4 FUN_180581430(ulonglong param_1)

{
  char cVar1;
  undefined4 uVar2;
  ulonglong auStackX_8 [4];
  
  auStackX_8[0] = param_1 & 0xffffffff00000000;
  cVar1 = FUN_180581310(param_1,auStackX_8);
  uVar2 = 0xe0000206;
  if (cVar1 != '\0') {
    uVar2 = (undefined4)auStackX_8[0];
  }
  return uVar2;
}

