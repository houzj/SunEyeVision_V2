
undefined8 FUN_1801924c0(longlong param_1)

{
  void *pvVar1;
  undefined8 uVar2;
  
  *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 4;
  if (*(longlong *)(param_1 + 0x38) == 0) {
    pvVar1 = operator_new(0x50);
    uVar2 = 0;
    if (pvVar1 != (void *)0x0) {
      uVar2 = FUN_1801b54f0(pvVar1);
    }
    *(undefined8 *)(param_1 + 0x38) = uVar2;
  }
  else {
    uVar2 = *(undefined8 *)(param_1 + 0x38);
  }
  return uVar2;
}

