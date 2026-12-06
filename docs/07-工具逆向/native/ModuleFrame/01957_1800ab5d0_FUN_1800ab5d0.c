
undefined2 * FUN_1800ab5d0(undefined2 *param_1,undefined8 param_2,undefined8 param_3)

{
  undefined8 uVar1;
  
  uVar1 = FUN_18003ea30(param_2,param_3,0,0xffffffffffffffff,0);
  *(undefined8 *)(param_1 + 0xc) = 7;
  *(undefined8 *)(param_1 + 8) = 0;
  *param_1 = 0;
  FUN_18003ee10(param_1,uVar1);
  return param_1;
}

