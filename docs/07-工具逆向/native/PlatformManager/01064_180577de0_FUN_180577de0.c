
/* WARNING: Removing unreachable block (ram,0x000180577fac) */
/* WARNING: Removing unreachable block (ram,0x000180577fb2) */
/* WARNING: Removing unreachable block (ram,0x000180577fc0) */
/* WARNING: Removing unreachable block (ram,0x000180577ff0) */
/* WARNING: Removing unreachable block (ram,0x000180577ff5) */
/* WARNING: Removing unreachable block (ram,0x000180578007) */
/* WARNING: Removing unreachable block (ram,0x000180577fff) */
/* WARNING: Removing unreachable block (ram,0x000180577fc9) */
/* WARNING: Removing unreachable block (ram,0x000180577fda) */
/* WARNING: Removing unreachable block (ram,0x000180577fe1) */
/* WARNING: Removing unreachable block (ram,0x000180577fe4) */
/* WARNING: Removing unreachable block (ram,0x00018057800f) */
/* WARNING: Removing unreachable block (ram,0x000180577feb) */
/* WARNING: Removing unreachable block (ram,0x000180578012) */
/* WARNING: Removing unreachable block (ram,0x000180578017) */
/* WARNING: Removing unreachable block (ram,0x000180578023) */
/* WARNING: Removing unreachable block (ram,0x000180578033) */
/* WARNING: Removing unreachable block (ram,0x00018057802e) */
/* WARNING: Removing unreachable block (ram,0x000180578036) */

undefined8 * FUN_180577de0(undefined8 *param_1,undefined8 *param_2,ulonglong param_3)

{
  code *pcVar1;
  undefined8 *puVar2;
  ulonglong uVar3;
  ulonglong uVar4;
  
  if (param_2 != (undefined8 *)0x0) {
    uVar3 = param_1[3];
    puVar2 = param_1;
    if (0xf < uVar3) {
      puVar2 = (undefined8 *)*param_1;
    }
    if (puVar2 <= param_2) {
      puVar2 = param_1;
      if (0xf < uVar3) {
        puVar2 = (undefined8 *)*param_1;
      }
      if (param_2 < (undefined8 *)((longlong)puVar2 + param_1[2])) {
        puVar2 = param_1;
        if (0xf < uVar3) {
          puVar2 = (undefined8 *)*param_1;
        }
        uVar3 = (longlong)param_2 - (longlong)puVar2;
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
        if (0xf < (ulonglong)param_1[3]) {
          puVar2 = (undefined8 *)*param_1;
        }
        *(undefined1 *)((longlong)puVar2 + uVar4) = 0;
        FUN_180578160(param_1,0);
        return param_1;
      }
    }
  }
  if (param_3 == 0xffffffffffffffff) {
    __Xlength_error_std__YAXPEBD_Z(&UNK_1807c5848);
    pcVar1 = (code *)swi(3);
    puVar2 = (undefined8 *)(*pcVar1)();
    return puVar2;
  }
  if ((ulonglong)param_1[3] < param_3) {
    FUN_180578230(param_1,param_3,param_1[2]);
  }
  else if (param_3 == 0) {
    param_1[2] = 0;
    if (0xf < (ulonglong)param_1[3]) {
      *(undefined1 *)*param_1 = 0;
      return param_1;
    }
    *(undefined1 *)param_1 = 0;
    return param_1;
  }
  if (param_3 != 0) {
    puVar2 = param_1;
    if (0xf < (ulonglong)param_1[3]) {
      puVar2 = (undefined8 *)*param_1;
    }
    if (param_3 != 0) {
      func_0x000180746604(puVar2,param_2,param_3);
    }
    param_1[2] = param_3;
    puVar2 = param_1;
    if (0xf < (ulonglong)param_1[3]) {
      puVar2 = (undefined8 *)*param_1;
    }
    *(undefined1 *)((longlong)puVar2 + param_3) = 0;
  }
  return param_1;
}

