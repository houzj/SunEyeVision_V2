
void FUN_180022780(longlong param_1)

{
  void *pvVar1;
  ulonglong uVar2;
  ulonglong uVar3;
  
  uVar2 = 0;
  *(undefined8 *)(param_1 + 0x380) = *(undefined8 *)(param_1 + 0x378);
  *(undefined8 *)(param_1 + 0x398) = *(undefined8 *)(param_1 + 0x390);
  uVar3 = *(longlong *)(param_1 + 0x3c0) - *(longlong *)(param_1 + 0x3b8) >> 3;
  if (uVar3 != 0) {
    do {
      pvVar1 = *(void **)(*(longlong *)(param_1 + 0x3b8) + uVar2 * 8);
      if (pvVar1 != (void *)0x0) {
        operator_delete(pvVar1);
      }
      uVar2 = uVar2 + 1;
    } while (uVar2 < uVar3);
  }
  *(undefined8 *)(param_1 + 0x3c0) = *(undefined8 *)(param_1 + 0x3b8);
  pvVar1 = *(void **)(param_1 + 0x3a8);
  if (pvVar1 != (void *)0x0) {
    FUN_180022260(pvVar1);
    operator_delete(pvVar1);
    *(undefined8 *)(param_1 + 0x3a8) = 0;
  }
  *(undefined8 *)(param_1 + 0x3d8) = *(undefined8 *)(param_1 + 0x3d0);
  *(undefined8 *)(param_1 + 0x3b0) = 0;
  FUN_180021410(param_1 + 0x18);
  return;
}

