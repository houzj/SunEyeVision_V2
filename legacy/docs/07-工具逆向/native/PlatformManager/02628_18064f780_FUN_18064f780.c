
void FUN_18064f780(longlong *param_1,uint *param_2,ulonglong *param_3)

{
  short sVar1;
  undefined8 *puVar2;
  short *psVar3;
  char *pcVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  longlong lVar8;
  longlong lVar9;
  short *psStackX_10;
  
  puVar2 = (undefined8 *)*param_1;
  uVar5 = *param_3;
  lVar9 = puVar2[2];
  if (uVar5 < *param_2) {
    uVar7 = *param_2 - uVar5;
    uVar5 = uVar7 + lVar9 + uVar5;
    if ((ulonglong)puVar2[3] < uVar5) {
      (**(code **)*puVar2)(puVar2,uVar5);
    }
    puVar2[2] = uVar5;
    psStackX_10 = (short *)(puVar2[1] + lVar9 * 2);
    sVar1 = (short)param_2[1];
    if (param_2[2] == 2) {
      uVar5 = uVar7;
      psVar3 = psStackX_10;
      if (uVar7 != 0) {
        for (; uVar5 != 0; uVar5 = uVar5 - 1) {
          *psVar3 = sVar1;
          psVar3 = psVar3 + 1;
        }
        psStackX_10 = psStackX_10 + uVar7;
      }
      FUN_18064ff10(param_3,&psStackX_10);
    }
    else {
      if (param_2[2] == 3) {
        uVar6 = uVar7 >> 1;
        uVar5 = uVar6;
        psVar3 = psStackX_10;
        if (uVar6 != 0) {
          for (; uVar5 != 0; uVar5 = uVar5 - 1) {
            *psVar3 = sVar1;
            psVar3 = psVar3 + 1;
          }
          psStackX_10 = psStackX_10 + uVar6;
        }
        FUN_18064ff10(param_3,&psStackX_10);
        uVar7 = uVar7 - uVar6;
      }
      else {
        FUN_18064ff10(param_3,&psStackX_10);
      }
      if (uVar7 != 0) {
        for (; uVar7 != 0; uVar7 = uVar7 - 1) {
          *psStackX_10 = sVar1;
          psStackX_10 = psStackX_10 + 1;
        }
      }
    }
  }
  else {
    uVar5 = lVar9 + uVar5;
    if ((ulonglong)puVar2[3] < uVar5) {
      (**(code **)*puVar2)(puVar2,uVar5);
    }
    puVar2[2] = uVar5;
    psStackX_10 = (short *)(puVar2[1] + lVar9 * 2);
    if (param_3[2] != 0) {
      pcVar4 = (char *)param_3[1];
      lVar8 = 0;
      lVar9 = (longlong)(param_3[2] + param_3[1]) - (longlong)pcVar4;
      if ((char *)(param_3[2] + param_3[1]) < pcVar4) {
        lVar9 = lVar8;
      }
      psVar3 = psStackX_10;
      if (lVar9 != 0) {
        do {
          lVar8 = lVar8 + 1;
          psStackX_10 = psVar3 + 1;
          *psVar3 = (short)*pcVar4;
          pcVar4 = pcVar4 + 1;
          psVar3 = psStackX_10;
        } while (lVar8 != lVar9);
      }
    }
    for (uVar5 = param_3[4]; uVar5 != 0; uVar5 = uVar5 - 1) {
      *psStackX_10 = (short)param_3[3];
      psStackX_10 = psStackX_10 + 1;
    }
    FUN_180650790(param_3 + 5,&psStackX_10);
  }
  return;
}

