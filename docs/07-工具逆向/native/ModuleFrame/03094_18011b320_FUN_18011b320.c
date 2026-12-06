
undefined8 * FUN_18011b320(undefined8 *param_1)

{
  undefined8 *puVar1;
  
  *param_1 = 0;
  param_1[1] = 0;
  param_1[2] = 0;
  param_1[3] = 0;
  param_1[4] = 0;
  puVar1 = operator_new(0x10);
  if (puVar1 == (undefined8 *)0x0) {
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
  *param_1 = puVar1;
  *puVar1 = 0;
  puVar1[1] = 0;
  *(undefined8 **)*param_1 = param_1;
  return param_1;
}

