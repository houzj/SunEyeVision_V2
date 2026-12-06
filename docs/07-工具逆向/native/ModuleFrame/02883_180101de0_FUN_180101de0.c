
undefined8 * FUN_180101de0(undefined8 *param_1,byte param_2)

{
  *param_1 = tinyxml2::MemPool::vftable;
  if ((param_2 & 1) != 0) {
    operator_delete(param_1);
  }
  return param_1;
}

