
void FUN_1801d5db0(undefined8 *param_1,ulonglong param_2)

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
    if (param_2 < 0x2000000000000000) {
      local_res18 = operator_new(param_2 * 8);
      if (local_res18 != (void *)0x0) goto LAB_1801d5e09;
    }
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
LAB_1801d5e09:
  pvVar3 = local_res18;
  FUN_1801cda80(*param_1,param_1[1],local_res18,local_res10,0,local_res10[0],uVar4);
  pvVar1 = (void *)*param_1;
  lVar2 = param_1[1];
  if (pvVar1 != (void *)0x0) {
    operator_delete(pvVar1);
  }
  param_1[2] = (void *)((longlong)pvVar3 + param_2 * 8);
  param_1[1] = (void *)((longlong)pvVar3 + (lVar2 - (longlong)pvVar1 >> 3) * 8);
  *param_1 = pvVar3;
  return;
}

