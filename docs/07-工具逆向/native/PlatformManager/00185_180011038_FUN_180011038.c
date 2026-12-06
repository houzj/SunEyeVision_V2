
ulonglong FUN_180011038(int *param_1,uint param_2,int *param_3)

{
  int iVar1;
  uint uVar2;
  ulonglong uVar3;
  uint *puVar4;
  int iVar5;
  int iVar6;
  uint *puVar7;
  
  if ((param_3[1] < *param_1 + 1) && (uVar3 = FUN_18000f0e4(param_3), (int)uVar3 != 0)) {
    return uVar3;
  }
  if (param_1[2] == 1) {
    param_1[2] = 0;
    uVar2 = FUN_18000da04(param_1,param_2,param_3);
    param_3[2] = 1;
    param_1[2] = 1;
    uVar3 = (ulonglong)uVar2;
  }
  else {
    iVar6 = *param_1;
    iVar1 = *param_3;
    puVar7 = *(uint **)(param_1 + 4);
    puVar4 = *(uint **)(param_3 + 4);
    if (((iVar6 == 1) && (*puVar7 <= param_2)) || (iVar6 == 0)) {
      if (iVar6 == 1) {
        param_2 = param_2 - *puVar7;
      }
      *puVar4 = param_2;
      puVar4 = puVar4 + 1;
      param_3[2] = 1;
      *param_3 = 1;
      iVar6 = 1;
    }
    else {
      param_3[2] = 0;
      *param_3 = *param_1;
      param_2 = *puVar7 - param_2;
      iVar5 = 1;
      *puVar4 = param_2 & 0xfffffff;
      puVar4 = puVar4 + 1;
      iVar6 = 1;
      if (1 < *param_1) {
        do {
          puVar7 = puVar7 + 1;
          iVar5 = iVar5 + 1;
          param_2 = *puVar7 + ((int)param_2 >> 0x1f);
          *puVar4 = param_2 & 0xfffffff;
          puVar4 = puVar4 + 1;
          iVar6 = iVar5;
        } while (iVar5 < *param_1);
      }
    }
    if (iVar6 < iVar1) {
      func_0x000180746610(puVar4,0,(ulonglong)(uint)(iVar1 - iVar6) << 2);
    }
    uVar3 = 0;
  }
  func_0x00018000db28(param_3);
  return uVar3;
}

