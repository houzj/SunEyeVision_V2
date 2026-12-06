
undefined8 * FUN_1800073a0(longlong param_1)

{
  undefined8 *puVar1;
  
  *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 4;
  if (*(longlong *)(param_1 + 0x20) != 0) {
    return *(undefined8 **)(param_1 + 0x20);
  }
  puVar1 = operator_new(0x28);
  if (puVar1 != (undefined8 *)0x0) {
    *puVar1 = vm::ModuleRstTime::vftable;
    puVar1[1] = 0;
    puVar1[2] = 0;
    puVar1[3] = 0;
    *(undefined4 *)(puVar1 + 4) = 0;
    *(undefined8 **)(param_1 + 0x20) = puVar1;
    return puVar1;
  }
  *(undefined8 *)(param_1 + 0x20) = 0;
  return (undefined8 *)0x0;
}

