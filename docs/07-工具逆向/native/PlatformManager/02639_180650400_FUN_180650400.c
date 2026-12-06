
void FUN_180650400(longlong *param_1,uint *param_2,ulonglong *param_3)

{
  undefined2 uVar1;
  undefined8 *puVar2;
  longlong lVar3;
  ulonglong uVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  undefined2 *puVar7;
  undefined2 *puStackX_10;
  
  puVar2 = (undefined8 *)*param_1;
  uVar5 = *param_3;
  if (uVar5 < *param_2) {
    uVar4 = *param_2 - uVar5;
    lVar3 = puVar2[2];
    uVar5 = uVar4 + lVar3 + uVar5;
    if ((ulonglong)puVar2[3] < uVar5) {
      (**(code **)*puVar2)(puVar2,uVar5);
    }
    puVar2[2] = uVar5;
    puStackX_10 = (undefined2 *)(puVar2[1] + lVar3 * 2);
    uVar1 = (undefined2)param_2[1];
    if (param_2[2] == 2) {
      uVar5 = uVar4;
      puVar7 = puStackX_10;
      if (uVar4 != 0) {
        for (; uVar5 != 0; uVar5 = uVar5 - 1) {
          *puVar7 = uVar1;
          puVar7 = puVar7 + 1;
        }
        puStackX_10 = puStackX_10 + uVar4;
      }
      FUN_180650ab0(param_3,&puStackX_10);
    }
    else {
      if (param_2[2] == 3) {
        uVar6 = uVar4 >> 1;
        uVar5 = uVar6;
        puVar7 = puStackX_10;
        if (uVar6 != 0) {
          for (; uVar5 != 0; uVar5 = uVar5 - 1) {
            *puVar7 = uVar1;
            puVar7 = puVar7 + 1;
          }
          puStackX_10 = puStackX_10 + uVar6;
        }
        FUN_180650ab0(param_3,&puStackX_10);
        uVar4 = uVar4 - uVar6;
      }
      else {
        FUN_180650ab0(param_3,&puStackX_10);
      }
      if (uVar4 != 0) {
        for (; uVar4 != 0; uVar4 = uVar4 - 1) {
          *puStackX_10 = uVar1;
          puStackX_10 = puStackX_10 + 1;
        }
      }
    }
  }
  else {
    lVar3 = puVar2[2];
    uVar5 = lVar3 + uVar5;
    if ((ulonglong)puVar2[3] < uVar5) {
      (**(code **)*puVar2)(puVar2,uVar5);
    }
    puVar2[2] = uVar5;
    puStackX_10 = (undefined2 *)(puVar2[1] + lVar3 * 2);
    FUN_180650ab0(param_3,&puStackX_10);
  }
  return;
}

