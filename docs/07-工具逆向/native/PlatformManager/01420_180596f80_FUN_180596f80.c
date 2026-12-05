
undefined8 *
FUN_180596f80(undefined8 *param_1,ulonglong param_2,undefined8 *param_3,ulonglong param_4,
             ulonglong param_5)

{
  longlong lVar1;
  ulonglong uVar2;
  code *pcVar3;
  char cVar4;
  ulonglong uVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  
  uVar2 = param_1[2];
  if ((uVar2 < param_2) || ((ulonglong)param_3[2] < param_4)) {
    __Xout_of_range_std__YAXPEBD_Z(&UNK_1807c5858);
    pcVar3 = (code *)swi(3);
    puVar6 = (undefined8 *)(*pcVar3)();
    return puVar6;
  }
  uVar5 = param_3[2] - param_4;
  if (uVar5 < param_5) {
    param_5 = uVar5;
  }
  if (-uVar2 - 1 <= param_5) {
    __Xlength_error_std__YAXPEBD_Z(&UNK_1807c5848);
    pcVar3 = (code *)swi(3);
    puVar6 = (undefined8 *)(*pcVar3)();
    return puVar6;
  }
  if (param_5 != 0) {
    lVar1 = uVar2 + param_5;
    cVar4 = FUN_180578080(param_1,lVar1,0);
    if (cVar4 != '\0') {
      puVar7 = param_1;
      puVar6 = param_1;
      if (0xf < (ulonglong)param_1[3]) {
        puVar7 = (undefined8 *)*param_1;
        puVar6 = (undefined8 *)*param_1;
      }
      if (param_1[2] != param_2) {
        memmove((longlong)puVar7 + param_5 + param_2,(longlong)puVar6 + param_2);
      }
      if (param_1 == param_3) {
        if (param_2 < param_4) {
          param_4 = param_4 + param_5;
        }
        puVar7 = param_1;
        puVar6 = param_1;
        if (0xf < (ulonglong)param_1[3]) {
          puVar7 = (undefined8 *)*param_1;
          puVar6 = (undefined8 *)*param_1;
        }
        if (param_5 != 0) {
          memmove((longlong)puVar7 + param_2,(longlong)puVar6 + param_4,param_5);
        }
      }
      else {
        if (0xf < (ulonglong)param_3[3]) {
          param_3 = (undefined8 *)*param_3;
        }
        puVar6 = param_1;
        if (0xf < (ulonglong)param_1[3]) {
          puVar6 = (undefined8 *)*param_1;
        }
        if (param_5 != 0) {
          func_0x000180746604((longlong)puVar6 + param_2,(longlong)param_3 + param_4,param_5);
        }
      }
      param_1[2] = lVar1;
      puVar6 = param_1;
      if (0xf < (ulonglong)param_1[3]) {
        puVar6 = (undefined8 *)*param_1;
      }
      *(undefined1 *)((longlong)puVar6 + lVar1) = 0;
    }
  }
  return param_1;
}

