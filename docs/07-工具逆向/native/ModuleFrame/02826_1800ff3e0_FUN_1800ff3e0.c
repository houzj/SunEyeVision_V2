
void FUN_1800ff3e0(undefined8 *param_1)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  
  *param_1 = std::
             _Func_impl<std::_Callable_obj<<lambda_31c1c08abca44a2fa33d981eeace4879>,0>,std::allocator<std::_Func_class<int>_>,int>
             ::vftable;
  plVar3 = (longlong *)param_1[2];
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

