
void FUN_18016beb0(undefined8 *param_1,int param_2)

{
  undefined8 *puVar1;
  undefined1 *puVar2;
  
  if (*(int *)(param_1 + 1) != param_2) {
    if ((*(int *)(param_1 + 1) == 9) &&
       (puVar1 = (undefined8 *)*param_1, puVar1 != (undefined8 *)0x0)) {
      if (0xf < (ulonglong)puVar1[3]) {
        operator_delete((void *)*puVar1);
      }
      puVar1[3] = 0xf;
      puVar1[2] = 0;
      *(undefined1 *)puVar1 = 0;
      operator_delete(puVar1);
    }
    *(int *)(param_1 + 1) = param_2;
    if (param_2 == 9) {
      puVar2 = operator_new(0x20);
      if (puVar2 != (undefined1 *)0x0) {
        *(undefined8 *)(puVar2 + 0x18) = 0xf;
        *(undefined8 *)(puVar2 + 0x10) = 0;
        *puVar2 = 0;
        *param_1 = puVar2;
        return;
      }
      *param_1 = 0;
    }
  }
  return;
}

