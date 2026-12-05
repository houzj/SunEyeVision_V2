
int FUN_180738700(undefined8 param_1,undefined8 param_2,int *param_3)

{
  int iVar1;
  int iVar2;
  int iVar3;
  int iVar4;
  int aiStackX_20 [2];
  
  aiStackX_20[0] = 0;
  iVar2 = FUN_180738690(param_1,param_2,aiStackX_20);
  iVar1 = aiStackX_20[0];
  if (iVar2 == 0) {
    iVar2 = FUN_180738690(param_1,param_2,aiStackX_20);
  }
  iVar3 = aiStackX_20[0] * 0x100;
  if (iVar2 == 0) {
    iVar2 = FUN_180738690(param_1,param_2,aiStackX_20);
  }
  iVar4 = aiStackX_20[0] * 0x10000;
  if ((iVar2 == 0) && (iVar2 = FUN_180738690(param_1,param_2,aiStackX_20), iVar2 == 0)) {
    *param_3 = aiStackX_20[0] * 0x1000000 + iVar1 + iVar3 + iVar4;
    return 0;
  }
  *param_3 = 0;
  return iVar2;
}

