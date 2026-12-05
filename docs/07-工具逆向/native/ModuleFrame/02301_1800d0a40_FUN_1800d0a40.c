
void FUN_1800d0a40(undefined8 param_1,undefined8 *param_2)

{
  undefined8 local_res10;
  undefined1 local_res18 [16];
  
  FUN_1800d0aa0(param_2,param_1);
  FUN_1800d0140(param_2);
  local_res10 = *param_2;
  param_2[3] = param_2[2];
  FUN_1800d0b40(param_2 + 2,local_res18,param_2[2],0x10,&local_res10);
  param_2[5] = 7;
  param_2[6] = 8;
  return;
}

