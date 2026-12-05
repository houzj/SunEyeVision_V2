
void FUN_180082c40(undefined8 *param_1)

{
  longlong *plVar1;
  
  *param_1 = std::
             _Func_impl<std::_Callable_obj<std::_Bind<1,int,std::_Pmf_wrap<int_(__cdecl_CDelayQueue::*)(DelayTask)___ptr64,int,CDelayQueue,DelayTask>,CDelayQueue*___ptr64_const,DelayTask&___ptr64>,0>,std::allocator<std::_Func_class<int>_>,int>
             ::vftable;
  plVar1 = (longlong *)param_1[7];
  if (plVar1 != (longlong *)0x0) {
    (**(code **)(*plVar1 + 0x20))(plVar1,plVar1 != param_1 + 4);
    param_1[7] = 0;
  }
  plVar1 = (longlong *)param_1[7];
  if (plVar1 != (longlong *)0x0) {
    (**(code **)(*plVar1 + 0x20))(plVar1,plVar1 != param_1 + 4);
    param_1[7] = 0;
  }
  *param_1 = std::_Func_base<int>::vftable;
  return;
}

