
void FUN_180036720(longlong *param_1,ulonglong param_2)

{
  longlong lVar1;
  longlong lVar2;
  void *pvVar3;
  
  pvVar3 = (void *)0x0;
  if (param_2 != 0) {
    if (param_2 < 0x492492492492493) {
      pvVar3 = operator_new(param_2 * 0x38);
      if (pvVar3 != (void *)0x0) goto LAB_18003677d;
    }
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
LAB_18003677d:
  FUN_18003aab0(*param_1,param_1[1],pvVar3);
  lVar1 = param_1[1];
  lVar2 = *param_1;
  if (lVar2 != 0) {
    FUN_180035690(lVar1 - lVar2,lVar2);
    operator_delete((void *)*param_1);
  }
  param_1[2] = (longlong)(param_2 * 0x38 + (longlong)pvVar3);
  param_1[1] = (longlong)(((lVar1 - lVar2) / 0x38) * 0x38 + (longlong)pvVar3);
  *param_1 = (longlong)pvVar3;
  return;
}

