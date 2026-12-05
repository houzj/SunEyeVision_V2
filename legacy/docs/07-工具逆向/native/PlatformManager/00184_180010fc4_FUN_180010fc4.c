
void FUN_180010fc4(longlong param_1,longlong param_2,longlong param_3)

{
  int iVar1;
  int iVar2;
  longlong lVar3;
  
  iVar1 = *(int *)(param_1 + 8);
  if (iVar1 == *(int *)(param_2 + 8)) {
    iVar2 = func_0x00018000dc30();
    if (iVar2 == -1) {
      *(uint *)(param_3 + 8) = (uint)(iVar1 == 0);
      lVar3 = param_2;
    }
    else {
      *(int *)(param_3 + 8) = iVar1;
      lVar3 = param_1;
      param_1 = param_2;
    }
    FUN_180012a44(lVar3,param_1,param_3);
  }
  else {
    *(int *)(param_3 + 8) = iVar1;
    FUN_180012064();
  }
  return;
}

