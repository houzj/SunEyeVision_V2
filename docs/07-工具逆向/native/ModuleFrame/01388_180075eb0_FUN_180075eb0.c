
void FUN_180075eb0(undefined8 *param_1)

{
  undefined1 local_res8 [8];
  
  *param_1 = std::
             _Func_impl<std::_Callable_obj<std::_Bind<1,int,std::_Pmf_wrap<int_(__cdecl_CControlDelegate::*)(std::set<int,std::less<int>,std::allocator<int>_>_const&___ptr64,std::basic_string<wchar_t,std::char_traits<wchar_t>,std::allocator<wchar_t>_>_const&___ptr64)___ptr64,int,CControlDelegate,std::set<int,struct_std::less<int>,class_std::allocator<int>_>_const&___ptr64,std::basic_string<wchar_t,struct_std::char_traits<wchar_t>,class_std::allocator<wchar_t>_>_const&___ptr64>,CControlDelegate*___ptr64_const,std::set<int,std::less<int>,std::allocator<int>_>_const&___ptr64,std::basic_string<wchar_t,std::char_traits<wchar_t>,std::allocator<wchar_t>_>_>,0>,std::allocator<std::_Func_class<int>_>,int>
             ::vftable;
  FUN_18006f0c0(param_1 + 6,local_res8,*(undefined8 *)param_1[6],(undefined8 *)param_1[6]);
  operator_delete((void *)param_1[6]);
  if (7 < (ulonglong)param_1[5]) {
    operator_delete((void *)param_1[2]);
  }
  param_1[5] = 7;
  param_1[4] = 0;
  *(undefined2 *)(param_1 + 2) = 0;
  *param_1 = std::_Func_base<int>::vftable;
  return;
}

