
undefined8 *
FUN_1800761e0(longlong param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4)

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
               _Func_impl<std::_Callable_obj<<lambda_f76cb756490287b96ec3a6129350d4f4>,0>,std::allocator<std::_Func_class<int>_>,int>
               ::vftable;
    FUN_180076940(param_2 + 1,param_1 + 8,param_3,param_4,uVar1);
  }
  return param_2;
}

