
undefined8 * FUN_180149540(undefined8 *param_1,uint param_2)

{
  *param_1 = fmt::v5::basic_memory_buffer<wchar_t,500,std::allocator<wchar_t>_>::vftable;
  if ((undefined8 *)param_1[1] != param_1 + 4) {
    operator_delete((undefined8 *)param_1[1]);
  }
  *param_1 = fmt::v5::internal::basic_buffer<wchar_t>::vftable;
  if ((param_2 & 1) != 0) {
    operator_delete(param_1);
  }
  return param_1;
}

