
undefined8 * FUN_18011d090(longlong param_1,undefined8 *param_2)

{
  int *piVar1;
  undefined8 uVar2;
  
  if (param_2 == (undefined8 *)0x0) {
    param_2 = operator_new(0x38);
    if (param_2 == (undefined8 *)0x0) {
                    /* WARNING: Subroutine does not return */
      std::_Xbad_alloc();
    }
  }
  *param_2 = std::
             _Func_impl<std::_Callable_obj<std::_Bind<1,int,std::_Pmf_wrap<int_(__cdecl_CTopoDataMgr::*)(std::shared_ptr<BATCH_ADD_MODULE_PARAM_EX>,int)___ptr64,int,CTopoDataMgr,std::shared_ptr<struct_BATCH_ADD_MODULE_PARAM_EX>,int>,CTopoDataMgr*___ptr64_const,std::shared_ptr<BATCH_ADD_MODULE_PARAM_EX>,int&___ptr64>,0>,std::allocator<std::_Func_class<int>_>,int>
             ::vftable;
  param_2[1] = *(undefined8 *)(param_1 + 8);
  *(undefined4 *)(param_2 + 2) = *(undefined4 *)(param_1 + 0x10);
  param_2[3] = 0;
  param_2[4] = 0;
  uVar2 = *(undefined8 *)(param_1 + 0x18);
  if (*(longlong *)(param_1 + 0x20) != 0) {
    LOCK();
    piVar1 = (int *)(*(longlong *)(param_1 + 0x20) + 8);
    *piVar1 = *piVar1 + 1;
    UNLOCK();
  }
  FUN_180015c40(param_2 + 3,uVar2);
  param_2[5] = *(undefined8 *)(param_1 + 0x28);
  return param_2;
}

