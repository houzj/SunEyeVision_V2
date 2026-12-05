
undefined8 * FUN_1801dbe80(longlong param_1)

{
  undefined8 *puVar1;
  
  if (param_1 != 0) {
    puVar1 = (undefined8 *)FUN_1801dc320(param_1,0);
    return puVar1;
  }
  puVar1 = operator_new(0x18);
  if (puVar1 != (undefined8 *)0x0) {
    *puVar1 = 0;
    puVar1[1] = 0;
    puVar1[2] = 0;
    return puVar1;
  }
  return (undefined8 *)0x0;
}

