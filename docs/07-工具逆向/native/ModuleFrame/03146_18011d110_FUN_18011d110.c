
void FUN_18011d110(undefined8 *param_1)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  
  *param_1 = std::
             _Func_impl<std::_Callable_obj<std::_Bind<1,int,std::_Pmf_wrap<int_(__cdecl_CTopoDataMgr::*)(std::shared_ptr<BATCH_ADD_MODULE_PARAM_EX>,int)___ptr64,int,CTopoDataMgr,std::shared_ptr<struct_BATCH_ADD_MODULE_PARAM_EX>,int>,CTopoDataMgr*___ptr64_const,std::shared_ptr<BATCH_ADD_MODULE_PARAM_EX>,int&___ptr64>,0>,std::allocator<std::_Func_class<int>_>,int>
             ::vftable;
  plVar3 = (longlong *)param_1[4];
  if (plVar3 == (longlong *)0x0) {
    *param_1 = std::_Func_base<int>::vftable;
    return;
  }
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
    *param_1 = std::_Func_base<int>::vftable;
    return;
  }
  *param_1 = std::_Func_base<int>::vftable;
  return;
}

