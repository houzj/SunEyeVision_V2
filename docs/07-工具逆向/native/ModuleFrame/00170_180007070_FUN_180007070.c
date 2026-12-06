
undefined8 * FUN_180007070(longlong param_1)

{
  undefined8 *puVar1;
  
  if (param_1 == 0) {
    puVar1 = operator_new(0x30);
    if (puVar1 == (undefined8 *)0x0) {
      puVar1 = (undefined8 *)0x0;
    }
    else {
      *puVar1 = framework::SingleRunParamBinding::vftable;
      puVar1[1] = 0;
      FUN_1800052b0(puVar1);
    }
    return puVar1;
  }
  puVar1 = (undefined8 *)FUN_1800072a0();
  return puVar1;
}

