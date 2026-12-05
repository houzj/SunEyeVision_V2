
void FUN_180076250(undefined8 *param_1)

{
  *param_1 = std::
             _Func_impl<std::_Callable_obj<<lambda_f76cb756490287b96ec3a6129350d4f4>,0>,std::allocator<std::_Func_class<int>_>,int>
             ::vftable;
  FUN_18001ee90();
  operator_delete((void *)param_1[7]);
  if (0xf < (ulonglong)param_1[6]) {
    operator_delete((void *)param_1[3]);
  }
  param_1[6] = 0xf;
  param_1[5] = 0;
  *(undefined1 *)(param_1 + 3) = 0;
  *param_1 = std::_Func_base<int>::vftable;
  return;
}

