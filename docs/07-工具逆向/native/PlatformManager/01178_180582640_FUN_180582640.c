
undefined8 *
FUN_180582640(undefined8 *param_1,undefined8 param_2,undefined8 param_3,ulonglong param_4)

{
  longlong lVar1;
  ulonglong uVar2;
  code *pcVar3;
  char cVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  
  uVar2 = param_1[3];
  puVar5 = param_1;
  if (7 < uVar2) {
    puVar5 = (undefined8 *)*param_1;
  }
  if (puVar5 < &UNK_1807c96f1) {
    puVar5 = param_1;
    if (7 < uVar2) {
      puVar5 = (undefined8 *)*param_1;
    }
    if (&UNK_1807c96f0 < (undefined *)((longlong)puVar5 + param_1[2] * 2)) {
      puVar5 = param_1;
      if (7 < uVar2) {
        puVar5 = (undefined8 *)*param_1;
      }
      puVar5 = (undefined8 *)
               FUN_180582d60(param_1,uVar2,param_1,(longlong)&UNK_1807c96f0 - (longlong)puVar5 >> 1,
                             param_4);
      return puVar5;
    }
  }
  if (-param_1[2] - 1 <= param_4) {
    __Xlength_error_std__YAXPEBD_Z(&UNK_1807c5848);
    pcVar3 = (code *)swi(3);
    puVar5 = (undefined8 *)(*pcVar3)();
    return puVar5;
  }
  if (param_4 != 0) {
    lVar1 = param_1[2] + param_4;
    cVar4 = FUN_180582ed0(param_1,lVar1,0);
    if (cVar4 != '\0') {
      puVar6 = param_1;
      puVar5 = param_1;
      if (7 < (ulonglong)param_1[3]) {
        puVar6 = (undefined8 *)*param_1;
        puVar5 = (undefined8 *)*param_1;
      }
      if (param_1[2] != 0) {
        memmove((longlong)puVar6 + param_4 * 2,puVar5,param_1[2] * 2);
      }
      puVar5 = param_1;
      if (7 < (ulonglong)param_1[3]) {
        puVar5 = (undefined8 *)*param_1;
      }
      if (param_4 != 0) {
        func_0x000180746604(puVar5,&UNK_1807c96f0,param_4 * 2);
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

