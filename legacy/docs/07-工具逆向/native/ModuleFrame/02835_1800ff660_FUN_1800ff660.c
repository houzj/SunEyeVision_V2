
undefined8 * FUN_1800ff660(longlong param_1,undefined8 *param_2)

{
  int *piVar1;
  undefined8 uVar2;
  
  if (param_2 == (undefined8 *)0x0) {
    param_2 = operator_new(0x20);
    if (param_2 == (undefined8 *)0x0) {
                    /* WARNING: Subroutine does not return */
      std::_Xbad_alloc();
    }
  }
  *param_2 = std::
             _Func_impl<std::_Callable_obj<<lambda_309eb088929ed3339847f555b72b07f3>,0>,std::allocator<std::_Func_class<int>_>,int>
             ::vftable;
  param_2[1] = 0;
  param_2[2] = 0;
  uVar2 = *(undefined8 *)(param_1 + 8);
  if (*(longlong *)(param_1 + 0x10) != 0) {
    LOCK();
    piVar1 = (int *)(*(longlong *)(param_1 + 0x10) + 8);
    *piVar1 = *piVar1 + 1;
    UNLOCK();
  }
  FUN_180015c40(param_2 + 1,uVar2);
  return param_2;
}

