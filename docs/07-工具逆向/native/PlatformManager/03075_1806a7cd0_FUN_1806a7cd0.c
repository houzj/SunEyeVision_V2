
undefined8 * FUN_1806a7cd0(undefined8 *param_1,undefined8 param_2,undefined2 param_3)

{
  ulonglong uVar1;
  code *pcVar2;
  undefined8 *puVar3;
  
  if (-param_1[2] - 1 < 2) {
    __Xlength_error_std__YAXPEBD_Z(&UNK_1807c5848);
    pcVar2 = (code *)swi(3);
    puVar3 = (undefined8 *)(*pcVar2)();
    return puVar3;
  }
  uVar1 = param_1[2] + 1;
  if (uVar1 < 0x7fffffffffffffff) {
    if ((ulonglong)param_1[3] < uVar1) {
      FUN_1805830a0(param_1,uVar1);
      if (uVar1 == 0) {
        return param_1;
      }
    }
    else if (uVar1 == 0) {
      param_1[2] = 0;
      if (7 < (ulonglong)param_1[3]) {
        *(undefined2 *)*param_1 = 0;
        return param_1;
      }
      *(undefined2 *)param_1 = 0;
      return param_1;
    }
    puVar3 = param_1;
    if (7 < (ulonglong)param_1[3]) {
      puVar3 = (undefined8 *)*param_1;
    }
    *(undefined2 *)((longlong)puVar3 + param_1[2] * 2) = param_3;
    param_1[2] = uVar1;
    puVar3 = param_1;
    if (7 < (ulonglong)param_1[3]) {
      puVar3 = (undefined8 *)*param_1;
    }
    *(undefined2 *)((longlong)puVar3 + uVar1 * 2) = 0;
    return param_1;
  }
  __Xlength_error_std__YAXPEBD_Z(&UNK_1807c5848);
  pcVar2 = (code *)swi(3);
  puVar3 = (undefined8 *)(*pcVar2)();
  return puVar3;
}

