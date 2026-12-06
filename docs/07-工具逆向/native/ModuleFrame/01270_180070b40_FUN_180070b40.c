
longlong FUN_180070b40(longlong param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4)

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
            _Func_impl<std::_Callable_obj<std::_Bind<1,int,std::_Pmf_wrap<int_(__cdecl_CControlDelegate::*)(std::shared_ptr<std::unordered_map<int,std::set<int,std::less<int>,std::allocator<int>_>,std::hash<int>,std::equal_to<int>,std::allocator<std::pair<int_const_,std::set<int,std::less<int>,std::allocator<int>_>_>_>_>_>,std::shared_ptr<std::recursive_mutex>,std::shared_ptr<int>)___ptr64,int,CControlDelegate,std::shared_ptr<class_std::unordered_map<int,class_std::set<int,struct_std::less<int>,class_std::allocator<int>_>,struct_std::hash<int>,struct_std::equal_to<int>,class_std::allocator<struct_std::pair<int_const_,class_std::set<int,struct_std::less<int>,class_std::allocator<int>_>_>_>_>_>,std::shared_ptr<class_std::recursive_mutex>,std::shared_ptr<int>_>,CControlDelegate*___ptr64_const,std::shared_ptr<std::unordered_map<int,std::set<int,std::less<int>,std::allocator<int>_>,std::hash<int>,std::equal_to<int>,std::allocator<std::pair<int_const_,std::set<int,std::less<int>,std::allocator<int>_>_>_>_>_>&___ptr64,std::shared_ptr<std::recursive_mutex>&___ptr64,std::shared_ptr<int>&___ptr64>,0>,std::allocator<std::_Func_class<int>_>,int>
            ::vftable;
  puVar1[1] = *param_2;
  FUN_180076a40(puVar1 + 2,param_2 + 1,param_3,param_4,uVar2);
  puVar1[8] = param_2[7];
  *(undefined8 **)(param_1 + 0x18) = puVar1;
  return param_1;
}

