
undefined8 * FUN_180151ee0(undefined8 *param_1,ulonglong param_2)

{
  code *pcVar1;
  undefined8 *puVar2;
  void *pvVar3;
  __uint64 _Var4;
  
  *param_1 = 0;
  param_1[1] = 0;
  param_1[2] = 0;
  if (param_2 != 0) {
    if (0xf0f0f0f0f0f0f0 < param_2) {
      std::_Xlength_error("vector<T> too long");
      pcVar1 = (code *)swi(3);
      puVar2 = (undefined8 *)(*pcVar1)();
      return puVar2;
    }
    _Var4 = param_2 * 0x110;
    pvVar3 = operator_new(_Var4);
    if (pvVar3 == (void *)0x0) {
                    /* WARNING: Subroutine does not return */
      std::_Xbad_alloc();
    }
    *param_1 = pvVar3;
    param_1[2] = (void *)(_Var4 + (longlong)pvVar3);
    param_1[1] = pvVar3;
    FUN_180151e70(pvVar3,param_2);
    param_1[1] = param_1[1] + _Var4;
  }
  return param_1;
}

