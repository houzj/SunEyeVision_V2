
void FUN_18006e8a0(longlong *param_1)

{
  longlong lVar1;
  ulonglong *puVar2;
  longlong lVar3;
  
  lVar3 = *param_1;
  if (lVar3 != 0) {
    lVar1 = param_1[1];
    if (lVar3 != lVar1) {
      puVar2 = (ulonglong *)(lVar3 + 0x20);
      do {
        if (0xf < *puVar2) {
          operator_delete((void *)puVar2[-3]);
        }
        *puVar2 = 0xf;
        puVar2[-1] = 0;
        lVar3 = lVar3 + 0x28;
        *(undefined1 *)(puVar2 + -3) = 0;
        puVar2 = puVar2 + 5;
      } while (lVar3 != lVar1);
    }
    operator_delete((void *)*param_1);
    *param_1 = 0;
    param_1[1] = 0;
    param_1[2] = 0;
  }
  return;
}

