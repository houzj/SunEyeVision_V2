
undefined8 * FUN_180075650(longlong param_1,undefined8 *param_2)

{
  if (param_2 == (undefined8 *)0x0) {
    param_2 = operator_new(0x50);
    if (param_2 == (undefined8 *)0x0) {
                    /* WARNING: Subroutine does not return */
      std::_Xbad_alloc();
    }
  }
  *param_2 = std::
             _Func_impl<std::_Callable_obj<std::_Bind<1,int,std::_Pmf_wrap<int_(__cdecl_CControlDelegate::*)(std::shared_ptr<std::unordered_map<int,std::set<int,std::less<int>,std::allocator<int>_>,std::hash<int>,std::equal_to<int>,std::allocator<std::pair<int_const_,std::set<int,std::less<int>,std::allocator<int>_>_>_>_>_>,std::shared_ptr<std::recursive_mutex>,std::shared_ptr<int>)___ptr64,int,CControlDelegate,std::shared_ptr<class_std::unordered_map<int,class_std::set<int,struct_std::less<int>,class_std::allocator<int>_>,struct_std::hash<int>,struct_std::equal_to<int>,class_std::allocator<struct_std::pair<int_const_,class_std::set<int,struct_std::less<int>,class_std::allocator<int>_>_>_>_>_>,std::shared_ptr<class_std::recursive_mutex>,std::shared_ptr<int>_>,CControlDelegate*___ptr64_const,std::shared_ptr<std::unordered_map<int,std::set<int,std::less<int>,std::allocator<int>_>,std::hash<int>,std::equal_to<int>,std::allocator<std::pair<int_const_,std::set<int,std::less<int>,std::allocator<int>_>_>_>_>_>&___ptr64,std::shared_ptr<std::recursive_mutex>&___ptr64,std::shared_ptr<int>&___ptr64>,0>,std::allocator<std::_Func_class<int>_>,int>
             ::vftable;
  param_2[1] = *(undefined8 *)(param_1 + 8);
  FUN_180076a40(param_2 + 2,param_1 + 0x10);
  param_2[8] = *(undefined8 *)(param_1 + 0x40);
  return param_2;
}

