
/* WARNING: Removing unreachable block (ram,0x000180577f6a) */
/* WARNING: Removing unreachable block (ram,0x000180577f56) */

undefined8 * FUN_1806c8da0(undefined8 param_1,undefined8 param_2,undefined8 *param_3)

{
  ulonglong uVar1;
  code *pcVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  
  puVar4 = (undefined8 *)FUN_1806f67c0();
  uVar1 = param_3[2];
  if (puVar4 == param_3) {
    if ((ulonglong)puVar4[2] < uVar1) {
      __Xout_of_range_std__YAXPEBD_Z(&UNK_1807c5858);
      pcVar2 = (code *)swi(3);
      puVar4 = (undefined8 *)(*pcVar2)();
      return puVar4;
    }
    puVar4[2] = uVar1;
    puVar3 = puVar4;
    if (0xf < (ulonglong)puVar4[3]) {
      puVar3 = (undefined8 *)*puVar4;
    }
    *(undefined1 *)((longlong)puVar3 + uVar1) = 0;
    FUN_180578160(puVar4,0);
  }
  else {
    if (uVar1 == 0xffffffffffffffff) {
      __Xlength_error_std__YAXPEBD_Z(&UNK_1807c5848);
      pcVar2 = (code *)swi(3);
      puVar4 = (undefined8 *)(*pcVar2)();
      return puVar4;
    }
    if ((ulonglong)puVar4[3] < uVar1) {
      FUN_180578230(puVar4,uVar1,puVar4[2]);
      if (uVar1 == 0) {
        return puVar4;
      }
    }
    else if (uVar1 == 0) {
      puVar4[2] = 0;
      if (0xf < (ulonglong)puVar4[3]) {
        *(undefined1 *)*puVar4 = 0;
        return puVar4;
      }
      *(undefined1 *)puVar4 = 0;
      return puVar4;
    }
    if (0xf < (ulonglong)param_3[3]) {
      param_3 = (undefined8 *)*param_3;
    }
    puVar3 = puVar4;
    if (0xf < (ulonglong)puVar4[3]) {
      puVar3 = (undefined8 *)*puVar4;
    }
    if (uVar1 != 0) {
      func_0x000180746604(puVar3,param_3,uVar1);
    }
    puVar4[2] = uVar1;
    puVar3 = puVar4;
    if (0xf < (ulonglong)puVar4[3]) {
      puVar3 = (undefined8 *)*puVar4;
    }
    *(undefined1 *)((longlong)puVar3 + uVar1) = 0;
  }
  return puVar4;
}

