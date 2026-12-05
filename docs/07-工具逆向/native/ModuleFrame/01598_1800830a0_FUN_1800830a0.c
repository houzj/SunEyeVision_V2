
undefined8 *
FUN_1800830a0(undefined8 *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined4 local_res10 [6];
  
  param_1[4] = 0;
  param_1[5] = 0;
  param_1[6] = 0;
  *param_1 = 0x4cbebc20;
  *(undefined4 *)(param_1 + 1) = 0;
  param_1[2] = 0;
  *(undefined4 *)(param_1 + 3) = 0;
  local_res10[0] = 0;
  FUN_180085410(param_1 + 4,param_2,local_res10,param_4,0xfffffffffffffffe);
  *(undefined2 *)(param_1 + 7) = 0;
  return param_1;
}

