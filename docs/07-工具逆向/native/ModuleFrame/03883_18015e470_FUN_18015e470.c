
int FUN_18015e470(undefined8 param_1,undefined8 param_2,int *param_3)

{
  int iVar1;
  int iVar2;
  int iVar3;
  int iVar4;
  int local_res20 [2];
  
  local_res20[0] = 0;
  iVar2 = FUN_180160130(param_1,param_2,local_res20);
  iVar1 = local_res20[0];
  if (iVar2 == 0) {
    iVar2 = FUN_180160130(param_1,param_2,local_res20);
  }
  iVar3 = local_res20[0] * 0x100;
  if (iVar2 == 0) {
    iVar2 = FUN_180160130(param_1,param_2,local_res20);
  }
  iVar4 = local_res20[0] * 0x10000;
  if ((iVar2 == 0) && (iVar2 = FUN_180160130(param_1,param_2,local_res20), iVar2 == 0)) {
    *param_3 = local_res20[0] * 0x1000000 + iVar1 + iVar3 + iVar4;
    return 0;
  }
  *param_3 = 0;
  return iVar2;
}

