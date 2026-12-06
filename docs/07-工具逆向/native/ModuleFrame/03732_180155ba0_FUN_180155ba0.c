
undefined8 * FUN_180155ba0(undefined8 *param_1,uint param_2)

{
  *param_1 = fmt::v5::basic_memory_buffer<char,128,std::allocator<char>_>::vftable;
  if ((undefined8 *)param_1[1] != param_1 + 4) {
    operator_delete((undefined8 *)param_1[1]);
  }
  *param_1 = fmt::v5::internal::basic_buffer<char>::vftable;
  if ((param_2 & 1) != 0) {
    operator_delete(param_1);
  }
  return param_1;
}

