
undefined8 FUN_180602130(undefined8 *param_1,undefined8 param_2)

{
  if ((int)param_2 < 1) {
    param_2 = 0xffffffff;
  }
  WaitForSingleObject(*param_1,param_2);
  CloseHandle(*param_1);
  *param_1 = 0;
  return 0;
}

