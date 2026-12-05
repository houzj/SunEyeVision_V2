
undefined8 * FUN_18003e7d0(undefined8 *param_1,undefined8 param_2,undefined8 *param_3)

{
  longlong lVar1;
  code *pcVar2;
  char cVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  ulonglong uVar6;
  
  uVar6 = 0xffffffffffffffff;
  if (param_3[2] != -1) {
    uVar6 = param_3[2];
  }
  if (-param_1[2] - 1 <= uVar6) {
    std::_Xlength_error("string too long");
    pcVar2 = (code *)swi(3);
    puVar4 = (undefined8 *)(*pcVar2)();
    return puVar4;
  }
  if (uVar6 != 0) {
    lVar1 = param_1[2] + uVar6;
    cVar3 = FUN_18003f200(param_1,lVar1,0);
    if (cVar3 != '\0') {
      puVar5 = param_1;
      puVar4 = param_1;
      if (7 < (ulonglong)param_1[3]) {
        puVar5 = (undefined8 *)*param_1;
        puVar4 = (undefined8 *)*param_1;
      }
      if (param_1[2] != 0) {
        memmove((void *)((longlong)puVar5 + uVar6 * 2),puVar4,param_1[2] * 2);
      }
      if (param_1 == param_3) {
        puVar5 = param_1;
        puVar4 = param_1;
        if (7 < (ulonglong)param_1[3]) {
          puVar5 = (undefined8 *)*param_1;
          puVar4 = (undefined8 *)*param_1;
        }
        if (uVar6 != 0) {
          memmove(puVar5,puVar4,uVar6 * 2);
        }
      }
      else {
        if (7 < (ulonglong)param_3[3]) {
          param_3 = (undefined8 *)*param_3;
        }
        puVar4 = param_1;
        if (7 < (ulonglong)param_1[3]) {
          puVar4 = (undefined8 *)*param_1;
        }
        if (uVar6 != 0) {
          memcpy(puVar4,param_3,uVar6 * 2);
        }
      }
      param_1[2] = lVar1;
      puVar4 = param_1;
      if (7 < (ulonglong)param_1[3]) {
        puVar4 = (undefined8 *)*param_1;
      }
      *(undefined2 *)((longlong)puVar4 + lVar1 * 2) = 0;
    }
  }
  return param_1;
}

