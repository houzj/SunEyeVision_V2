
void FUN_1800dc4e0(undefined8 *param_1,undefined8 *param_2)

{
  undefined2 uVar1;
  undefined8 uVar2;
  ulonglong uVar3;
  longlong lVar4;
  ulonglong uVar5;
  
  if (7 < (ulonglong)param_1[3]) {
    if (7 < (ulonglong)param_2[3]) {
      uVar2 = *param_1;
      *param_1 = *param_2;
      *param_2 = uVar2;
      return;
    }
    uVar2 = *param_1;
    if (param_2[2] + 1 != 0) {
      memcpy(param_1,param_2,(param_2[2] + 1) * 2);
    }
    *param_2 = uVar2;
    return;
  }
  if ((ulonglong)param_2[3] < 8) {
    if (param_1 != param_2) {
      uVar3 = 0;
      uVar5 = (ulonglong)((longlong)(param_1 + 2) + (1 - (longlong)param_1)) >> 1;
      if (param_1 + 2 < param_1) {
        uVar5 = uVar3;
      }
      if (uVar5 != 0) {
        lVar4 = (longlong)param_2 - (longlong)param_1;
        do {
          uVar1 = *(undefined2 *)param_1;
          uVar3 = uVar3 + 1;
          *(undefined2 *)param_1 = *(undefined2 *)(lVar4 + (longlong)param_1);
          *(undefined2 *)(lVar4 + (longlong)param_1) = uVar1;
          param_1 = (undefined8 *)((longlong)param_1 + 2);
        } while (uVar3 != uVar5);
        return;
      }
    }
  }
  else {
    uVar2 = *param_2;
    if (param_1[2] + 1 != 0) {
      memcpy(param_2,param_1,(param_1[2] + 1) * 2);
    }
    *param_1 = uVar2;
  }
  return;
}

