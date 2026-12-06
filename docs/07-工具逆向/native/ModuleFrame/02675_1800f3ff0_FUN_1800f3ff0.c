
undefined8 * FUN_1800f3ff0(longlong param_1,undefined8 *param_2)

{
  if (param_2 == (undefined8 *)0x0) {
    param_2 = operator_new(0x18);
    if (param_2 == (undefined8 *)0x0) {
                    /* WARNING: Subroutine does not return */
      std::_Xbad_alloc();
    }
  }
  *param_2 = std::
             _Func_impl<std::_Callable_fun<int_(__cdecl*const)(void),0>,std::allocator<std::_Func_class<int>_>,int>
             ::vftable;
  param_2[1] = *(undefined8 *)(param_1 + 8);
  return param_2;
}

