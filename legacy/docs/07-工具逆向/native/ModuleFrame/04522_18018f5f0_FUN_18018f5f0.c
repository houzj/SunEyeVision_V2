
void FUN_18018f5f0(undefined8 *param_1,ulonglong param_2)

{
  void *pvVar1;
  longlong lVar2;
  void *pvVar3;
  undefined1 local_res10 [8];
  void *local_res18;
  undefined8 uVar4;
  
  uVar4 = 0xfffffffffffffffe;
  local_res18 = (void *)0x0;
  if (param_2 != 0) {
    if (param_2 < 0x1000000000000000) {
      local_res18 = operator_new(param_2 << 4);
      if (local_res18 != (void *)0x0) goto LAB_18018f648;
    }
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
LAB_18018f648:
  pvVar3 = local_res18;
  FUN_180174660(*param_1,param_1[1],local_res18,local_res10,0,local_res10[0],uVar4);
  pvVar1 = (void *)*param_1;
  lVar2 = param_1[1];
  if (pvVar1 != (void *)0x0) {
    operator_delete(pvVar1);
  }
  param_1[2] = (void *)(param_2 * 0x10 + (longlong)pvVar3);
  param_1[1] = (lVar2 - (longlong)pvVar1 & 0xfffffffffffffff0U) + (longlong)pvVar3;
  *param_1 = pvVar3;
  return;
}

