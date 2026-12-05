
undefined8 * FUN_180021b30(undefined8 *param_1)

{
  ulonglong uVar1;
  undefined8 *puVar2;
  ulonglong uVar3;
  
  *(undefined4 *)(param_1 + 3) = 0x3003b;
  *param_1 = 0xe11ab1a1e011cfd0;
  uVar1 = 0;
  *(undefined4 *)((longlong)param_1 + 0x1c) = 0x9fffe;
  param_1[4] = 6;
  *(undefined4 *)((longlong)param_1 + 0x2c) = 1;
  *(undefined4 *)((longlong)param_1 + 0x3c) = 0xfffffffe;
  *(undefined4 *)((longlong)param_1 + 0x44) = 0xfffffffe;
  puVar2 = param_1 + 10;
  param_1[1] = 0;
  param_1[2] = 0;
  *(undefined4 *)(param_1 + 5) = 0;
  param_1[6] = 1;
  *(undefined4 *)(param_1 + 7) = 0x1000;
  *(undefined4 *)(param_1 + 8) = 0;
  param_1[9] = 0;
  uVar3 = (ulonglong)((longlong)(param_1 + 0x40) + (3 - (longlong)puVar2)) >> 2;
  if (param_1 + 0x40 < puVar2) {
    uVar3 = uVar1;
  }
  if (uVar3 != 0) {
    do {
      uVar1 = uVar1 + 1;
      *(undefined4 *)puVar2 = 0xffffffff;
      puVar2 = (undefined8 *)((longlong)puVar2 + 4);
    } while (uVar1 != uVar3);
  }
  FUN_180021ec0(param_1);
  return param_1;
}

