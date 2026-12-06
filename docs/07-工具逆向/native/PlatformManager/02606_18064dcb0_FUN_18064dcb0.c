
void FUN_18064dcb0(longlong *param_1,uint *param_2,longlong *param_3)

{
  short *psVar1;
  undefined2 uVar2;
  undefined8 *puVar3;
  char *pcVar4;
  short *psVar5;
  longlong lVar6;
  ulonglong uVar7;
  ulonglong uVar8;
  char *pcVar9;
  undefined2 *puVar10;
  ulonglong uVar11;
  longlong lVar12;
  undefined2 *puStackX_10;
  
  lVar6 = 0;
  uVar11 = *(longlong *)(param_3[2] + 0x10) + (ulonglong)((char)param_3[1] != '\0');
  puVar3 = (undefined8 *)*param_1;
  lVar12 = puVar3[2];
  if (uVar11 < *param_2) {
    uVar8 = *param_2 - uVar11;
    uVar11 = uVar8 + lVar12 + uVar11;
    if ((ulonglong)puVar3[3] < uVar11) {
      (**(code **)*puVar3)(puVar3,uVar11);
    }
    puVar3[2] = uVar11;
    puStackX_10 = (undefined2 *)(puVar3[1] + lVar12 * 2);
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
      func_0x00018064ea60(param_3,&puStackX_10);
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
        func_0x00018064ea60(param_3,&puStackX_10);
        uVar8 = uVar8 - uVar7;
      }
      else {
        func_0x00018064ea60(param_3,&puStackX_10);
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
    uVar11 = lVar12 + uVar11;
    if ((ulonglong)puVar3[3] < uVar11) {
      (**(code **)*puVar3)(puVar3,uVar11);
    }
    puVar3[2] = uVar11;
    psVar1 = (short *)(puVar3[1] + lVar12 * 2);
    psVar5 = psVar1;
    if ((char)param_3[1] != '\0') {
      psVar5 = psVar1 + 1;
      *psVar1 = (short)(char)param_3[1];
      *param_3 = *param_3 + -1;
    }
    lVar12 = param_3[2];
    pcVar9 = *(char **)(lVar12 + 8);
    pcVar4 = (char *)(*(longlong *)(lVar12 + 0x10) + *(longlong *)(lVar12 + 8));
    lVar12 = (longlong)pcVar4 - (longlong)pcVar9;
    if (pcVar4 < pcVar9) {
      lVar12 = lVar6;
    }
    if (lVar12 != 0) {
      do {
        lVar6 = lVar6 + 1;
        *psVar5 = (short)*pcVar9;
        pcVar9 = pcVar9 + 1;
        psVar5 = psVar5 + 1;
      } while (lVar6 != lVar12);
    }
  }
  return;
}

