
void FUN_18018f790(longlong *param_1,ulonglong param_2)

{
  longlong lVar1;
  longlong lVar2;
  void *pvVar3;
  undefined1 local_res10 [8];
  void *local_res18;
  undefined8 uVar4;
  
  uVar4 = 0xfffffffffffffffe;
  local_res18 = (void *)0x0;
  if (param_2 != 0) {
    if (param_2 < 0x333333333333334) {
      local_res18 = operator_new(param_2 * 0x50);
      if (local_res18 != (void *)0x0) goto LAB_18018f7e9;
    }
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
LAB_18018f7e9:
  pvVar3 = local_res18;
  FUN_1801746f0(*param_1,param_1[1],local_res18,local_res10,0,local_res10[0],uVar4);
  lVar1 = param_1[1];
  lVar2 = *param_1;
  if (lVar2 != 0) {
    FUN_18018d1e0(param_1,lVar2);
    operator_delete((void *)*param_1);
  }
  param_1[2] = (longlong)(param_2 * 0x50 + (longlong)pvVar3);
  param_1[1] = (longlong)(((lVar1 - lVar2) / 0x50) * 0x50 + (longlong)pvVar3);
  *param_1 = (longlong)pvVar3;
  return;
}

