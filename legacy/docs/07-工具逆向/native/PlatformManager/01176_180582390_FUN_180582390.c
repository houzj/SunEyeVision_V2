
undefined8 * FUN_180582390(undefined8 *param_1,undefined8 *param_2,ulonglong param_3)

{
  code *pcVar1;
  undefined8 *puVar2;
  ulonglong uVar3;
  undefined8 *puVar4;
  ulonglong uVar5;
  
  if (param_2 != (undefined8 *)0x0) {
    uVar5 = param_1[3];
    puVar2 = param_1;
    if (7 < uVar5) {
      puVar2 = (undefined8 *)*param_1;
    }
    if (puVar2 <= param_2) {
      puVar2 = param_1;
      if (7 < uVar5) {
        puVar2 = (undefined8 *)*param_1;
      }
      if (param_2 < (undefined8 *)((longlong)puVar2 + param_1[2] * 2)) {
        puVar2 = param_1;
        if (7 < uVar5) {
          puVar2 = (undefined8 *)*param_1;
        }
        uVar5 = (longlong)param_2 - (longlong)puVar2 >> 1;
        if (uVar5 <= (ulonglong)param_1[2]) {
          uVar3 = param_1[2] - uVar5;
          if (uVar3 < param_3) {
            param_3 = uVar3;
          }
          if (param_3 < -param_1[2] - 1) {
            if (param_3 != 0) {
              uVar3 = param_1[2] + param_3;
              if (0x7ffffffffffffffe < uVar3) {
                __Xlength_error_std__YAXPEBD_Z(&UNK_1807c5848);
                pcVar1 = (code *)swi(3);
                puVar2 = (undefined8 *)(*pcVar1)();
                return puVar2;
              }
              if ((ulonglong)param_1[3] < uVar3) {
                FUN_1805830a0(param_1,uVar3);
                if (uVar3 == 0) {
                  return param_1;
                }
              }
              else if (uVar3 == 0) {
                param_1[2] = 0;
                if (7 < (ulonglong)param_1[3]) {
                  *(undefined2 *)*param_1 = 0;
                  return param_1;
                }
                *(undefined2 *)param_1 = 0;
                return param_1;
              }
              puVar2 = param_1;
              if (7 < (ulonglong)param_1[3]) {
                puVar2 = (undefined8 *)*param_1;
              }
              puVar4 = param_1;
              if (7 < (ulonglong)param_1[3]) {
                puVar4 = (undefined8 *)*param_1;
              }
              if (param_3 != 0) {
                func_0x000180746604((longlong)puVar4 + param_1[2] * 2,(longlong)puVar2 + uVar5 * 2,
                                    param_3 * 2);
              }
              param_1[2] = uVar3;
              puVar2 = param_1;
              if (7 < (ulonglong)param_1[3]) {
                puVar2 = (undefined8 *)*param_1;
              }
              *(undefined2 *)((longlong)puVar2 + uVar3 * 2) = 0;
            }
            return param_1;
          }
          __Xlength_error_std__YAXPEBD_Z(&UNK_1807c5848);
          pcVar1 = (code *)swi(3);
          puVar2 = (undefined8 *)(*pcVar1)();
          return puVar2;
        }
        __Xout_of_range_std__YAXPEBD_Z(&UNK_1807c5858);
        pcVar1 = (code *)swi(3);
        puVar2 = (undefined8 *)(*pcVar1)();
        return puVar2;
      }
    }
  }
  if (-param_1[2] - 1 <= param_3) {
    __Xlength_error_std__YAXPEBD_Z(&UNK_1807c5848);
    pcVar1 = (code *)swi(3);
    puVar2 = (undefined8 *)(*pcVar1)();
    return puVar2;
  }
  if (param_3 != 0) {
    uVar5 = param_1[2] + param_3;
    if (0x7ffffffffffffffe < uVar5) {
      __Xlength_error_std__YAXPEBD_Z(&UNK_1807c5848);
      pcVar1 = (code *)swi(3);
      puVar2 = (undefined8 *)(*pcVar1)();
      return puVar2;
    }
    if ((ulonglong)param_1[3] < uVar5) {
      FUN_1805830a0(param_1,uVar5);
      if (uVar5 == 0) {
        return param_1;
      }
    }
    else if (uVar5 == 0) {
      param_1[2] = 0;
      if (7 < (ulonglong)param_1[3]) {
        *(undefined2 *)*param_1 = 0;
        return param_1;
      }
      *(undefined2 *)param_1 = 0;
      return param_1;
    }
    puVar2 = param_1;
    if (7 < (ulonglong)param_1[3]) {
      puVar2 = (undefined8 *)*param_1;
    }
    if (param_3 != 0) {
      func_0x000180746604((longlong)puVar2 + param_1[2] * 2,param_2,param_3 * 2);
    }
    param_1[2] = uVar5;
    puVar2 = param_1;
    if (7 < (ulonglong)param_1[3]) {
      puVar2 = (undefined8 *)*param_1;
    }
    *(undefined2 *)((longlong)puVar2 + uVar5 * 2) = 0;
  }
  return param_1;
}

