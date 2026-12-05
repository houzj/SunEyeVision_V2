
undefined8 * FUN_180581810(undefined8 *param_1,ulonglong param_2,ulonglong param_3)

{
  longlong lVar1;
  ulonglong uVar2;
  code *pcVar3;
  undefined8 *puVar4;
  longlong lVar5;
  
  uVar2 = param_1[2];
  if (uVar2 < param_2) {
    __Xout_of_range_std__YAXPEBD_Z(&UNK_1807c5858);
    pcVar3 = (code *)swi(3);
    puVar4 = (undefined8 *)(*pcVar3)();
    return puVar4;
  }
  if (param_3 < uVar2 - param_2) {
    if (param_3 != 0) {
      puVar4 = param_1;
      if (7 < (ulonglong)param_1[3]) {
        puVar4 = (undefined8 *)*param_1;
      }
      lVar5 = uVar2 - param_3;
      lVar1 = (longlong)puVar4 + param_2 * 2;
      if (lVar5 - param_2 != 0) {
        memmove(lVar1,lVar1 + param_3 * 2,(lVar5 - param_2) * 2);
      }
      param_1[2] = lVar5;
      puVar4 = param_1;
      if (7 < (ulonglong)param_1[3]) {
        puVar4 = (undefined8 *)*param_1;
      }
      *(undefined2 *)((longlong)puVar4 + lVar5 * 2) = 0;
    }
    return param_1;
  }
  param_1[2] = param_2;
  puVar4 = param_1;
  if (7 < (ulonglong)param_1[3]) {
    puVar4 = (undefined8 *)*param_1;
  }
  *(undefined2 *)((longlong)puVar4 + param_2 * 2) = 0;
  return param_1;
}

