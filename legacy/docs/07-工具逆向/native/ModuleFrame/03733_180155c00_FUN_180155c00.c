
void FUN_180155c00(undefined8 *param_1)

{
  void *pvVar1;
  
  pvVar1 = (void *)*param_1;
  if (pvVar1 != (void *)0x0) {
    *(undefined ***)((longlong)pvVar1 + 0x20) =
         fmt::v5::basic_memory_buffer<char,128,std::allocator<char>_>::vftable;
    if (*(void **)((longlong)pvVar1 + 0x28) != (void *)((longlong)pvVar1 + 0x40)) {
      operator_delete(*(void **)((longlong)pvVar1 + 0x28));
    }
    *(undefined ***)((longlong)pvVar1 + 0x20) = fmt::v5::internal::basic_buffer<char>::vftable;
                    /* WARNING: Could not recover jumptable at 0x000180155c3f. Too many branches */
                    /* WARNING: Treating indirect jump as call */
    operator_delete(pvVar1);
    return;
  }
  return;
}

