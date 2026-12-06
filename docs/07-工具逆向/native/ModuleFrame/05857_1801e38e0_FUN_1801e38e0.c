
undefined8 FUN_1801e38e0(undefined8 *param_1)

{
  int *piVar1;
  
  if (((param_1 != (undefined8 *)0x0) && (piVar1 = (int *)*param_1, piVar1 != (int *)0x0)) &&
     (*piVar1 == -0x3b3f0012)) {
    *piVar1 = 0;
    free((void *)*param_1);
    *param_1 = 0;
    return 0;
  }
  return 0x16;
}

