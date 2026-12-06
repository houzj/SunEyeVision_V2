
undefined8 * FUN_180152c50(longlong param_1,undefined8 *param_2)

{
  if (param_2 == (undefined8 *)0x0) {
    param_2 = operator_new(0x20);
    if (param_2 == (undefined8 *)0x0) {
                    /* WARNING: Subroutine does not return */
      std::_Xbad_alloc();
    }
  }
  *param_2 = std::
             _Func_impl<std::_Callable_obj<std::_Bind<1,void,std::_Pmf_wrap<void_(__cdecl_CspdlogApi::*)(void)___ptr64,void,CspdlogApi>,CspdlogApi*___ptr64_const>,0>,std::allocator<std::_Func_class<void>_>,void>
             ::vftable;
  param_2[1] = *(undefined8 *)(param_1 + 8);
  param_2[2] = *(undefined8 *)(param_1 + 0x10);
  return param_2;
}

