
void FUN_18073b960(undefined8 param_1,undefined8 param_2)

{
  undefined4 uVar1;
  
  fflush(param_2);
  uVar1 = _fileno(param_2);
  func_0x000180745f2c(uVar1);
                    /* WARNING: Could not recover jumptable at 0x00018073b98a. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  fclose(param_2);
  return;
}

