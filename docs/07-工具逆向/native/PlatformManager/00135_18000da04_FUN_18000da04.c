
ulonglong FUN_18000da04(int *param_1,uint param_2,int *param_3)

{
  int iVar1;
  int iVar2;
  uint uVar3;
  ulonglong uVar4;
  int iVar5;
  int iVar6;
  uint *puVar7;
  int *piVar8;
  
  if ((param_3[1] < *param_1 + 1) && (uVar4 = FUN_18000f0e4(param_3), (int)uVar4 != 0)) {
    return uVar4;
  }
  if ((param_1[2] == 1) && ((1 < *param_1 || (param_2 <= **(uint **)(param_1 + 4))))) {
    param_1[2] = 0;
    uVar3 = FUN_180011038(param_1,param_2,param_3);
    param_3[2] = 1;
    param_1[2] = 1;
    uVar4 = (ulonglong)uVar3;
  }
  else {
    param_3[2] = 0;
    iVar1 = *param_3;
    piVar8 = *(int **)(param_1 + 4);
    puVar7 = *(uint **)(param_3 + 4);
    if (param_1[2] == 0) {
      iVar5 = *piVar8;
      iVar6 = 1;
      *puVar7 = param_2 + iVar5 & 0xfffffff;
      puVar7 = puVar7 + 1;
      uVar3 = param_2 + iVar5 >> 0x1c;
      iVar5 = 1;
      if (1 < *param_1) {
        do {
          piVar8 = piVar8 + 1;
          iVar2 = *piVar8;
          iVar6 = iVar5 + 1;
          *puVar7 = uVar3 + iVar2 & 0xfffffff;
          puVar7 = puVar7 + 1;
          uVar3 = uVar3 + iVar2 >> 0x1c;
          iVar5 = iVar6;
        } while (iVar6 < *param_1);
      }
      *puVar7 = uVar3;
      iVar6 = iVar6 + 1;
      *param_3 = *param_1 + 1;
    }
    else {
      *param_3 = 1;
      if (*param_1 == 1) {
        param_2 = param_2 - **(int **)(param_1 + 4);
      }
      *puVar7 = param_2;
      iVar6 = 1;
    }
    if (iVar6 < iVar1) {
      func_0x000180746610(puVar7 + 1,0,(ulonglong)(uint)(iVar1 - iVar6) << 2);
    }
    uVar4 = 0;
  }
  func_0x00018000db28(param_3);
  return uVar4;
}

