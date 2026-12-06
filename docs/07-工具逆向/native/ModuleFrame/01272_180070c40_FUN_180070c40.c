
longlong FUN_180070c40(longlong param_1,undefined8 *param_2)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  
  uVar2 = 0xfffffffffffffffe;
  *(undefined8 *)(param_1 + 0x18) = 0;
  puVar1 = operator_new(0x48);
  if (puVar1 == (undefined8 *)0x0) {
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
  *puVar1 = std::
            _Func_impl<std::_Callable_obj<std::_Bind<1,int,std::_Pmf_wrap<int_(__cdecl_CControlDelegate::*)(int,std::basic_string<wchar_t,std::char_traits<wchar_t>,std::allocator<wchar_t>_>_const&___ptr64)___ptr64,int,CControlDelegate,int,std::basic_string<wchar_t,struct_std::char_traits<wchar_t>,class_std::allocator<wchar_t>_>_const&___ptr64>,CControlDelegate*___ptr64_const,int&___ptr64,std::basic_string<wchar_t,std::char_traits<wchar_t>,std::allocator<wchar_t>_>_>,0>,std::allocator<std::_Func_class<int>_>,int>
            ::vftable;
  puVar1[1] = *param_2;
  puVar1[5] = 7;
  puVar1[4] = 0;
  *(undefined2 *)(puVar1 + 2) = 0;
  FUN_18003efa0(puVar1 + 2,param_2 + 1,0,0xffffffffffffffff,uVar2);
  *(undefined4 *)(puVar1 + 6) = *(undefined4 *)(param_2 + 5);
  puVar1[7] = param_2[6];
  *(undefined8 **)(param_1 + 0x18) = puVar1;
  return param_1;
}

