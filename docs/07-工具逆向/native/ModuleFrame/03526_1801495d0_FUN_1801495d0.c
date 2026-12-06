
void FUN_1801495d0(undefined8 *param_1)

{
  *param_1 = fmt::v5::basic_memory_buffer<wchar_t,500,std::allocator<wchar_t>_>::vftable;
  if ((undefined8 *)param_1[1] != param_1 + 4) {
    operator_delete((undefined8 *)param_1[1]);
  }
  *param_1 = fmt::v5::internal::basic_buffer<wchar_t>::vftable;
  return;
}

