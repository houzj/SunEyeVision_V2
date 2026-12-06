
longlong * FUN_1800702f0(longlong param_1,longlong *param_2,longlong *param_3)

{
  longlong lVar1;
  undefined1 local_res8 [8];
  
  lVar1 = *param_3;
  *(longlong *)param_3[1] = *param_3;
  *(longlong *)(*param_3 + 8) = param_3[1];
  *(longlong *)(param_1 + 8) = *(longlong *)(param_1 + 8) + -1;
  FUN_18006f0c0(param_3 + 3,local_res8,*(undefined8 *)param_3[3],(undefined8 *)param_3[3]);
  operator_delete((void *)param_3[3]);
  operator_delete(param_3);
  *param_2 = lVar1;
  return param_2;
}

