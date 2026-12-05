
void FUN_1801c6bc0(longlong param_1)

{
  undefined8 *puVar1;
  
  puVar1 = *(undefined8 **)(param_1 + 0x48);
  if ((puVar1 != DAT_1802b15e8) && (puVar1 != (undefined8 *)0x0)) {
    if (0xf < (ulonglong)puVar1[3]) {
      operator_delete((void *)*puVar1);
    }
    puVar1[3] = 0xf;
    puVar1[2] = 0;
    *(undefined1 *)puVar1 = 0;
    operator_delete(puVar1);
  }
  *(undefined8 *)(param_1 + 0x48) = 0;
  puVar1 = *(undefined8 **)(param_1 + 0x50);
  if ((puVar1 != DAT_1802b15e8) && (puVar1 != (undefined8 *)0x0)) {
    if (0xf < (ulonglong)puVar1[3]) {
      operator_delete((void *)*puVar1);
    }
    puVar1[3] = 0xf;
    puVar1[2] = 0;
    *(undefined1 *)puVar1 = 0;
    operator_delete(puVar1);
  }
  *(undefined8 *)(param_1 + 0x50) = 0;
  return;
}

