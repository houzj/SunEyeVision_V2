
undefined8 * FUN_180007490(longlong param_1)

{
  undefined8 *puVar1;
  
  *(uint *)(param_1 + 0x10) = *(uint *)(param_1 + 0x10) | 0x10;
  if (*(longlong *)(param_1 + 0x30) == 0) {
    puVar1 = operator_new(0x30);
    if (puVar1 == (undefined8 *)0x0) {
      puVar1 = (undefined8 *)0x0;
    }
    else {
      *puVar1 = vm::ModuleInfo::vftable;
      puVar1[1] = 0;
      FUN_180008c50(puVar1);
    }
    *(undefined8 **)(param_1 + 0x30) = puVar1;
  }
  else {
    puVar1 = *(undefined8 **)(param_1 + 0x30);
  }
  return puVar1;
}

