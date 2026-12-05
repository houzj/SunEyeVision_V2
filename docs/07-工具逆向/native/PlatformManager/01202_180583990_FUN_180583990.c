
undefined8 *
FUN_180583990(undefined8 *param_1,longlong param_2,longlong param_3,longlong param_4,
             longlong param_5)

{
  undefined8 *puVar1;
  longlong lVar2;
  longlong lVar3;
  
  if (param_4 != param_5) {
    puVar1 = param_1;
    if (0xf < (ulonglong)param_1[3]) {
      puVar1 = (undefined8 *)*param_1;
    }
    lVar2 = 0;
    lVar3 = lVar2;
    if (param_3 != 0) {
      lVar3 = param_3 - param_2;
    }
    if (param_2 != 0) {
      lVar2 = param_2 - (longlong)puVar1;
    }
    FUN_180583b60(param_1,lVar2,lVar3,param_4,param_5 - param_4);
    return param_1;
  }
  puVar1 = param_1;
  if (0xf < (ulonglong)param_1[3]) {
    puVar1 = (undefined8 *)*param_1;
  }
  lVar2 = 0;
  lVar3 = lVar2;
  if (param_3 != 0) {
    lVar3 = param_3 - param_2;
  }
  if (param_2 != 0) {
    lVar2 = param_2 - (longlong)puVar1;
  }
  FUN_180578160(param_1,lVar2,lVar3);
  return param_1;
}

