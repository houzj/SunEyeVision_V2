
undefined8 FUN_180163d80(undefined8 param_1,FILE *param_2,longlong param_3,int param_4)

{
  int iVar1;
  undefined8 uVar2;
  
  uVar2 = 0;
  iVar1 = 0;
  if (param_4 != 0) {
    if (param_4 == 1) {
      iVar1 = 1;
    }
    else {
      if (param_4 != 2) {
        return 0xffffffff;
      }
      iVar1 = 2;
    }
  }
  iVar1 = _fseeki64(param_2,param_3,iVar1);
  if (iVar1 != 0) {
    uVar2 = 0xffffffff;
  }
  return uVar2;
}

