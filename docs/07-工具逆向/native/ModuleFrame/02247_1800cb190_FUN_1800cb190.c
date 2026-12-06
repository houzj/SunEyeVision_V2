
undefined8 * FUN_1800cb190(longlong param_1,undefined8 *param_2,undefined4 param_3)

{
  int *piVar1;
  longlong lVar2;
  undefined8 uVar3;
  longlong local_res8;
  undefined4 local_res18 [4];
  
  local_res18[0] = param_3;
  FUN_18009ac40((longlong *)(param_1 + 8),&local_res8,local_res18);
  lVar2 = *(longlong *)(param_1 + 8);
  *param_2 = 0;
  param_2[1] = 0;
  if (local_res8 != lVar2) {
    uVar3 = *(undefined8 *)(local_res8 + 0x18);
    if (*(longlong *)(local_res8 + 0x20) != 0) {
      LOCK();
      piVar1 = (int *)(*(longlong *)(local_res8 + 0x20) + 8);
      *piVar1 = *piVar1 + 1;
      UNLOCK();
    }
    FUN_180015c40(param_2,uVar3);
  }
  return param_2;
}

