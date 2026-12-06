
void FUN_180036530(undefined8 *param_1,__uint64 param_2)

{
  void *pvVar1;
  longlong lVar2;
  void *_Dst;
  
  _Dst = (void *)0x0;
  if ((param_2 != 0) && (_Dst = operator_new(param_2), _Dst == (void *)0x0)) {
                    /* WARNING: Subroutine does not return */
    std::_Xbad_alloc();
  }
  memmove(_Dst,(void *)*param_1,param_1[1] - (longlong)*param_1);
  pvVar1 = (void *)*param_1;
  lVar2 = param_1[1];
  if (pvVar1 != (void *)0x0) {
    operator_delete(pvVar1);
  }
  *param_1 = _Dst;
  param_1[2] = (longlong)_Dst + param_2;
  param_1[1] = (longlong)_Dst + (lVar2 - (longlong)pvVar1);
  return;
}

