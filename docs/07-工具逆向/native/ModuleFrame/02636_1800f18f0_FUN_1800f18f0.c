
longlong * FUN_1800f18f0(longlong param_1,longlong *param_2,longlong *param_3)

{
  longlong lVar1;
  
  lVar1 = *param_3;
  *(longlong *)param_3[1] = *param_3;
  *(longlong *)(*param_3 + 8) = param_3[1];
  *(longlong *)(param_1 + 8) = *(longlong *)(param_1 + 8) + -1;
  FUN_180092990(param_3 + 4);
  operator_delete((void *)param_3[4]);
  operator_delete(param_3);
  *param_2 = lVar1;
  return param_2;
}

