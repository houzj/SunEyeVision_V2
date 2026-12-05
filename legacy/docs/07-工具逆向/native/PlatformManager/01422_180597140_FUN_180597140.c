
/* WARNING: Removing unreachable block (ram,0x000180577e74) */
/* WARNING: Removing unreachable block (ram,0x000180577e83) */
/* WARNING: Removing unreachable block (ram,0x000180577eda) */
/* WARNING: Removing unreachable block (ram,0x000180577e88) */
/* WARNING: Removing unreachable block (ram,0x000180577ed2) */
/* WARNING: Removing unreachable block (ram,0x000180577e8f) */
/* WARNING: Removing unreachable block (ram,0x000180577ed5) */
/* WARNING: Removing unreachable block (ram,0x000180577ee5) */
/* WARNING: Removing unreachable block (ram,0x000180577ef5) */
/* WARNING: Removing unreachable block (ram,0x000180577ef0) */
/* WARNING: Removing unreachable block (ram,0x000180577ef8) */
/* WARNING: Removing unreachable block (ram,0x000180577efc) */
/* WARNING: Removing unreachable block (ram,0x000180577e5d) */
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

undefined8 * FUN_180597140(undefined8 *param_1)

{
  code *pcVar1;
  undefined8 *puVar2;
  undefined8 *puVar3;
  ulonglong uVar4;
  
  *(undefined4 *)((longlong)param_1 + 0x14) = 0xffffffff;
  *param_1 = 0;
  *(undefined4 *)(param_1 + 1) = 0;
  FUN_180577de0(param_1 + 3,&UNK_1807c90ad);
  FUN_180577de0(param_1 + 7,&UNK_1807c90ad);
  FUN_180577de0(param_1 + 0xb,&UNK_1807c90ad);
  FUN_180577de0(param_1 + 0xf,&UNK_1807c90ad);
  puVar3 = param_1 + 0x13;
  *(undefined4 *)((longlong)param_1 + 0xc) = 1;
  *(undefined4 *)(param_1 + 2) = 1;
  uVar4 = param_1[0x16];
  puVar2 = puVar3;
  if (0xf < uVar4) {
    puVar2 = (undefined8 *)*puVar3;
  }
  if (puVar2 < &UNK_1807c90ae) {
    puVar2 = puVar3;
    if (0xf < uVar4) {
      puVar2 = (undefined8 *)*puVar3;
    }
    if (&UNK_1807c90ad < (undefined1 *)((longlong)puVar2 + param_1[0x15])) {
      puVar2 = puVar3;
      if (0xf < uVar4) {
        puVar2 = (undefined8 *)*puVar3;
      }
      uVar4 = (longlong)&UNK_1807c90ad - (longlong)puVar2;
      if (uVar4 <= (ulonglong)param_1[0x15]) {
        if (uVar4 <= (ulonglong)param_1[0x15]) {
          param_1[0x15] = uVar4;
          puVar2 = puVar3;
          if (0xf < (ulonglong)param_1[0x16]) {
            puVar2 = (undefined8 *)*puVar3;
          }
          *(undefined1 *)((longlong)puVar2 + uVar4) = 0;
          FUN_180578160(puVar3,0);
          return puVar3;
        }
        __Xout_of_range_std__YAXPEBD_Z(&UNK_1807c5858);
        pcVar1 = (code *)swi(3);
        puVar3 = (undefined8 *)(*pcVar1)();
        return puVar3;
      }
      __Xout_of_range_std__YAXPEBD_Z(&UNK_1807c5858);
      pcVar1 = (code *)swi(3);
      puVar3 = (undefined8 *)(*pcVar1)();
      return puVar3;
    }
  }
  param_1[0x15] = 0;
  if ((ulonglong)param_1[0x16] < 0x10) {
    *(undefined1 *)puVar3 = 0;
    return puVar3;
  }
  *(undefined1 *)*puVar3 = 0;
  return puVar3;
}

