
void FUN_18000d988(longlong param_1,longlong param_2,longlong param_3)

{
  int iVar1;
  int iVar2;
  int iVar3;
  longlong lVar4;
  
  iVar1 = *(int *)(param_1 + 8);
  iVar2 = *(int *)(param_2 + 8);
  if (iVar1 == iVar2) {
    *(int *)(param_3 + 8) = iVar1;
    FUN_180012064();
  }
  else {
    iVar3 = func_0x00018000dc30();
    if (iVar3 == -1) {
      *(int *)(param_3 + 8) = iVar2;
      lVar4 = param_2;
      param_2 = param_1;
    }
    else {
      *(int *)(param_3 + 8) = iVar1;
      lVar4 = param_1;
    }
    FUN_180012a44(lVar4,param_2,param_3);
  }
  return;
}

