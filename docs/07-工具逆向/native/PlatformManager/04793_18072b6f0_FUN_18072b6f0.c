
undefined1 *
FUN_18072b6f0(undefined1 *param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 uStackX_18;
  undefined8 uStackX_20;
  
  *(undefined8 *)(param_1 + 0x18) = 0xf;
  *(undefined8 *)(param_1 + 0x10) = 0;
  *param_1 = 0;
  uStackX_18 = param_3;
  uStackX_20 = param_4;
  FUN_18072b5a0(param_1,param_2,&uStackX_18,param_4,1,0xfffffffffffffffe);
  return param_1;
}

