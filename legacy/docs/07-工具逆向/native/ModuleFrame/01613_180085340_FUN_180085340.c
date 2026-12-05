
undefined8 * FUN_180085340(undefined8 *param_1,longlong *param_2)

{
  size_t _Size;
  longlong lVar1;
  longlong lVar2;
  code *pcVar3;
  ulonglong uVar4;
  undefined8 *puVar5;
  void *pvVar6;
  
  *param_1 = 0;
  param_1[1] = 0;
  param_1[2] = 0;
  lVar1 = param_2[1];
  lVar2 = *param_2;
  *param_1 = 0;
  param_1[1] = 0;
  uVar4 = lVar1 - lVar2 >> 2;
  param_1[2] = 0;
  if (uVar4 != 0) {
    if (0x3fffffffffffffff < uVar4) {
      std::_Xlength_error("vector<T> too long");
      pcVar3 = (code *)swi(3);
      puVar5 = (undefined8 *)(*pcVar3)();
      return puVar5;
    }
    pvVar6 = operator_new(uVar4 * 4);
    if (pvVar6 == (void *)0x0) {
                    /* WARNING: Subroutine does not return */
      std::_Xbad_alloc();
    }
    *param_1 = pvVar6;
    param_1[1] = pvVar6;
    param_1[2] = (void *)(uVar4 * 4 + (longlong)pvVar6);
    _Size = (param_2[1] - *param_2 >> 2) * 4;
    pvVar6 = memmove(pvVar6,(void *)*param_2,_Size);
    param_1[1] = (void *)((longlong)pvVar6 + _Size);
  }
  return param_1;
}

