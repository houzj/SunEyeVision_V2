
void FUN_1801acd50(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  void *pvVar1;
  
  if (*(longlong *)(param_1 + 0x10) == 0) {
    pvVar1 = malloc(0x28);
  }
  else {
    pvVar1 = (void *)FUN_1801a7550(*(longlong *)(param_1 + 0x10),0x28,param_3,param_4,
                                   0xfffffffffffffffe);
  }
  if (pvVar1 != (void *)0x0) {
    *(void **)pvVar1 = pvVar1;
  }
  if ((undefined8 *)((longlong)pvVar1 + 8) != (undefined8 *)0x0) {
    *(undefined8 *)((longlong)pvVar1 + 8) = pvVar1;
  }
  if ((undefined8 *)((longlong)pvVar1 + 0x10) != (undefined8 *)0x0) {
    *(undefined8 *)((longlong)pvVar1 + 0x10) = pvVar1;
  }
  *(undefined2 *)((longlong)pvVar1 + 0x18) = 0x101;
  return;
}

