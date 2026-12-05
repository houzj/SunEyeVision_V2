
longlong FUN_1800fec10(longlong param_1,undefined8 *param_2,undefined8 param_3,undefined8 param_4)

{
  longlong lVar1;
  undefined8 uVar2;
  undefined8 *puVar3;
  undefined8 uVar4;
  
  uVar4 = 0xfffffffffffffffe;
  *(undefined8 *)(param_1 + 0x18) = 0;
  puVar3 = operator_new(0x30);
  if (puVar3 == (undefined8 *)0x0) {
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
  *puVar3 = std::
            _Func_impl<std::_Callable_obj<<lambda_1029d6a85b3eca09fe10d31e7da8f40b>,0>,std::allocator<std::_Func_class<int>_>,int>
            ::vftable;
  puVar3[1] = 0;
  puVar3[2] = 0;
  lVar1 = param_2[1];
  uVar2 = *param_2;
  if (lVar1 != 0) {
    LOCK();
    *(int *)(lVar1 + 8) = *(int *)(lVar1 + 8) + 1;
    UNLOCK();
  }
  FUN_180015c40(puVar3 + 1,uVar2,lVar1,param_4,uVar4);
  puVar3[3] = param_2[2];
  puVar3[4] = param_2[3];
  *(undefined8 **)(param_1 + 0x18) = puVar3;
  return param_1;
}

