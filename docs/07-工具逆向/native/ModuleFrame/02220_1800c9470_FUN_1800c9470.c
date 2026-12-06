
void FUN_1800c9470(undefined8 *param_1)

{
  undefined1 local_res8 [8];
  
  *param_1 = CModuleRstCache::vftable;
  FUN_1800d07a0(param_1 + 0x13,local_res8,*(undefined8 *)param_1[0x13],(undefined8 *)param_1[0x13]);
  operator_delete((void *)param_1[0x13]);
  FUN_18006ef40(param_1 + 0x11,local_res8,*(undefined8 *)param_1[0x11],(undefined8 *)param_1[0x11]);
  operator_delete((void *)param_1[0x11]);
  if (param_1[0xe] != 0) {
    FUN_1800d0630();
    operator_delete((void *)param_1[0xe]);
    param_1[0xe] = 0;
    param_1[0xf] = 0;
    param_1[0x10] = 0;
  }
  FUN_1800cfe30(param_1 + 0xc,local_res8,*(undefined8 *)param_1[0xc],(undefined8 *)param_1[0xc]);
  operator_delete((void *)param_1[0xc]);
  _Mtx_destroy(param_1 + 0xb);
  FUN_18006ef40(param_1 + 9,local_res8,*(undefined8 *)param_1[9],(undefined8 *)param_1[9]);
  operator_delete((void *)param_1[9]);
  if ((void *)param_1[3] != (void *)0x0) {
    operator_delete((void *)param_1[3]);
    param_1[3] = 0;
    param_1[4] = 0;
    param_1[5] = 0;
  }
  FUN_1800d0940(param_1 + 1);
                    /* WARNING: Could not recover jumptable at 0x0001800c9594. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete((void *)param_1[1]);
  return;
}

