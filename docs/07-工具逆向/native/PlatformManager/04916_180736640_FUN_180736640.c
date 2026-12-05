
int FUN_180736640(undefined8 param_1,undefined8 param_2,int *param_3)

{
  uint uVar1;
  int iVar2;
  uint uVar3;
  uint uVar4;
  uint auStackX_20 [2];
  
  auStackX_20[0] = 0;
  iVar2 = FUN_180738690(param_1,param_2,auStackX_20);
  uVar1 = auStackX_20[0];
  if (iVar2 == 0) {
    iVar2 = FUN_180738690(param_1,param_2,auStackX_20);
  }
  uVar3 = auStackX_20[0] << 8;
  if (iVar2 == 0) {
    iVar2 = FUN_180738690(param_1,param_2,auStackX_20);
  }
  uVar4 = auStackX_20[0] << 0x10;
  if ((iVar2 == 0) && (iVar2 = FUN_180738690(param_1,param_2,auStackX_20), iVar2 == 0)) {
    *param_3 = auStackX_20[0] * 0x1000000 + (uVar1 | uVar3 | uVar4);
    return 0;
  }
  *param_3 = 0;
  return iVar2;
}

