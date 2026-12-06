
int FUN_1801603f0(undefined8 param_1,undefined8 param_2,uint *param_3)

{
  uint uVar1;
  int iVar2;
  uint local_res20 [2];
  
  local_res20[0] = 0;
  iVar2 = FUN_180160130(param_1,param_2,local_res20);
  uVar1 = local_res20[0];
  if ((iVar2 == 0) && (iVar2 = FUN_180160130(param_1,param_2,local_res20), iVar2 == 0)) {
    *param_3 = local_res20[0] << 8 | uVar1;
    return 0;
  }
  *param_3 = 0;
  return iVar2;
}

