
undefined8 FUN_180192510(longlong param_1)

{
  void *pvVar1;
  undefined8 uVar2;
  
  *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x400;
  if (*(longlong *)(param_1 + 200) == 0) {
    pvVar1 = operator_new(0x30);
    uVar2 = 0;
    if (pvVar1 != (void *)0x0) {
      uVar2 = FUN_1801b5540(pvVar1);
    }
    *(undefined8 *)(param_1 + 200) = uVar2;
  }
  else {
    uVar2 = *(undefined8 *)(param_1 + 200);
  }
  return uVar2;
}

