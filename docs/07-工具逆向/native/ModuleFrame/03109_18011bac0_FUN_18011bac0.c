
undefined8 *
FUN_18011bac0(undefined8 *param_1,undefined8 param_2,undefined8 *param_3,undefined4 *param_4,
             undefined8 param_5,undefined8 param_6,undefined8 param_7,undefined8 param_8)

{
  *param_1 = FUN_180114190;
  FUN_18011d300(param_1 + 1,param_5,param_6,param_7,param_8);
  *(undefined4 *)(param_1 + 0xe) = *param_4;
  param_1[0xf] = *param_3;
  return param_1;
}

