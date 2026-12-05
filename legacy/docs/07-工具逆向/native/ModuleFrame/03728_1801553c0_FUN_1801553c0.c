
void * FUN_1801553c0(void *param_1,uint param_2)

{
  *(undefined ***)((longlong)param_1 + 0x20) =
       fmt::v5::basic_memory_buffer<char,128,std::allocator<char>_>::vftable;
  if (*(void **)((longlong)param_1 + 0x28) != (void *)((longlong)param_1 + 0x40)) {
    operator_delete(*(void **)((longlong)param_1 + 0x28));
  }
  *(undefined ***)((longlong)param_1 + 0x20) = fmt::v5::internal::basic_buffer<char>::vftable;
  if ((param_2 & 1) != 0) {
    operator_delete(param_1);
  }
  return param_1;
}

