
undefined8 *
FUN_180582d60(undefined8 *param_1,undefined8 param_2,undefined8 *param_3,ulonglong param_4,
             ulonglong param_5)

{
  longlong lVar1;
  code *pcVar2;
  char cVar3;
  ulonglong uVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  
  if ((ulonglong)param_3[2] < param_4) {
    __Xout_of_range_std__YAXPEBD_Z(&UNK_1807c5858);
    pcVar2 = (code *)swi(3);
    puVar5 = (undefined8 *)(*pcVar2)();
    return puVar5;
  }
  uVar4 = param_3[2] - param_4;
  if (uVar4 < param_5) {
    param_5 = uVar4;
  }
  if (-param_1[2] - 1 <= param_5) {
    __Xlength_error_std__YAXPEBD_Z(&UNK_1807c5848);
    pcVar2 = (code *)swi(3);
    puVar5 = (undefined8 *)(*pcVar2)();
    return puVar5;
  }
  if (param_5 != 0) {
    lVar1 = param_1[2] + param_5;
    cVar3 = FUN_180582ed0(param_1,lVar1,0);
    if (cVar3 != '\0') {
      puVar6 = param_1;
      puVar5 = param_1;
      if (7 < (ulonglong)param_1[3]) {
        puVar6 = (undefined8 *)*param_1;
        puVar5 = (undefined8 *)*param_1;
      }
      if (param_1[2] != 0) {
        memmove((longlong)puVar6 + param_5 * 2,puVar5,param_1[2] * 2);
      }
      if (param_1 == param_3) {
        if (param_4 != 0) {
          param_4 = param_4 + param_5;
        }
        puVar6 = param_1;
        puVar5 = param_1;
        if (7 < (ulonglong)param_1[3]) {
          puVar6 = (undefined8 *)*param_1;
          puVar5 = (undefined8 *)*param_1;
        }
        if (param_5 != 0) {
          memmove(puVar6,(longlong)puVar5 + param_4 * 2,param_5 * 2);
        }
      }
      else {
        if (7 < (ulonglong)param_3[3]) {
          param_3 = (undefined8 *)*param_3;
        }
        puVar5 = param_1;
        if (7 < (ulonglong)param_1[3]) {
          puVar5 = (undefined8 *)*param_1;
        }
        if (param_5 != 0) {
          func_0x000180746604(puVar5,(longlong)param_3 + param_4 * 2,param_5 * 2);
        }
      }
      param_1[2] = lVar1;
      puVar5 = param_1;
      if (7 < (ulonglong)param_1[3]) {
        puVar5 = (undefined8 *)*param_1;
      }
      *(undefined2 *)((longlong)puVar5 + lVar1 * 2) = 0;
    }
  }
  return param_1;
}

