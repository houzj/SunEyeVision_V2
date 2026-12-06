
/* WARNING: Removing unreachable block (ram,0x000180582583) */
/* WARNING: Removing unreachable block (ram,0x000180582592) */
/* WARNING: Removing unreachable block (ram,0x0001805825a0) */
/* WARNING: Removing unreachable block (ram,0x0001805825d3) */
/* WARNING: Removing unreachable block (ram,0x0001805825d8) */
/* WARNING: Removing unreachable block (ram,0x0001805825ec) */
/* WARNING: Removing unreachable block (ram,0x0001805825e4) */
/* WARNING: Removing unreachable block (ram,0x0001805825a9) */
/* WARNING: Removing unreachable block (ram,0x0001805825bd) */
/* WARNING: Removing unreachable block (ram,0x0001805825c4) */
/* WARNING: Removing unreachable block (ram,0x0001805825c7) */
/* WARNING: Removing unreachable block (ram,0x0001805825f4) */
/* WARNING: Removing unreachable block (ram,0x0001805825ce) */
/* WARNING: Removing unreachable block (ram,0x0001805825f7) */
/* WARNING: Removing unreachable block (ram,0x0001805825fc) */
/* WARNING: Removing unreachable block (ram,0x000180582609) */
/* WARNING: Removing unreachable block (ram,0x000180582619) */
/* WARNING: Removing unreachable block (ram,0x000180582614) */
/* WARNING: Removing unreachable block (ram,0x00018058261c) */

undefined8 * FUN_180582c10(undefined8 *param_1,undefined8 *param_2,ulonglong param_3)

{
  code *pcVar1;
  undefined8 *puVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  
  if (param_2 != (undefined8 *)0x0) {
    uVar3 = param_1[3];
    puVar2 = param_1;
    if (7 < uVar3) {
      puVar2 = (undefined8 *)*param_1;
    }
    if (puVar2 <= param_2) {
      puVar2 = param_1;
      if (7 < uVar3) {
        puVar2 = (undefined8 *)*param_1;
      }
      if (param_2 < (undefined8 *)((longlong)puVar2 + param_1[2] * 2)) {
        puVar2 = param_1;
        if (7 < uVar3) {
          puVar2 = (undefined8 *)*param_1;
        }
        uVar3 = (longlong)param_2 - (longlong)puVar2 >> 1;
        if ((ulonglong)param_1[2] < uVar3) {
          __Xout_of_range_std__YAXPEBD_Z(&UNK_1807c5858);
          pcVar1 = (code *)swi(3);
          puVar2 = (undefined8 *)(*pcVar1)();
          return puVar2;
        }
        uVar4 = param_1[2] - uVar3;
        if (param_3 < uVar4) {
          uVar4 = param_3;
        }
        uVar4 = uVar4 + uVar3;
        if ((ulonglong)param_1[2] < uVar4) {
          __Xout_of_range_std__YAXPEBD_Z(&UNK_1807c5858);
          pcVar1 = (code *)swi(3);
          puVar2 = (undefined8 *)(*pcVar1)();
          return puVar2;
        }
        param_1[2] = uVar4;
        puVar2 = param_1;
        if (7 < (ulonglong)param_1[3]) {
          puVar2 = (undefined8 *)*param_1;
        }
        *(undefined2 *)((longlong)puVar2 + uVar4 * 2) = 0;
        FUN_180581810(param_1,0);
        return param_1;
      }
    }
  }
  if (0x7ffffffffffffffe < param_3) {
    __Xlength_error_std__YAXPEBD_Z(&UNK_1807c5848);
    pcVar1 = (code *)swi(3);
    puVar2 = (undefined8 *)(*pcVar1)();
    return puVar2;
  }
  if ((ulonglong)param_1[3] < param_3) {
    FUN_1805830a0(param_1,param_3,param_1[2]);
  }
  else if (param_3 == 0) {
    param_1[2] = 0;
    if (7 < (ulonglong)param_1[3]) {
      *(undefined2 *)*param_1 = 0;
      return param_1;
    }
    *(undefined2 *)param_1 = 0;
    return param_1;
  }
  if (param_3 != 0) {
    puVar2 = param_1;
    if (7 < (ulonglong)param_1[3]) {
      puVar2 = (undefined8 *)*param_1;
    }
    if (param_3 != 0) {
      func_0x000180746604(puVar2,param_2,param_3 * 2);
    }
    param_1[2] = param_3;
    puVar2 = param_1;
    if (7 < (ulonglong)param_1[3]) {
      puVar2 = (undefined8 *)*param_1;
    }
    *(undefined2 *)((longlong)puVar2 + param_3 * 2) = 0;
  }
  return param_1;
}

