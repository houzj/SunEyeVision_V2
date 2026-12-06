
void FUN_18015ded0(undefined8 *param_1)

{
  undefined8 *puVar1;
  
  while (param_1 != (undefined8 *)0x0) {
    puVar1 = (undefined8 *)*param_1;
    free(param_1);
    param_1 = puVar1;
  }
  return;
}

