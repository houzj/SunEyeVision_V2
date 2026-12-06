
void FUN_18018d1e0(undefined8 param_1,ulonglong *param_2,ulonglong *param_3)

{
  ulonglong *puVar1;
  ulonglong *puVar2;
  
  if (param_2 != param_3) {
    puVar2 = param_2 + 7;
    do {
      if (0xf < *puVar2) {
        operator_delete((void *)puVar2[-3]);
      }
      *puVar2 = 0xf;
      puVar2[-1] = 0;
      *(undefined1 *)(puVar2 + -3) = 0;
      if (0xf < puVar2[-4]) {
        operator_delete((void *)puVar2[-7]);
      }
      puVar2[-4] = 0xf;
      puVar2[-5] = 0;
      *(undefined1 *)(puVar2 + -7) = 0;
      puVar1 = puVar2 + 3;
      puVar2 = puVar2 + 10;
    } while (puVar1 != param_3);
  }
  return;
}

