
void FUN_18001de70(undefined8 *param_1)

{
  undefined1 local_res8 [8];
  
  *param_1 = CAbstractModuleNode::vftable;
  param_1[0xd] = param_1[0xc];
  if (0xf < (ulonglong)param_1[0x23]) {
    operator_delete((void *)param_1[0x20]);
  }
  param_1[0x23] = 0xf;
  param_1[0x22] = 0;
  *(undefined1 *)(param_1 + 0x20) = 0;
  if (0xf < (ulonglong)param_1[0x1c]) {
    operator_delete((void *)param_1[0x19]);
  }
  param_1[0x1c] = 0xf;
  param_1[0x1b] = 0;
  *(undefined1 *)(param_1 + 0x19) = 0;
  if (0xf < (ulonglong)param_1[0x18]) {
    operator_delete((void *)param_1[0x15]);
  }
  param_1[0x18] = 0xf;
  param_1[0x17] = 0;
  *(undefined1 *)(param_1 + 0x15) = 0;
  if (0xf < (ulonglong)param_1[0x14]) {
    operator_delete((void *)param_1[0x11]);
  }
  param_1[0x14] = 0xf;
  param_1[0x13] = 0;
  *(undefined1 *)(param_1 + 0x11) = 0;
  if ((void *)param_1[0xc] != (void *)0x0) {
    operator_delete((void *)param_1[0xc]);
    param_1[0xc] = 0;
    param_1[0xd] = 0;
    param_1[0xe] = 0;
  }
  FUN_18001ee90(param_1 + 9);
  operator_delete((void *)param_1[9]);
  _Mtx_destroy(param_1 + 8);
  _Mtx_destroy(param_1 + 7);
  *param_1 = CAbstractUserInput::vftable;
  FUN_1801e5300(param_1 + 3);
  FUN_1800201d0(param_1 + 1,local_res8,*(undefined8 *)param_1[1],(undefined8 *)param_1[1]);
                    /* WARNING: Could not recover jumptable at 0x00018001dfc8. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete((void *)param_1[1]);
  return;
}

