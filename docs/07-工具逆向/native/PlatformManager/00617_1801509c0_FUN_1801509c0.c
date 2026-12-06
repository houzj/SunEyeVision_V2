
undefined4 FUN_1801509c0(longlong param_1,int param_2,char param_3,int param_4,char param_5)

{
  int iVar1;
  
  FUN_180150924();
  iVar1 = iRam0000000180854f98;
  if (param_5 != '\0') {
    iVar1 = (int)*(short *)(param_1 + 6);
  }
  param_4 = param_4 + iVar1;
  iVar1 = iRam0000000180854f98;
  if ((iRam0000000180854f98 <= param_4) &&
     (iVar1 = param_4, iRam0000000180854f9c + iRam0000000180854f98 <= param_4)) {
    iVar1 = iRam0000000180854f9c + iRam0000000180854f98 + -1;
  }
  if (param_3 != '\0') {
    param_2 = param_2 + *(short *)(param_1 + 4);
  }
  if (param_2 < 0) {
    param_2 = 0;
  }
  else if (iRam0000000180854fa0 <= param_2) {
    param_2 = iRam0000000180854fa0 + -1;
  }
  return CONCAT22((short)iVar1,(short)param_2);
}

