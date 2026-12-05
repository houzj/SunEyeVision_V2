
undefined8 * FUN_180075b60(longlong param_1,undefined8 *param_2)

{
  undefined8 uVar1;
  
  uVar1 = 0xfffffffffffffffe;
  if ((param_2 == (undefined8 *)0x0) && (param_2 = operator_new(0x40), param_2 == (undefined8 *)0x0)
     ) {
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
  if (param_2 != (undefined8 *)0x0) {
    *param_2 = std::
               _Func_impl<std::_Callable_obj<std::_Bind<1,bool,std::_Pmf_wrap<bool_(__cdecl_CControlDelegate::*)(std::basic_string<wchar_t,std::char_traits<wchar_t>,std::allocator<wchar_t>_>_const&___ptr64)___ptr64,bool,CControlDelegate,std::basic_string<wchar_t,struct_std::char_traits<wchar_t>,class_std::allocator<wchar_t>_>_const&___ptr64>,CControlDelegate*___ptr64_const,std::basic_string<wchar_t,std::char_traits<wchar_t>,std::allocator<wchar_t>_>&___ptr64>,0>,std::allocator<std::_Func_class<int>_>,int>
               ::vftable;
    param_2[1] = *(undefined8 *)(param_1 + 8);
    param_2[5] = 7;
    param_2[4] = 0;
    *(undefined2 *)(param_2 + 2) = 0;
    FUN_18003efa0(param_2 + 2,param_1 + 0x10,0,0xffffffffffffffff,uVar1);
    param_2[6] = *(undefined8 *)(param_1 + 0x30);
  }
  return param_2;
}

