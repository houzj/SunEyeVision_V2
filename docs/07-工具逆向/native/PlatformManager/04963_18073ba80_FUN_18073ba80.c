
undefined8 FUN_18073ba80(undefined8 param_1,undefined8 param_2,undefined8 param_3,int param_4)

{
  int iVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  
  uVar2 = 0;
  uVar3 = uVar2;
  if (param_4 != 0) {
    if (param_4 == 1) {
      uVar3 = 1;
    }
    else {
      if (param_4 != 2) {
        return 0xffffffff;
      }
      uVar3 = 2;
    }
  }
  iVar1 = _fseeki64(param_2,param_3,uVar3);
  if (iVar1 != 0) {
    uVar2 = 0xffffffff;
  }
  return uVar2;
}

