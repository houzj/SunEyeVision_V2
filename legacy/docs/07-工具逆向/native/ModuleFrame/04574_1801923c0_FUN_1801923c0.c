
undefined8 FUN_1801923c0(longlong param_1)

{
  void *pvVar1;
  undefined8 uVar2;
  
  *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x200;
  if (*(longlong *)(param_1 + 0xc0) == 0) {
    pvVar1 = operator_new(0x80);
    uVar2 = 0;
    if (pvVar1 != (void *)0x0) {
      uVar2 = FUN_1801b52e0(pvVar1);
    }
    *(undefined8 *)(param_1 + 0xc0) = uVar2;
  }
  else {
    uVar2 = *(undefined8 *)(param_1 + 0xc0);
  }
  return uVar2;
}

