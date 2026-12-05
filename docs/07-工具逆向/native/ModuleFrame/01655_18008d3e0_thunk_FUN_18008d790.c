
void thunk_FUN_18008d790(undefined8 *param_1)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  
  puVar2 = (undefined8 *)*param_1;
  if (puVar2 != (undefined8 *)0x0) {
    puVar1 = (undefined8 *)param_1[1];
    for (; puVar2 != puVar1; puVar2 = puVar2 + 4) {
      if (0xf < (ulonglong)puVar2[3]) {
        operator_delete((void *)*puVar2);
      }
      puVar2[3] = 0xf;
      puVar2[2] = 0;
      *(undefined1 *)puVar2 = 0;
    }
    operator_delete((void *)*param_1);
    *param_1 = 0;
    param_1[1] = 0;
    param_1[2] = 0;
  }
  return;
}

