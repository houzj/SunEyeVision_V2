
undefined8 * FUN_180007410(longlong param_1)

{
  undefined8 *puVar1;
  
  *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 8;
  if (*(longlong *)(param_1 + 0x28) == 0) {
    puVar1 = operator_new(0x28);
    if (puVar1 == (undefined8 *)0x0) {
      puVar1 = (undefined8 *)0x0;
    }
    else {
      *puVar1 = vm::ProcedureInfo::vftable;
      puVar1[1] = 0;
      FUN_180008420(puVar1);
    }
    *(undefined8 **)(param_1 + 0x28) = puVar1;
  }
  else {
    puVar1 = *(undefined8 **)(param_1 + 0x28);
  }
  return puVar1;
}

