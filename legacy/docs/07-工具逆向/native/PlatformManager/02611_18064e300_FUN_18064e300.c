
void FUN_18064e300(longlong *param_1,uint *param_2,undefined2 *param_3)

{
  undefined2 uVar1;
  undefined8 *puVar2;
  longlong lVar3;
  undefined2 *puVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  undefined2 *puVar7;
  ulonglong uVar8;
  
  puVar2 = (undefined8 *)*param_1;
  if ((ulonglong)*param_2 < 2) {
    lVar3 = puVar2[2];
    uVar5 = lVar3 + 1;
    if ((ulonglong)puVar2[3] < uVar5) {
      (**(code **)*puVar2)(puVar2,uVar5);
    }
    puVar2[2] = uVar5;
    *(undefined2 *)(puVar2[1] + lVar3 * 2) = *param_3;
  }
  else {
    uVar5 = (ulonglong)*param_2 - 1;
    lVar3 = puVar2[2];
    uVar6 = lVar3 + 1 + uVar5;
    if ((ulonglong)puVar2[3] < uVar6) {
      (**(code **)*puVar2)(puVar2,uVar6);
    }
    puVar2[2] = uVar6;
    uVar1 = (undefined2)param_2[1];
    puVar4 = (undefined2 *)(puVar2[1] + lVar3 * 2);
    if (param_2[2] == 2) {
      uVar6 = uVar5;
      puVar7 = puVar4;
      if (uVar5 != 0) {
        for (; uVar6 != 0; uVar6 = uVar6 - 1) {
          *puVar7 = uVar1;
          puVar7 = puVar7 + 1;
        }
        puVar4 = puVar4 + uVar5;
      }
      *puVar4 = *param_3;
    }
    else {
      if (param_2[2] == 3) {
        uVar8 = uVar5 >> 1;
        uVar6 = uVar8;
        puVar7 = puVar4;
        if (uVar8 != 0) {
          for (; uVar6 != 0; uVar6 = uVar6 - 1) {
            *puVar7 = uVar1;
            puVar7 = puVar7 + 1;
          }
          puVar4 = puVar4 + uVar8;
        }
        *puVar4 = *param_3;
        uVar5 = uVar5 - uVar8;
      }
      else {
        *puVar4 = *param_3;
      }
      if (uVar5 != 0) {
        for (; puVar4 = puVar4 + 1, uVar5 != 0; uVar5 = uVar5 - 1) {
          *puVar4 = uVar1;
        }
      }
    }
  }
  return;
}

