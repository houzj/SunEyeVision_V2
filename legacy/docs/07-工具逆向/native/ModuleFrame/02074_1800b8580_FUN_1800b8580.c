
undefined8 * FUN_1800b8580(longlong param_1,undefined8 *param_2)

{
  if (param_2 == (undefined8 *)0x0) {
    param_2 = operator_new(0x48);
    if (param_2 == (undefined8 *)0x0) {
                    /* WARNING: Subroutine does not return */
      std::_Xbad_alloc();
    }
  }
  *param_2 = std::
             _Func_impl<std::_Callable_obj<<lambda_d08ed25494178d07e66bab661f0cdd68>,0>,std::allocator<std::_Func_class<int>_>,int>
             ::vftable;
  FUN_1800b86c0(param_2 + 1,param_1 + 8);
  return param_2;
}

