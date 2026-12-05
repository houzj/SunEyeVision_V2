
/* WARNING: Removing unreachable block (ram,0x000180030e9c) */

undefined8 * FUN_180030e60(undefined8 *param_1,longlong *param_2)

{
  void *pvVar1;
  __uint64 _Var2;
  size_t _Size;
  
  *param_1 = 0;
  param_1[1] = 0;
  param_1[2] = 0;
  _Var2 = param_2[1] - *param_2;
  *param_1 = 0;
  param_1[1] = 0;
  param_1[2] = 0;
  if (_Var2 != 0) {
    pvVar1 = operator_new(_Var2);
    if (pvVar1 == (void *)0x0) {
                    /* WARNING: Subroutine does not return */
      std::_Xbad_alloc();
    }
    *param_1 = pvVar1;
    param_1[1] = pvVar1;
    param_1[2] = (longlong)pvVar1 + _Var2;
    _Size = param_2[1] - *param_2;
    pvVar1 = memmove(pvVar1,(void *)*param_2,_Size);
    param_1[1] = (longlong)pvVar1 + _Size;
  }
  return param_1;
}

