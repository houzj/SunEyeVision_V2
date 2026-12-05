
void FUN_18006f270(undefined8 *param_1)

{
  undefined8 local_res8;
  undefined1 local_res10 [24];
  
  FUN_180070380();
  local_res8 = *param_1;
  param_1[3] = param_1[2];
  FUN_1800705b0(param_1 + 2,local_res10,param_1[2],0x10,&local_res8);
  param_1[5] = 7;
  param_1[6] = 8;
  return;
}

