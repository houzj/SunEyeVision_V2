
undefined8 *
FUN_180728560(undefined8 *param_1,longlong param_2,longlong param_3,longlong param_4,
             longlong param_5)

{
  longlong lVar1;
  undefined8 *puVar2;
  longlong lVar3;
  
  if (param_4 != param_5) {
    puVar2 = param_1;
    if (0xf < (ulonglong)param_1[3]) {
      puVar2 = (undefined8 *)*param_1;
    }
    lVar1 = 0;
    lVar3 = lVar1;
    if (param_3 != 0) {
      lVar3 = param_3 - param_2;
    }
    if (param_2 != 0) {
      lVar1 = param_2 - (longlong)puVar2;
    }
    FUN_180583b60(param_1,lVar1,lVar3,param_4,param_5 - param_4);
    return param_1;
  }
  puVar2 = param_1;
  if (0xf < (ulonglong)param_1[3]) {
    puVar2 = (undefined8 *)*param_1;
  }
  lVar1 = 0;
  lVar3 = lVar1;
  if (param_3 != 0) {
    lVar3 = param_3 - param_2;
  }
  if (param_2 != 0) {
    lVar1 = param_2 - (longlong)puVar2;
  }
  FUN_180578160(param_1,lVar1,lVar3);
  return param_1;
}

