
undefined8 * FUN_180007580(longlong param_1)

{
  undefined8 *puVar1;
  
  *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x40;
  if (*(longlong *)(param_1 + 0x50) != 0) {
    return *(undefined8 **)(param_1 + 0x50);
  }
  puVar1 = operator_new(0x28);
  if (puVar1 != (undefined8 *)0x0) {
    *puVar1 = vm::TimeRecord::vftable;
    puVar1[1] = 0;
    *(undefined8 *)((longlong)puVar1 + 0x14) = 0;
    *(undefined8 *)((longlong)puVar1 + 0x1c) = 0;
    *(undefined4 *)(puVar1 + 2) = 0;
    *(undefined8 **)(param_1 + 0x50) = puVar1;
    return puVar1;
  }
  *(undefined8 *)(param_1 + 0x50) = 0;
  return (undefined8 *)0x0;
}

