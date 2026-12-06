
void FUN_1801544c0(undefined8 *param_1)

{
  *param_1 = fmt::v5::basic_memory_buffer<char,176,std::allocator<char>_>::vftable;
  if ((undefined8 *)param_1[1] != param_1 + 4) {
    operator_delete((undefined8 *)param_1[1]);
  }
  *param_1 = fmt::v5::internal::basic_buffer<char>::vftable;
  return;
}

