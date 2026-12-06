
void FUN_18001f0a0(undefined8 *param_1,ulonglong param_2)

{
  void *pvVar1;
  longlong lVar2;
  void *_Dst;
  
  _Dst = (void *)0x0;
  if (param_2 != 0) {
    if (param_2 < 0x4000000000000000) {
      _Dst = operator_new(param_2 * 4);
      if (_Dst != (void *)0x0) goto LAB_18001f0e8;
    }
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
LAB_18001f0e8:
  memmove(_Dst,(void *)*param_1,param_1[1] - (longlong)*param_1 & 0xfffffffffffffffc);
  pvVar1 = (void *)*param_1;
  lVar2 = param_1[1];
  if (pvVar1 != (void *)0x0) {
    operator_delete(pvVar1);
  }
  *param_1 = _Dst;
  param_1[2] = (void *)((longlong)_Dst + param_2 * 4);
  param_1[1] = (void *)((longlong)_Dst + (lVar2 - (longlong)pvVar1 >> 2) * 4);
  return;
}

