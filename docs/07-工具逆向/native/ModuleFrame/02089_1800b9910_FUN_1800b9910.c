
undefined8 FUN_1800b9910(longlong param_1)

{
  void *pvVar1;
  longlong lVar2;
  int iVar3;
  longlong lVar4;
  
  lVar2 = *(longlong *)(param_1 + 0x148);
  if (lVar2 != 0) {
    iVar3 = 0;
    if (0 < *(int *)(lVar2 + 0x58490)) {
      lVar4 = 0;
      do {
        pvVar1 = *(void **)(lVar4 + 0x585a0 + lVar2);
        if (pvVar1 != (void *)0x0) {
          operator_delete__(pvVar1);
        }
        lVar2 = *(longlong *)(param_1 + 0x148);
        iVar3 = iVar3 + 1;
        lVar4 = lVar4 + 0x118;
      } while (iVar3 < *(int *)(lVar2 + 0x58490));
    }
    operator_delete(*(void **)(param_1 + 0x148));
  }
  return 0;
}

