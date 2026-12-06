
undefined8 * FUN_1801495a0(undefined8 *param_1,byte param_2)

{
  *param_1 = fmt::v5::internal::basic_buffer<wchar_t>::vftable;
  if ((param_2 & 1) != 0) {
    operator_delete(param_1);
  }
  return param_1;
}

