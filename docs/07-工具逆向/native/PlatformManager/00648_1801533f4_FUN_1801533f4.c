
undefined4 FUN_1801533f4(longlong param_1,longlong param_2,int *param_3,int param_4)

{
  undefined4 uVar1;
  int iVar2;
  longlong lVar3;
  
  uVar1 = 0;
  if (*param_3 == 0) {
    uVar1 = 0;
  }
  else if (param_1 == 0) {
    uVar1 = 0x13;
  }
  else if (((param_2 == 0) || (*param_3 < 1)) || (0x20000 < *param_3)) {
    uVar1 = 2;
  }
  else {
    lVar3 = func_0x000180746094((longlong)(param_4 + 0x200));
    if (lVar3 == 0) {
      uVar1 = 3;
    }
    else {
      iVar2 = FUN_1800c9880(param_1,param_2,lVar3,*param_3);
      if (iVar2 < 1) {
        uVar1 = 0x200000a;
      }
      else if (param_4 < iVar2) {
        uVar1 = 4;
      }
      else {
        func_0x000180746604(param_2,lVar3,(longlong)iVar2);
        *param_3 = iVar2;
      }
      func_0x00018074608e(lVar3);
    }
  }
  return uVar1;
}

