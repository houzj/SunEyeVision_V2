
undefined4 * FUN_1801a5dd0(longlong param_1,undefined4 *param_2,undefined4 param_3)

{
  undefined4 uVar1;
  
  *(int *)(param_1 + 0x38) = *(int *)(param_1 + 0x38) + -1;
  uVar1 = FUN_1801a6160(param_1,param_3);
  *param_2 = uVar1;
  param_2[1] = *(undefined4 *)(param_1 + 0x38);
  return param_2;
}

