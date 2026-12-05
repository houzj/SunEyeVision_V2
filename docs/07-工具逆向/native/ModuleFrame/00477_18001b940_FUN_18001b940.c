
void FUN_18001b940(undefined8 *param_1)

{
  *param_1 = fmt::v5::basic_memory_buffer<char,500,std::allocator<char>_>::vftable;
  if ((undefined8 *)param_1[1] != param_1 + 4) {
    operator_delete((undefined8 *)param_1[1]);
  }
  *param_1 = fmt::v5::internal::basic_buffer<char>::vftable;
  return;
}

