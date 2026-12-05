
undefined8 *
FUN_1801a8090(undefined8 *param_1,undefined8 param_2,undefined8 *param_3,undefined8 param_4)

{
  undefined8 uVar1;
  undefined8 uVar2;
  
  uVar2 = 0xfffffffffffffffe;
  *param_1 = 0;
  param_1[1] = 0;
  param_1[2] = *param_3;
  uVar1 = FUN_1801acd50();
  *param_1 = uVar1;
  FUN_1801a78b0(param_1,param_2,0,param_4,uVar2);
  return param_1;
}

