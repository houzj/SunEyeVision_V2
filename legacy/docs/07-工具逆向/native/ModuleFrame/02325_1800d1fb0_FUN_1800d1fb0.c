
undefined8 * FUN_1800d1fb0(undefined8 *param_1,undefined8 *param_2)

{
  undefined8 uVar1;
  undefined8 local_res10;
  undefined1 local_res18 [16];
  
  *param_1 = 0;
  param_1[1] = 0;
  uVar1 = FUN_180091a10(param_1,0,0);
  *param_1 = uVar1;
  param_1[2] = 0;
  param_1[3] = 0;
  param_1[4] = 0;
  *(undefined4 *)(param_1 + 7) = 0x3f800000;
  FUN_1800d0aa0(param_2,param_1);
  FUN_1800d0140(param_2);
  local_res10 = *param_2;
  uVar1 = param_2[2];
  param_2[3] = uVar1;
  FUN_1800d0b40(param_2 + 2,local_res18,uVar1,0x10,&local_res10);
  param_2[5] = 7;
  param_2[6] = 8;
  return param_1;
}

