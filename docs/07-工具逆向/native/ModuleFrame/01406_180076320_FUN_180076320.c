
undefined8 * FUN_180076320(undefined8 *param_1,uint param_2)

{
  *param_1 = std::
             _Func_impl<std::_Callable_obj<std::_Bind<1,int,std::_Pmf_wrap<int_(__cdecl_CControlDelegate::*)(int,std::basic_string<wchar_t,std::char_traits<wchar_t>,std::allocator<wchar_t>_>_const&___ptr64)___ptr64,int,CControlDelegate,int,std::basic_string<wchar_t,struct_std::char_traits<wchar_t>,class_std::allocator<wchar_t>_>_const&___ptr64>,CControlDelegate*___ptr64_const,int&___ptr64,std::basic_string<wchar_t,std::char_traits<wchar_t>,std::allocator<wchar_t>_>_>,0>,std::allocator<std::_Func_class<int>_>,int>
             ::vftable;
  if (7 < (ulonglong)param_1[5]) {
    operator_delete((void *)param_1[2]);
  }
  param_1[5] = 7;
  param_1[4] = 0;
  *(undefined2 *)(param_1 + 2) = 0;
  *param_1 = std::_Func_base<int>::vftable;
  if ((param_2 & 1) != 0) {
    operator_delete(param_1);
  }
  return param_1;
}

