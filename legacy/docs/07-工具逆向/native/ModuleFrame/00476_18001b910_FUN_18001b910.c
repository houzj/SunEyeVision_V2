
undefined8 * FUN_18001b910(undefined8 *param_1,byte param_2)

{
  *param_1 = fmt::v5::internal::basic_buffer<char>::vftable;
  if ((param_2 & 1) != 0) {
    operator_delete(param_1);
  }
  return param_1;
}

