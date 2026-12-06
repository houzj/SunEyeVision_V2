
void FUN_18018f6b0(undefined8 *param_1,ulonglong param_2)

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
    if (param_2 < 0x924924924924925) {
      local_res18 = operator_new(param_2 * 0x1c);
      if (local_res18 != (void *)0x0) goto LAB_18018f705;
    }
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
LAB_18018f705:
  pvVar3 = local_res18;
  FUN_1801746a0(*param_1,param_1[1],local_res18,local_res10,0,local_res10[0],uVar4);
  pvVar1 = (void *)*param_1;
  lVar2 = param_1[1];
  if (pvVar1 != (void *)0x0) {
    operator_delete(pvVar1);
  }
  param_1[2] = (void *)(param_2 * 0x1c + (longlong)pvVar3);
  param_1[1] = (void *)(((lVar2 - (longlong)pvVar1) / 0x1c) * 0x1c + (longlong)pvVar3);
  *param_1 = pvVar3;
  return;
}

