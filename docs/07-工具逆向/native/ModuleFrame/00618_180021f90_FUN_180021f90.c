
undefined2 * FUN_180021f90(undefined2 *param_1)

{
  ulonglong uVar1;
  undefined2 *puVar2;
  ulonglong uVar3;
  
  uVar1 = 0;
  puVar2 = param_1 + 0x20;
  param_1[0x21] = 0x101;
  *(undefined8 *)(param_1 + 0x22) = 0xffffffffffffffff;
  *puVar2 = 0;
  *(undefined4 *)(param_1 + 0x26) = 0xffffffff;
  *(undefined8 *)(param_1 + 0x28) = 0;
  *(undefined8 *)(param_1 + 0x2c) = 0;
  *(undefined8 *)(param_1 + 0x30) = 0;
  uVar3 = (ulonglong)((longlong)puVar2 + (1 - (longlong)param_1)) >> 1;
  if (puVar2 < param_1) {
    uVar3 = uVar1;
  }
  *(undefined8 *)(param_1 + 0x34) = 0;
  *(undefined4 *)(param_1 + 0x38) = 0;
  *(undefined4 *)(param_1 + 0x3a) = 0xfffffffe;
  *(undefined4 *)(param_1 + 0x3c) = 0;
  puVar2 = param_1;
  if (uVar3 != 0) {
    do {
      uVar1 = uVar1 + 1;
      *puVar2 = 0;
      puVar2 = puVar2 + 1;
    } while (uVar1 != uVar3);
  }
  return param_1;
}

