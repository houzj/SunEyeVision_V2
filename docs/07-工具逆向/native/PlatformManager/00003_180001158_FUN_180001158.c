
void FUN_180001158(undefined8 *param_1)

{
  undefined8 *puVar1;
  
  while (param_1 != (undefined8 *)0x0) {
    puVar1 = (undefined8 *)*param_1;
    if ((*(uint *)(param_1 + 3) & 0x100) == 0) {
      if (param_1[2] != 0) {
        FUN_180001158();
      }
      if (((*(uint *)(param_1 + 3) & 0x100) == 0) && (param_1[4] != 0)) {
        (*pcRam0000000180852200)();
      }
    }
    if (param_1[7] != 0) {
      (*pcRam0000000180852200)();
    }
    (*pcRam0000000180852200)(param_1);
    param_1 = puVar1;
  }
  return;
}

