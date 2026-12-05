
void FUN_18064ffb0(longlong *param_1,uint *param_2,ulonglong *param_3)

{
  undefined2 uVar1;
  undefined8 *puVar2;
  short *psVar3;
  short *psVar4;
  char *pcVar5;
  ulonglong uVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  longlong lVar9;
  undefined2 *puVar10;
  longlong lVar11;
  undefined2 *puStackX_10;
  
  puVar2 = (undefined8 *)*param_1;
  uVar6 = *param_3;
  lVar11 = puVar2[2];
  if (uVar6 < *param_2) {
    uVar8 = *param_2 - uVar6;
    uVar6 = uVar8 + lVar11 + uVar6;
    if ((ulonglong)puVar2[3] < uVar6) {
      (**(code **)*puVar2)(puVar2,uVar6);
    }
    puVar2[2] = uVar6;
    puStackX_10 = (undefined2 *)(puVar2[1] + lVar11 * 2);
    uVar1 = (undefined2)param_2[1];
    if (param_2[2] == 2) {
      uVar6 = uVar8;
      puVar10 = puStackX_10;
      if (uVar8 != 0) {
        for (; uVar6 != 0; uVar6 = uVar6 - 1) {
          *puVar10 = uVar1;
          puVar10 = puVar10 + 1;
        }
        puStackX_10 = puStackX_10 + uVar8;
      }
      FUN_180650850(param_3,&puStackX_10);
    }
    else {
      if (param_2[2] == 3) {
        uVar7 = uVar8 >> 1;
        uVar6 = uVar7;
        puVar10 = puStackX_10;
        if (uVar7 != 0) {
          for (; uVar6 != 0; uVar6 = uVar6 - 1) {
            *puVar10 = uVar1;
            puVar10 = puVar10 + 1;
          }
          puStackX_10 = puStackX_10 + uVar7;
        }
        FUN_180650850(param_3,&puStackX_10);
        uVar8 = uVar8 - uVar7;
      }
      else {
        FUN_180650850(param_3,&puStackX_10);
      }
      if (uVar8 != 0) {
        for (; uVar8 != 0; uVar8 = uVar8 - 1) {
          *puStackX_10 = uVar1;
          puStackX_10 = puStackX_10 + 1;
        }
      }
    }
  }
  else {
    uVar6 = lVar11 + uVar6;
    if ((ulonglong)puVar2[3] < uVar6) {
      (**(code **)*puVar2)(puVar2,uVar6);
    }
    puVar2[2] = uVar6;
    psVar4 = (short *)(puVar2[1] + lVar11 * 2);
    if (param_3[2] != 0) {
      pcVar5 = (char *)param_3[1];
      lVar9 = 0;
      lVar11 = (longlong)(param_3[2] + param_3[1]) - (longlong)pcVar5;
      if ((char *)(param_3[2] + param_3[1]) < pcVar5) {
        lVar11 = lVar9;
      }
      psVar3 = psVar4;
      if (lVar11 != 0) {
        do {
          lVar9 = lVar9 + 1;
          psVar4 = psVar3 + 1;
          *psVar3 = (short)*pcVar5;
          pcVar5 = pcVar5 + 1;
          psVar3 = psVar4;
        } while (lVar9 != lVar11);
      }
    }
    for (uVar6 = param_3[4]; uVar6 != 0; uVar6 = uVar6 - 1) {
      *psVar4 = (short)param_3[3];
      psVar4 = psVar4 + 1;
    }
    FUN_18064ecc0(psVar4,(int)param_3[5],*(undefined4 *)((longlong)param_3 + 0x2c),0);
  }
  return;
}

