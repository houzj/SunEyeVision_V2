
undefined8 * FUN_1800fb7d0(undefined8 *param_1)

{
  undefined1 local_res8 [32];
  
  FUN_18006ec20(param_1,local_res8,*(undefined8 *)*param_1,(undefined8 *)*param_1);
  operator_delete((void *)*param_1);
  operator_delete(param_1);
  return param_1;
}

