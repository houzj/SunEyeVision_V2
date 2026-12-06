
undefined8 * FUN_18011d1b0(longlong param_1,undefined8 *param_2)

{
  if (param_2 == (undefined8 *)0x0) {
    param_2 = operator_new(0x3b8);
    if (param_2 == (undefined8 *)0x0) {
                    /* WARNING: Subroutine does not return */
      std::_Xbad_alloc();
    }
  }
  *param_2 = std::
             _Func_impl<std::_Callable_obj<std::_Bind<1,int,std::_Pmf_wrap<int_(__cdecl_CTopoDataMgr::*)(ADD_MODULE_PARAM_EX_const&___ptr64,std::atomic<int>*___ptr64,int,neosmart::neosmart_event_t_*___ptr64,neosmart::neosmart_event_t_*___ptr64,int&___ptr64)___ptr64,int,CTopoDataMgr,ADD_MODULE_PARAM_EX_const&___ptr64,std::atomic<int>*___ptr64,int,neosmart::neosmart_event_t_*___ptr64,neosmart::neosmart_event_t_*___ptr64,int&___ptr64>,CTopoDataMgr*___ptr64_const,ADD_MODULE_PARAM_EX_const&___ptr64,std::atomic<int>*___ptr64,int&___ptr64,neosmart::neosmart_event_t_*___ptr64&___ptr64,neosmart::neosmart_event_t_*___ptr64&___ptr64,std::reference_wrapper<int>_>,0>,std::allocator<std::_Func_class<int>_>,int>
             ::vftable;
  param_2[1] = *(undefined8 *)(param_1 + 8);
  FUN_18011d3d0(param_2 + 2,param_1 + 0x10);
  param_2[0x75] = *(undefined8 *)(param_1 + 0x3a8);
  return param_2;
}

