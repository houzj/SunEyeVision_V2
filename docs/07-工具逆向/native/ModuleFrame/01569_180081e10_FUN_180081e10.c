
undefined8 * FUN_180081e10(undefined8 *param_1,undefined8 *param_2)

{
  undefined8 uVar1;
  longlong lVar2;
  longlong lVar3;
  
  uVar1 = *param_1;
  lVar2 = param_1[4];
  param_2[1] = 0;
  lVar3 = param_1[3];
  *param_2 = uVar1;
  param_2[2] = lVar2 + lVar3;
  return param_2;
}

