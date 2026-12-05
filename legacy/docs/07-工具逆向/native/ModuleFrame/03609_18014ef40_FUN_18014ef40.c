
void FUN_18014ef40(longlong *param_1,uint *param_2,undefined8 *param_3)

{
  undefined2 uVar1;
  undefined8 *puVar2;
  longlong lVar3;
  ulonglong uVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  undefined2 *puVar7;
  undefined2 *local_res10;
  
  puVar2 = (undefined8 *)*param_1;
  uVar5 = param_3[1];
  if (uVar5 < *param_2) {
    uVar4 = *param_2 - uVar5;
    lVar3 = puVar2[2];
    uVar5 = uVar4 + lVar3 + uVar5;
    if ((ulonglong)puVar2[3] < uVar5) {
      (**(code **)*puVar2)(puVar2,uVar5);
    }
    puVar2[2] = uVar5;
    local_res10 = (undefined2 *)(puVar2[1] + lVar3 * 2);
    uVar1 = (undefined2)param_2[1];
    if (param_2[2] == 2) {
      uVar5 = uVar4;
      puVar7 = local_res10;
      if (uVar4 != 0) {
        for (; uVar5 != 0; uVar5 = uVar5 - 1) {
          *puVar7 = uVar1;
          puVar7 = puVar7 + 1;
        }
        puVar7 = local_res10 + uVar4;
      }
      memmove(puVar7,(void *)*param_3,(param_3[1] * 2 >> 1) * 2);
    }
    else {
      if (param_2[2] == 3) {
        uVar6 = uVar4 >> 1;
        uVar5 = uVar6;
        puVar7 = local_res10;
        if (uVar6 != 0) {
          for (; uVar5 != 0; uVar5 = uVar5 - 1) {
            *puVar7 = uVar1;
            puVar7 = puVar7 + 1;
          }
          local_res10 = local_res10 + uVar6;
        }
        FUN_18014eef0(param_3,&local_res10);
        uVar4 = uVar4 - uVar6;
      }
      else {
        FUN_18014eef0(param_3,&local_res10);
      }
      if (uVar4 != 0) {
        for (; uVar4 != 0; uVar4 = uVar4 - 1) {
          *local_res10 = uVar1;
          local_res10 = local_res10 + 1;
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
    memmove((void *)(puVar2[1] + lVar3 * 2),(void *)*param_3,(param_3[1] * 2 >> 1) * 2);
  }
  return;
}

