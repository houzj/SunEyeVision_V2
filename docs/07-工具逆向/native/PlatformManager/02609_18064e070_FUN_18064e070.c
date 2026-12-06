
void FUN_18064e070(longlong *param_1,uint *param_2,char *param_3)

{
  short *psVar1;
  undefined2 uVar2;
  undefined8 *puVar3;
  short *psVar4;
  char *pcVar5;
  longlong lVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  longlong lVar9;
  undefined2 *puVar10;
  ulonglong uVar11;
  undefined2 *puStackX_10;
  
  lVar6 = 0;
  uVar11 = (ulonglong)(int)((*param_3 != '\0') + 3);
  puVar3 = (undefined8 *)*param_1;
  if (uVar11 < *param_2) {
    uVar8 = *param_2 - uVar11;
    lVar6 = puVar3[2];
    uVar11 = uVar8 + lVar6 + uVar11;
    if ((ulonglong)puVar3[3] < uVar11) {
      (**(code **)*puVar3)(puVar3,uVar11);
    }
    puVar3[2] = uVar11;
    puStackX_10 = (undefined2 *)(puVar3[1] + lVar6 * 2);
    uVar2 = (undefined2)param_2[1];
    if (param_2[2] == 2) {
      uVar11 = uVar8;
      puVar10 = puStackX_10;
      if (uVar8 != 0) {
        for (; uVar11 != 0; uVar11 = uVar11 - 1) {
          *puVar10 = uVar2;
          puVar10 = puVar10 + 1;
        }
        puStackX_10 = puStackX_10 + uVar8;
      }
      func_0x00018064f0c0(param_3,&puStackX_10);
    }
    else {
      if (param_2[2] == 3) {
        uVar7 = uVar8 >> 1;
        uVar11 = uVar7;
        puVar10 = puStackX_10;
        if (uVar7 != 0) {
          for (; uVar11 != 0; uVar11 = uVar11 - 1) {
            *puVar10 = uVar2;
            puVar10 = puVar10 + 1;
          }
          puStackX_10 = puStackX_10 + uVar7;
        }
        func_0x00018064f0c0(param_3,&puStackX_10);
        uVar8 = uVar8 - uVar7;
      }
      else {
        func_0x00018064f0c0(param_3,&puStackX_10);
      }
      if (uVar8 != 0) {
        for (; uVar8 != 0; uVar8 = uVar8 - 1) {
          *puStackX_10 = uVar2;
          puStackX_10 = puStackX_10 + 1;
        }
      }
    }
  }
  else {
    lVar9 = puVar3[2];
    uVar11 = lVar9 + uVar11;
    if ((ulonglong)puVar3[3] < uVar11) {
      (**(code **)*puVar3)(puVar3,uVar11);
    }
    puVar3[2] = uVar11;
    psVar1 = (short *)(puVar3[1] + lVar9 * 2);
    psVar4 = psVar1;
    if (*param_3 != '\0') {
      psVar4 = psVar1 + 1;
      *psVar1 = (short)*param_3;
    }
    pcVar5 = *(char **)(param_3 + 8);
    lVar9 = (longlong)(pcVar5 + 3) - (longlong)pcVar5;
    if (pcVar5 + 3 < pcVar5) {
      lVar9 = lVar6;
    }
    if (lVar9 != 0) {
      do {
        lVar6 = lVar6 + 1;
        *psVar4 = (short)*pcVar5;
        pcVar5 = pcVar5 + 1;
        psVar4 = psVar4 + 1;
      } while (lVar6 != lVar9);
    }
  }
  return;
}

