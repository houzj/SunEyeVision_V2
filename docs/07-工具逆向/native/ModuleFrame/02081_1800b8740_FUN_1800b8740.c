
undefined8 * FUN_1800b8740(undefined8 *param_1)

{
  int iVar1;
  
  FUN_18001dc50();
  param_1[0x25] = 0;
  *param_1 = CModuleNode::vftable;
  *(undefined1 *)(param_1 + 0x26) = 0;
  iVar1 = _Mtx_init(param_1 + 0x27,2);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  LOCK();
  *(undefined4 *)(param_1 + 0x28) = 0;
  UNLOCK();
  param_1[0x29] = 0;
  *(undefined4 *)(param_1 + 6) = 3;
  return param_1;
}

