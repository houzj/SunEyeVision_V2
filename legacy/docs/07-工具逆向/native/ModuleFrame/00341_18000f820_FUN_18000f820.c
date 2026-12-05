
undefined8 * FUN_18000f820(longlong param_1)

{
  undefined8 *puVar1;
  
  if (param_1 == 0) {
    puVar1 = operator_new(0x28);
    if (puVar1 == (undefined8 *)0x0) {
      puVar1 = (undefined8 *)0x0;
    }
    else {
      *puVar1 = vm::BytesData::vftable;
      puVar1[1] = 0;
      FUN_180003f20(puVar1);
    }
    return puVar1;
  }
  puVar1 = (undefined8 *)FUN_18000f9d0();
  return puVar1;
}

