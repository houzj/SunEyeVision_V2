
undefined8 *
FUN_18011cfd0(longlong param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 uVar1;
  
  uVar1 = 0xfffffffffffffffe;
  if ((param_2 == (undefined8 *)0x0) && (param_2 = operator_new(0x90), param_2 == (undefined8 *)0x0)
     ) {
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
  if (param_2 != (undefined8 *)0x0) {
    *param_2 = std::
               _Func_impl<std::_Callable_obj<std::_Bind<1,int,std::_Pmf_wrap<int_(__cdecl_CTopoDataMgr::*)(int,int,std::basic_string<char,std::char_traits<char>,std::allocator<char>_>,std::basic_string<char,std::char_traits<char>,std::allocator<char>_>,std::basic_string<char,std::char_traits<char>,std::allocator<char>_>)___ptr64,int,CTopoDataMgr,int,int,std::basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_>,std::basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_>,std::basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_>_>,CTopoDataMgr*___ptr64_const,int&___ptr64,int&___ptr64,std::basic_string<char,std::char_traits<char>,std::allocator<char>_>&___ptr64,std::basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_>&___ptr64,std::basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_>&___ptr64>,0>,std::allocator<std::_Func_class<int>_>,int>
               ::vftable;
    param_2[1] = *(undefined8 *)(param_1 + 8);
    FUN_18011d4a0(param_2 + 2,param_1 + 0x10,param_3,param_4,uVar1);
    *(undefined4 *)(param_2 + 0xe) = *(undefined4 *)(param_1 + 0x70);
    *(undefined4 *)(param_2 + 0xf) = *(undefined4 *)(param_1 + 0x78);
    param_2[0x10] = *(undefined8 *)(param_1 + 0x80);
  }
  return param_2;
}

