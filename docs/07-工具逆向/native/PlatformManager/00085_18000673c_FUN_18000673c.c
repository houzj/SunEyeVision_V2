
undefined8 FUN_18000673c(undefined8 param_1,int *param_2)

{
  int iVar1;
  int iVar2;
  uint uVar3;
  ulonglong uVar4;
  
  iVar1 = (*pcRam00000001808535f0)(param_1,0);
  if (iVar1 == -1) {
    uVar3 = (*pcRam00000001808535f8)(param_1);
    uVar3 = (8 - (uVar3 & 7)) + uVar3;
    iVar1 = (*pcRam0000000180853600)(param_1);
    iVar2 = (*pcRam00000001808535f8)(param_1);
    if ((iVar1 + 1 == iVar2) && (uVar4 = (*pcRam00000001808535f8)(param_1), (uVar4 & 7) == 0)) {
      uVar3 = uVar3 - 1;
    }
    uVar3 = uVar3 >> 3;
  }
  else {
    uVar4 = (*pcRam00000001808535f8)();
    if (((uVar4 & 7) == 0) || (iVar1 = (*pcRam00000001808535f0)(param_1,0), iVar1 == 0)) {
      iVar1 = 1;
    }
    else {
      iVar1 = 0;
    }
    iVar2 = (*pcRam0000000180853620)(param_1);
    uVar3 = iVar2 + iVar1;
  }
  iVar1 = uVar3 + 1;
  if (0x7f < uVar3) {
    for (; uVar3 != 0; uVar3 = uVar3 >> 8) {
      iVar1 = iVar1 + 1;
    }
  }
  *param_2 = iVar1 + 1;
  return 0;
}

