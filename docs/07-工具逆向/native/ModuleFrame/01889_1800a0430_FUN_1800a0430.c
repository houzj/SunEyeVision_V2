
undefined8 *
FUN_1800a0430(undefined8 *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 uVar1;
  
  uVar1 = 0xfffffffffffffffe;
  param_1[6] = 0xf;
  param_1[5] = 0;
  *(undefined1 *)(param_1 + 3) = 0;
  FUN_1800a03b0(param_1 + 7);
  param_1[0x19] = 0;
  param_1[0x1a] = 0;
  FUN_1800a03b0(param_1 + 0x1c);
  *param_1 = 0;
  *(undefined4 *)(param_1 + 1) = 0;
  param_1[2] = 0;
  FUN_180006300(param_1 + 3,&DAT_18021cf35,0,param_4,uVar1);
  param_1[0x1b] = 0;
  return param_1;
}

