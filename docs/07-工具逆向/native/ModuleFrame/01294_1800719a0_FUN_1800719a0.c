
longlong FUN_1800719a0(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  
  uVar2 = 0xfffffffffffffffe;
  *(undefined8 *)(param_1 + 0x18) = 0;
  puVar1 = operator_new(0x50);
  if (puVar1 == (undefined8 *)0x0) {
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
  *puVar1 = std::
            _Func_impl<std::_Callable_obj<std::_Bind<1,int,std::_Pmf_wrap<int_(__cdecl_CControlDelegate::*)(std::set<int,std::less<int>,std::allocator<int>_>_const&___ptr64,std::basic_string<wchar_t,std::char_traits<wchar_t>,std::allocator<wchar_t>_>_const&___ptr64)___ptr64,int,CControlDelegate,std::set<int,struct_std::less<int>,class_std::allocator<int>_>_const&___ptr64,std::basic_string<wchar_t,struct_std::char_traits<wchar_t>,class_std::allocator<wchar_t>_>_const&___ptr64>,CControlDelegate*___ptr64_const,std::set<int,std::less<int>,std::allocator<int>_>_const&___ptr64,std::basic_string<wchar_t,std::char_traits<wchar_t>,std::allocator<wchar_t>_>_>,0>,std::allocator<std::_Func_class<int>_>,int>
            ::vftable;
  FUN_1800769c0(puVar1 + 1,param_2,param_3,param_4,uVar2);
  *(undefined8 **)(param_1 + 0x18) = puVar1;
  return param_1;
}

