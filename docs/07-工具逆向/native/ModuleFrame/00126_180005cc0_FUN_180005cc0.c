
undefined8 * FUN_180005cc0(undefined8 param_1,longlong param_2)

{
  undefined8 *puVar1;
  
  puVar1 = operator_new(0x38);
  if (puVar1 != (undefined8 *)0x0) {
    *puVar1 = framework::RunParamBindingConfig::vftable;
    puVar1[1] = 0;
    puVar1[3] = 0;
    puVar1[4] = 0;
    puVar1[5] = 0;
    puVar1[2] = 0;
    *(undefined4 *)(puVar1 + 6) = 0;
  }
  if (param_2 != 0) {
    FUN_180006920(param_2,puVar1);
  }
  return puVar1;
}

