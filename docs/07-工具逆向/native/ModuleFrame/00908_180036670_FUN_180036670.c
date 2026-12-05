
void FUN_180036670(undefined8 *param_1,ulonglong param_2)

{
  void *pvVar1;
  longlong lVar2;
  void *_Dst;
  
  _Dst = (void *)0x0;
  if (param_2 != 0) {
    if (param_2 < 0x8000000000000000) {
      _Dst = operator_new(param_2 * 2);
      if (_Dst != (void *)0x0) goto LAB_1800366b4;
    }
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
LAB_1800366b4:
  memmove(_Dst,(void *)*param_1,(param_1[1] - (longlong)*param_1 >> 1) * 2);
  pvVar1 = (void *)*param_1;
  lVar2 = param_1[1];
  if (pvVar1 != (void *)0x0) {
    operator_delete(pvVar1);
  }
  *param_1 = _Dst;
  param_1[2] = (void *)((longlong)_Dst + param_2 * 2);
  param_1[1] = (void *)((longlong)_Dst + (lVar2 - (longlong)pvVar1 >> 1) * 2);
  return;
}

