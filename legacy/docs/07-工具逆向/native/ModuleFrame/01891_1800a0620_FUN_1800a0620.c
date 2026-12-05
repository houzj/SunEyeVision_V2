
undefined8 * FUN_1800a0620(undefined8 *param_1,undefined4 param_2)

{
  int iVar1;
  undefined8 uVar2;
  HANDLE pvVar3;
  undefined1 local_30 [16];
  undefined8 local_20;
  undefined8 local_18;
  
  FUN_18001dc50();
  local_18 = 0xf;
  local_20 = 0;
  local_30[0] = 0;
  FUN_180006300(local_30,"Group",5);
  FUN_180010370(param_1 + 0x25,param_2,local_30);
  *param_1 = CGroupNode::vftable;
  param_1[0x25] = CGroupNode::vftable;
  param_1[0x2b] = 0;
  param_1[0x2c] = 0;
  *(undefined4 *)(param_1 + 0x2d) = 0xffffffff;
  param_1[0x2e] = 0;
  param_1[0x2f] = 0;
  uVar2 = FUN_180070420();
  param_1[0x2e] = uVar2;
  param_1[0x30] = 0;
  param_1[0x31] = 0;
  uVar2 = FUN_180070420();
  param_1[0x30] = uVar2;
  param_1[0x32] = 0;
  param_1[0x33] = 0;
  param_1[0x34] = 0;
  param_1[0x35] = 0;
  iVar1 = _Mtx_init(param_1 + 0x36,2);
  if (iVar1 != 0) {
    std::_Throw_C_error(iVar1);
  }
  *(undefined1 *)(param_1 + 0x37) = 0;
  param_1[0x38] = 0;
  param_1[0x39] = 0;
  *(undefined4 *)(param_1 + 0x3a) = 0;
  param_1[0x3b] = 0;
  param_1[0x3c] = 0;
  *(undefined4 *)(param_1 + 0x3d) = 0;
  param_1[0x3e] = 0;
  param_1[0x3f] = 0;
  *(undefined4 *)(param_1 + 0x40) = 0;
  param_1[0x41] = 0;
  param_1[0x42] = 0;
  param_1[0x43] = 0;
  param_1[0x44] = 0;
  param_1[0x45] = 0;
  *(undefined1 *)(param_1 + 0x46) = 0;
  *(undefined4 *)((longlong)param_1 + 0x234) = 1;
  param_1[0x47] = 0;
  param_1[0x48] = 0;
  uVar2 = FUN_1800a8d70();
  param_1[0x47] = uVar2;
  *(undefined4 *)(param_1 + 0x49) = 1;
  *(undefined4 *)((longlong)param_1 + 0x24c) = 1;
  *(undefined1 *)(param_1 + 0x4a) = 0;
  *(undefined1 *)(param_1 + 0x4c) = 0;
  *(undefined4 *)(param_1 + 6) = 5;
  pvVar3 = CreateEventW((LPSECURITY_ATTRIBUTES)0x0,0,0,(LPCWSTR)0x0);
  param_1[0x4b] = pvVar3;
  return param_1;
}

