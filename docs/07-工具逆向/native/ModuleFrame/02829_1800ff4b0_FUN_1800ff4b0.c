
undefined8 * FUN_1800ff4b0(longlong param_1,undefined8 *param_2)

{
  if (param_2 == (undefined8 *)0x0) {
    param_2 = operator_new(0x10);
    if (param_2 == (undefined8 *)0x0) {
                    /* WARNING: Subroutine does not return */
      std::_Xbad_alloc();
    }
  }
  *param_2 = std::
             _Func_impl<std::_Callable_obj<<lambda_73935974f58b64ced768675553bb6595>,0>,std::allocator<std::_Func_class<int>_>,int>
             ::vftable;
  *(undefined1 *)(param_2 + 1) = *(undefined1 *)(param_1 + 8);
  return param_2;
}

