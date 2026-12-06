
undefined8 * FUN_18003b700(undefined8 *param_1,uint param_2)

{
  uint uVar1;
  
  param_1[0x2a] = CAbstractUserModule::vftable;
  *param_1 = CModuleNode::vftable;
  while (*(int *)(param_1 + 0x28) != 0) {
    uVar1 = Concurrency::details::_CurrentScheduler::_Id();
    if (uVar1 == 0xffffffff) {
      _Thrd_yield();
    }
    else {
      Concurrency::details::_Context::_Yield();
    }
  }
  FUN_1800b9910(param_1);
  _Mtx_destroy(param_1 + 0x27);
  FUN_18001de70(param_1);
  if ((param_2 & 1) != 0) {
    operator_delete(param_1);
  }
  return param_1;
}

