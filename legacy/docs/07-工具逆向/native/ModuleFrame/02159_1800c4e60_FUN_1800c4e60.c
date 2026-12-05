
undefined8 *
FUN_1800c4e60(longlong param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 uVar1;
  
  FUN_1800c3e40(param_1,20000,param_3,param_4,0,0xfffffffffffffffe);
  *param_2 = 0;
  param_2[1] = 0;
  uVar1 = FUN_18009f230();
  *param_2 = uVar1;
  param_2[2] = 0;
  param_2[3] = 0;
  param_2[4] = 0;
  *(undefined4 *)(param_2 + 7) = 0x3f800000;
  FUN_1800c6080(param_2,param_1 + 0x10);
  return param_2;
}

