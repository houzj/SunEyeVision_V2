
undefined8 * FUN_180007000(longlong param_1)

{
  undefined8 *puVar1;
  
  if (param_1 == 0) {
    puVar1 = operator_new(0x28);
    if (puVar1 == (undefined8 *)0x0) {
      puVar1 = (undefined8 *)0x0;
    }
    else {
      *puVar1 = framework::SingleIoField::vftable;
      puVar1[1] = 0;
      FUN_180003f20(puVar1);
    }
    return puVar1;
  }
  puVar1 = (undefined8 *)FUN_180007220();
  return puVar1;
}

