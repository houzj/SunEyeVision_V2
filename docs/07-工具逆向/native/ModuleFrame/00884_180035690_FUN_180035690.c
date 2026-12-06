
void FUN_180035690(undefined8 param_1,undefined8 *param_2,undefined8 *param_3)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  
  if (param_2 != param_3) {
    puVar2 = param_2 + 3;
    do {
      if ((void *)*puVar2 != (void *)0x0) {
        operator_delete((void *)*puVar2);
        *puVar2 = 0;
        puVar2[1] = 0;
        puVar2[2] = 0;
      }
      if ((void *)puVar2[-3] != (void *)0x0) {
        operator_delete((void *)puVar2[-3]);
        puVar2[-3] = 0;
        puVar2[-2] = 0;
        puVar2[-1] = 0;
      }
      puVar1 = puVar2 + 4;
      puVar2 = puVar2 + 7;
    } while (puVar1 != param_3);
  }
  return;
}

