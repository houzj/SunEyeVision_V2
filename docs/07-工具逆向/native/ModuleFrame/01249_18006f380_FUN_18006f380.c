
undefined8 * FUN_18006f380(undefined8 *param_1,byte param_2)

{
  *param_1 = std::_Func_base<int>::vftable;
  if ((param_2 & 1) != 0) {
    operator_delete(param_1);
  }
  return param_1;
}

