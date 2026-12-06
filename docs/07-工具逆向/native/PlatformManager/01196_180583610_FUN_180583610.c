
undefined2 * FUN_180583610(undefined2 *param_1,undefined8 param_2,undefined8 param_3)

{
  undefined8 uVar1;
  
  uVar1 = FUN_180582ad0(param_2,param_3,0,0xffffffffffffffff,0);
  *(undefined8 *)(param_1 + 0xc) = 7;
  *(undefined8 *)(param_1 + 8) = 0;
  *param_1 = 0;
  FUN_180582320(param_1,uVar1);
  return param_1;
}

