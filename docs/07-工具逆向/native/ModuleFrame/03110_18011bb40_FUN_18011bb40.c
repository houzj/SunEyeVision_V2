
longlong FUN_18011bb40(longlong param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  undefined8 uVar2;
  
  uVar2 = 0xfffffffffffffffe;
  *(undefined8 *)(param_1 + 0x18) = 0;
  puVar1 = operator_new(0x90);
  if (puVar1 == (undefined8 *)0x0) {
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
  *puVar1 = std::
            _Func_impl<std::_Callable_obj<std::_Bind<1,int,std::_Pmf_wrap<int_(__cdecl_CTopoDataMgr::*)(int,int,std::basic_string<char,std::char_traits<char>,std::allocator<char>_>,std::basic_string<char,std::char_traits<char>,std::allocator<char>_>,std::basic_string<char,std::char_traits<char>,std::allocator<char>_>)___ptr64,int,CTopoDataMgr,int,int,std::basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_>,std::basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_>,std::basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_>_>,CTopoDataMgr*___ptr64_const,int&___ptr64,int&___ptr64,std::basic_string<char,std::char_traits<char>,std::allocator<char>_>&___ptr64,std::basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_>&___ptr64,std::basic_string<char,struct_std::char_traits<char>,class_std::allocator<char>_>&___ptr64>,0>,std::allocator<std::_Func_class<int>_>,int>
            ::vftable;
  puVar1[1] = *param_2;
  FUN_18011d4a0(puVar1 + 2,param_2 + 1,param_3,param_4,uVar2);
  *(undefined4 *)(puVar1 + 0xe) = *(undefined4 *)(param_2 + 0xd);
  *(undefined4 *)(puVar1 + 0xf) = *(undefined4 *)(param_2 + 0xe);
  puVar1[0x10] = param_2[0xf];
  *(undefined8 **)(param_1 + 0x18) = puVar1;
  return param_1;
}

