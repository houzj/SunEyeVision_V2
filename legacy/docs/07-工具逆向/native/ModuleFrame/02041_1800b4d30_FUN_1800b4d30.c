
void FUN_1800b4d30(undefined8 *param_1)

{
  undefined1 local_res8 [8];
  
  *param_1 = CModuleInputCache::vftable;
  _Mtx_destroy();
  FUN_18006ef40(param_1 + 0x16,local_res8,*(undefined8 *)param_1[0x16],(undefined8 *)param_1[0x16]);
  operator_delete((void *)param_1[0x16]);
  FUN_1800c9470(param_1);
  return;
}

