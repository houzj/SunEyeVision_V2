
undefined8 FUN_18000fedc(undefined8 param_1,int *param_2)

{
  int iVar1;
  int iVar2;
  undefined8 uVar3;
  
  iVar1 = func_0x00018000dd54(param_2);
  iVar1 = iVar1 % 0x1c;
  if (*param_2 < 2) {
    FUN_180010e6c(param_1,1);
    iVar1 = 1;
  }
  else {
    uVar3 = FUN_18000d8ec(param_1,*param_2 * 0x1c + -0x1d + iVar1);
    if ((int)uVar3 != 0) {
      return uVar3;
    }
  }
  iVar1 = iVar1 + -1;
  while( true ) {
    if (0x1b < iVar1) {
      return 0;
    }
    uVar3 = FUN_1800101e0(param_1,param_1);
    if ((int)uVar3 != 0) break;
    iVar2 = func_0x00018000dc30(param_1,param_2);
    if ((iVar2 != -1) && (uVar3 = FUN_180012a44(param_1,param_2,param_1), (int)uVar3 != 0)) {
      return uVar3;
    }
    iVar1 = iVar1 + 1;
  }
  return uVar3;
}

