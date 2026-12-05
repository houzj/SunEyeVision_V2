
undefined8 * FUN_18000f8b0(longlong param_1)

{
  undefined8 *puVar1;
  
  if (param_1 != 0) {
    puVar1 = (undefined8 *)FUN_18000fa50();
    return puVar1;
  }
  puVar1 = operator_new(0x38);
  if (puVar1 != (undefined8 *)0x0) {
    *puVar1 = vm::ModuleResultPB::vftable;
    puVar1[1] = 0;
    puVar1[3] = 0;
    puVar1[4] = 0;
    puVar1[5] = 0;
    FUN_18000c800(puVar1);
  }
  return puVar1;
}

