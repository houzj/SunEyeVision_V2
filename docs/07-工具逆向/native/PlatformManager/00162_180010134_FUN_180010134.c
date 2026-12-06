
void FUN_180010134(int *param_1,int *param_2,int *param_3)

{
  int iVar1;
  int iVar2;
  int iVar3;
  int iVar4;
  uint uVar5;
  int iVar6;
  
  iVar1 = param_2[2];
  iVar6 = *param_2;
  iVar2 = param_1[2];
  iVar3 = *param_1;
  uVar5 = 0;
  iVar4 = iVar6;
  if (iVar3 < iVar6) {
    iVar4 = iVar3;
  }
  if (iVar4 < iRam0000000180853580) {
    iVar4 = iVar6;
    if (iVar3 < iVar6) {
      iVar4 = iVar3;
    }
    if (iVar4 < iRam0000000180853578) {
      iVar4 = iVar6 + 1 + iVar3;
      if (iVar4 < 0x200) {
        if (iVar3 < iVar6) {
          iVar6 = iVar3;
        }
        if (iVar6 < 0x101) {
          FUN_18000d49c(param_1,param_2,param_3,iVar4);
          goto code_r0x0001800101c6;
        }
      }
      FUN_180012678(param_1,param_2,param_3,iVar4);
    }
    else {
      FUN_18000f740(param_1,param_2,param_3);
    }
  }
  else {
    FUN_1800111d8(param_1,param_2,param_3);
  }
code_r0x0001800101c6:
  if (0 < *param_3) {
    uVar5 = (uint)(iVar2 != iVar1);
  }
  param_3[2] = uVar5;
  return;
}

