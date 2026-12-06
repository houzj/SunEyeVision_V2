
void FUN_180036c10(undefined8 *param_1,ulonglong param_2)

{
  void *pvVar1;
  longlong lVar2;
  void *pvVar3;
  
  pvVar3 = (void *)0x0;
  if (param_2 != 0) {
    if (param_2 < 0x2000000000000000) {
      pvVar3 = operator_new(param_2 * 8);
      if (pvVar3 != (void *)0x0) goto LAB_180036c58;
    }
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
LAB_180036c58:
  FUN_18003af30(*param_1,param_1[1],pvVar3);
  pvVar1 = (void *)*param_1;
  lVar2 = param_1[1];
  if (pvVar1 != (void *)0x0) {
    operator_delete(pvVar1);
  }
  *param_1 = pvVar3;
  param_1[2] = (void *)((longlong)pvVar3 + param_2 * 8);
  param_1[1] = (void *)((longlong)pvVar3 + (lVar2 - (longlong)pvVar1 >> 3) * 8);
  return;
}

