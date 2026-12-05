
undefined8 * FUN_180006f70(longlong param_1)

{
  undefined8 *puVar1;
  
  if (param_1 == 0) {
    puVar1 = operator_new(0x28);
    if (puVar1 == (undefined8 *)0x0) {
      puVar1 = (undefined8 *)0x0;
    }
    else {
      *puVar1 = framework::ParamField::vftable;
      puVar1[1] = 0;
      FUN_180002750(puVar1);
    }
    return puVar1;
  }
  puVar1 = (undefined8 *)FUN_1800071a0();
  return puVar1;
}

