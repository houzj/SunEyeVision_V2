
undefined8 * FUN_1800210f0(undefined8 *param_1,byte param_2)

{
  *param_1 = std::_Ref_count_base::vftable;
  if ((param_2 & 1) != 0) {
    operator_delete(param_1);
  }
  return param_1;
}

