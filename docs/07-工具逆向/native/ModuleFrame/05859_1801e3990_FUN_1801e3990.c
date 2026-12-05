
undefined8 FUN_1801e3990(undefined8 *param_1,uint param_2)

{
  int *piVar1;
  
  if ((((param_1 != (undefined8 *)0x0) && (piVar1 = (int *)*param_1, piVar1 != (int *)0x0)) &&
      (*piVar1 == -0x3b3f0012)) && (param_2 < 2)) {
    piVar1[6] = param_2;
    return 0;
  }
  return 0x16;
}

