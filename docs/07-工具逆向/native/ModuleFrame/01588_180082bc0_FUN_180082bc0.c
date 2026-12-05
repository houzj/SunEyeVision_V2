
undefined8 *
FUN_180082bc0(longlong param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 uVar1;
  
  uVar1 = 0xfffffffffffffffe;
  if ((param_2 == (undefined8 *)0x0) && (param_2 = operator_new(0x50), param_2 == (undefined8 *)0x0)
     ) {
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
  if (param_2 != (undefined8 *)0x0) {
    *param_2 = std::
               _Func_impl<std::_Callable_obj<std::_Bind<1,int,std::_Pmf_wrap<int_(__cdecl_CDelayQueue::*)(DelayTask)___ptr64,int,CDelayQueue,DelayTask>,CDelayQueue*___ptr64_const,DelayTask&___ptr64>,0>,std::allocator<std::_Func_class<int>_>,int>
               ::vftable;
    param_2[1] = *(undefined8 *)(param_1 + 8);
    FUN_180082ed0(param_2 + 2,param_1 + 0x10,param_3,param_4,uVar1);
  }
  return param_2;
}

