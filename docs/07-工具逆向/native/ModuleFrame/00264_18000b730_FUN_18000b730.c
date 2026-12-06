
undefined8 * FUN_18000b730(undefined8 param_1,longlong param_2)

{
  undefined8 *puVar1;
  
  puVar1 = operator_new(0x60);
  if (puVar1 != (undefined8 *)0x0) {
    *puVar1 = vm::ModuleResult::vftable;
    puVar1[1] = 0;
    puVar1[7] = 0;
    puVar1[8] = 0;
    puVar1[9] = 0;
    *(undefined4 *)((longlong)puVar1 + 0x14) = 0;
    *(undefined4 *)(puVar1 + 3) = 1;
    *(undefined4 *)((longlong)puVar1 + 0x1c) = 1;
    puVar1[4] = 0;
    puVar1[5] = 0;
    puVar1[6] = 0;
    puVar1[10] = 0;
    *(undefined4 *)(puVar1 + 0xb) = 0;
    *(undefined4 *)(puVar1 + 2) = 0;
  }
  if (param_2 != 0) {
    FUN_180006920(param_2,puVar1);
  }
  return puVar1;
}

