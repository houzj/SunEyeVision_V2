
int FUN_180005d44(undefined4 *param_1,undefined4 *param_2)

{
  int iVar1;
  int iVar2;
  
  iVar1 = func_0x000180005cbc(*param_1);
  iVar2 = func_0x000180005cbc(*param_2);
  iVar1 = iVar1 - iVar2;
  if (iVar1 == 0) {
    iVar1 = param_1[5] - param_2[5];
  }
  return iVar1;
}

