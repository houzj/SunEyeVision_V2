
void FUN_180150924(short *param_1)

{
  int iVar1;
  int iVar2;
  int iVar3;
  
  iVar2 = (int)*param_1;
  iVar3 = ((int)param_1[8] - (int)param_1[6]) + 1;
  if (iRam0000000180854f98 == -1) {
    iRam0000000180854f98 = (int)param_1[3];
  }
  else {
    iVar1 = (param_1[3] - iVar3) + 1;
    if (iRam0000000180854f98 < iVar1) {
      iRam0000000180854f98 = iVar1;
    }
  }
  if ((int)param_1[1] < iRam0000000180854f98 + iVar3) {
    iRam0000000180854f98 = param_1[1] - iVar3;
  }
  if (iRam0000000180854f98 < 0) {
    iRam0000000180854f98 = 0;
  }
  if (((iRam0000000180854fa0 != -1) && (iRam0000000180854f9c != -1)) &&
     ((iVar2 != iRam0000000180854fa0 || (iVar3 != iRam0000000180854f9c)))) {
    iRam0000000180854f9c = iVar3;
    iRam0000000180854fa0 = iVar2;
    FUN_18014d11c(0x1c);
    iVar3 = iRam0000000180854f9c;
    iVar2 = iRam0000000180854fa0;
  }
  iRam0000000180854fa0 = iVar2;
  iRam0000000180854f9c = iVar3;
  return;
}

