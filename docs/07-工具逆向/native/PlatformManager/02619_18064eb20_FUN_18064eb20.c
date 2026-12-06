
void FUN_18064eb20(longlong *param_1,uint *param_2,undefined8 *param_3)

{
  short sVar1;
  undefined8 *puVar2;
  longlong lVar3;
  longlong lVar4;
  char *pcVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  short *psVar9;
  longlong lVar10;
  short *psStackX_10;
  
  puVar2 = (undefined8 *)*param_1;
  uVar7 = param_3[1];
  if (uVar7 < *param_2) {
    uVar6 = *param_2 - uVar7;
    lVar10 = puVar2[2];
    uVar7 = uVar6 + lVar10 + uVar7;
    if ((ulonglong)puVar2[3] < uVar7) {
      (**(code **)*puVar2)(puVar2,uVar7);
    }
    puVar2[2] = uVar7;
    psStackX_10 = (short *)(puVar2[1] + lVar10 * 2);
    sVar1 = (short)param_2[1];
    if (param_2[2] == 2) {
      uVar7 = uVar6;
      psVar9 = psStackX_10;
      if (uVar6 != 0) {
        for (; uVar7 != 0; uVar7 = uVar7 - 1) {
          *psVar9 = sVar1;
          psVar9 = psVar9 + 1;
        }
        psStackX_10 = psStackX_10 + uVar6;
      }
      pcVar5 = (char *)*param_3;
      lVar4 = 0;
      lVar10 = (longlong)(pcVar5 + param_3[1]) - (longlong)pcVar5;
      if (pcVar5 + param_3[1] < pcVar5) {
        lVar10 = lVar4;
      }
      if (lVar10 != 0) {
        do {
          lVar4 = lVar4 + 1;
          *psStackX_10 = (short)*pcVar5;
          pcVar5 = pcVar5 + 1;
          psStackX_10 = psStackX_10 + 1;
        } while (lVar4 != lVar10);
      }
    }
    else {
      if (param_2[2] == 3) {
        uVar8 = uVar6 >> 1;
        uVar7 = uVar8;
        psVar9 = psStackX_10;
        if (uVar8 != 0) {
          for (; uVar7 != 0; uVar7 = uVar7 - 1) {
            *psVar9 = sVar1;
            psVar9 = psVar9 + 1;
          }
          psStackX_10 = psStackX_10 + uVar8;
        }
        func_0x00018064f930(param_3,&psStackX_10);
        uVar6 = uVar6 - uVar8;
      }
      else {
        func_0x00018064f930(param_3,&psStackX_10);
      }
      if (uVar6 != 0) {
        for (; uVar6 != 0; uVar6 = uVar6 - 1) {
          *psStackX_10 = sVar1;
          psStackX_10 = psStackX_10 + 1;
        }
      }
    }
  }
  else {
    lVar10 = puVar2[2];
    uVar7 = lVar10 + uVar7;
    if ((ulonglong)puVar2[3] < uVar7) {
      (**(code **)*puVar2)(puVar2,uVar7);
    }
    puVar2[2] = uVar7;
    pcVar5 = (char *)*param_3;
    lVar3 = 0;
    lVar4 = (longlong)(pcVar5 + param_3[1]) - (longlong)pcVar5;
    if (pcVar5 + param_3[1] < pcVar5) {
      lVar4 = lVar3;
    }
    psVar9 = (short *)(puVar2[1] + lVar10 * 2);
    if (lVar4 != 0) {
      do {
        lVar3 = lVar3 + 1;
        *psVar9 = (short)*pcVar5;
        pcVar5 = pcVar5 + 1;
        psVar9 = psVar9 + 1;
      } while (lVar3 != lVar4);
    }
  }
  return;
}

