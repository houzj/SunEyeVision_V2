
void FUN_1800756c0(undefined8 *param_1)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  
  *param_1 = std::
             _Func_impl<std::_Callable_obj<std::_Bind<1,int,std::_Pmf_wrap<int_(__cdecl_CControlDelegate::*)(std::shared_ptr<std::unordered_map<int,std::set<int,std::less<int>,std::allocator<int>_>,std::hash<int>,std::equal_to<int>,std::allocator<std::pair<int_const_,std::set<int,std::less<int>,std::allocator<int>_>_>_>_>_>,std::shared_ptr<std::recursive_mutex>,std::shared_ptr<int>)___ptr64,int,CControlDelegate,std::shared_ptr<class_std::unordered_map<int,class_std::set<int,struct_std::less<int>,class_std::allocator<int>_>,struct_std::hash<int>,struct_std::equal_to<int>,class_std::allocator<struct_std::pair<int_const_,class_std::set<int,struct_std::less<int>,class_std::allocator<int>_>_>_>_>_>,std::shared_ptr<class_std::recursive_mutex>,std::shared_ptr<int>_>,CControlDelegate*___ptr64_const,std::shared_ptr<std::unordered_map<int,std::set<int,std::less<int>,std::allocator<int>_>,std::hash<int>,std::equal_to<int>,std::allocator<std::pair<int_const_,std::set<int,std::less<int>,std::allocator<int>_>_>_>_>_>&___ptr64,std::shared_ptr<std::recursive_mutex>&___ptr64,std::shared_ptr<int>&___ptr64>,0>,std::allocator<std::_Func_class<int>_>,int>
             ::vftable;
  plVar3 = (longlong *)param_1[7];
  if (plVar3 != (longlong *)0x0) {
    LOCK();
    plVar1 = plVar3 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plVar3)(plVar3);
      LOCK();
      piVar2 = (int *)((longlong)plVar3 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plVar3 + 8))(plVar3);
      }
    }
  }
  FUN_180044970(param_1 + 2);
  *param_1 = std::_Func_base<int>::vftable;
  return;
}

