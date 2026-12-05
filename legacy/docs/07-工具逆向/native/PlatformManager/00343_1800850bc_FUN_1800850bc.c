
void FUN_1800850bc(undefined8 param_1,undefined4 *param_2)

{
  int iVar1;
  
  *param_2 = 1;
  iVar1 = FUN_180084a64();
  if (iVar1 != 0) {
    *param_2 = 2;
    iVar1 = FUN_180084f34(param_1);
    if (iVar1 != 0) {
      *param_2 = 3;
      FUN_180084fec(param_1);
    }
  }
  return;
}

