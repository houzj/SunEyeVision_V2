
undefined1 *
FUN_1801d9ac0(undefined1 *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 local_res18;
  undefined8 local_res20;
  
  *(undefined8 *)(param_1 + 0x18) = 0xf;
  *(undefined8 *)(param_1 + 0x10) = 0;
  *param_1 = 0;
  local_res18 = param_3;
  local_res20 = param_4;
  FUN_1801d9970(param_1,param_2,&local_res18,param_4,1,0xfffffffffffffffe);
  return param_1;
}

