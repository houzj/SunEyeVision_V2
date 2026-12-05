
void FUN_180022260(longlong param_1)

{
  void *pvVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  
  uVar3 = *(longlong *)(param_1 + 0x20) - *(longlong *)(param_1 + 0x18) >> 3;
  uVar2 = 0;
  if (uVar3 != 0) {
    do {
      pvVar1 = *(void **)(*(longlong *)(param_1 + 0x18) + uVar2 * 8);
      if (pvVar1 != (void *)0x0) {
        FUN_180022260(pvVar1);
        operator_delete(pvVar1);
      }
      uVar2 = uVar2 + 1;
    } while (uVar2 < uVar3);
  }
  if (*(void **)(param_1 + 0x18) != (void *)0x0) {
    operator_delete(*(void **)(param_1 + 0x18));
    *(undefined8 *)(param_1 + 0x18) = 0;
    *(undefined8 *)(param_1 + 0x20) = 0;
    *(undefined8 *)(param_1 + 0x28) = 0;
  }
  return;
}

