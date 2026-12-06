
undefined8 * FUN_1800e38b0(longlong param_1,undefined8 *param_2)

{
  if (param_2 == (undefined8 *)0x0) {
    param_2 = operator_new(0x28);
    if (param_2 == (undefined8 *)0x0) {
                    /* WARNING: Subroutine does not return */
      std::_Xbad_alloc();
    }
  }
  *param_2 = std::
             _Func_impl<std::_Callable_obj<std::_Bind<1,int,std::_Pmf_wrap<int_(__cdecl_CProcedureCommHandler::*)(int)___ptr64,int,CProcedureCommHandler,int>,CProcedureCommHandler*___ptr64_const,int&___ptr64>,0>,std::allocator<std::_Func_class<int>_>,int>
             ::vftable;
  param_2[1] = *(undefined8 *)(param_1 + 8);
  *(undefined4 *)(param_2 + 2) = *(undefined4 *)(param_1 + 0x10);
  param_2[3] = *(undefined8 *)(param_1 + 0x18);
  return param_2;
}

