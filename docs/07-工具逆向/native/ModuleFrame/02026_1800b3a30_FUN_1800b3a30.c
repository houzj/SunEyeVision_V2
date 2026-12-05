
void FUN_1800b3a30(undefined8 *param_1)

{
  undefined8 *local_res8;
  undefined8 uVar1;
  
  uVar1 = 0xfffffffffffffffe;
  local_res8 = param_1;
  FUN_1800b4270();
  FUN_18006f0c0(param_1 + 4,&local_res8,*(undefined8 *)param_1[4],(undefined8 *)param_1[4],uVar1);
  operator_delete((void *)param_1[4]);
  _Mtx_destroy(param_1 + 3);
  FUN_1800b34c0(param_1,&local_res8,*(undefined8 *)*param_1,(undefined8 *)*param_1);
                    /* WARNING: Could not recover jumptable at 0x0001800b3aa2. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete((void *)*param_1);
  return;
}

