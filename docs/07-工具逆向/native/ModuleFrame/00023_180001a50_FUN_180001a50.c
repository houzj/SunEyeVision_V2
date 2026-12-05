
void FUN_180001a50(undefined8 *param_1,undefined8 *param_2)

{
  undefined8 *puVar1;
  
  puVar1 = (undefined8 *)*param_1;
  if ((puVar1 != param_2) && (puVar1 != (undefined8 *)0x0)) {
    if (0xf < (ulonglong)puVar1[3]) {
      operator_delete((void *)*puVar1);
    }
    puVar1[3] = 0xf;
    puVar1[2] = 0;
    *(undefined1 *)puVar1 = 0;
    operator_delete(puVar1);
    *param_1 = 0;
    return;
  }
  *param_1 = 0;
  return;
}

