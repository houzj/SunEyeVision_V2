
longlong * FUN_180032250(longlong *param_1,longlong *param_2)

{
  size_t sVar1;
  void *pvVar2;
  void *_Dst;
  char cVar3;
  void *pvVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  
  if (param_1 != param_2) {
    pvVar4 = (void *)*param_2;
    pvVar2 = (void *)param_2[1];
    if (pvVar4 == pvVar2) {
      param_1[1] = *param_1;
      return param_1;
    }
    _Dst = (void *)*param_1;
    uVar6 = param_1[1] - (longlong)_Dst >> 3;
    uVar5 = (longlong)pvVar2 - (longlong)pvVar4 >> 3;
    if (uVar5 <= uVar6) {
      memmove(_Dst,pvVar4,(longlong)pvVar2 - (longlong)pvVar4 & 0xfffffffffffffff8);
      param_1[1] = *param_1 + (param_2[1] - *param_2 >> 3) * 8;
      return param_1;
    }
    if (uVar5 <= (ulonglong)(param_1[2] - (longlong)_Dst >> 3)) {
      pvVar2 = (void *)((longlong)pvVar4 + uVar6 * 8);
      FUN_180037960(pvVar4,pvVar2,_Dst);
      sVar1 = (param_2[1] - (longlong)pvVar2 >> 3) * 8;
      pvVar4 = memmove((void *)param_1[1],pvVar2,sVar1);
      param_1[1] = (longlong)((longlong)pvVar4 + sVar1);
      return param_1;
    }
    if (_Dst != (void *)0x0) {
      operator_delete(_Dst);
    }
    cVar3 = FUN_180035470(param_1,param_2[1] - *param_2 >> 3);
    if (cVar3 != '\0') {
      sVar1 = (param_2[1] - *param_2 >> 3) * 8;
      pvVar4 = memmove((void *)*param_1,(void *)*param_2,sVar1);
      param_1[1] = (longlong)((longlong)pvVar4 + sVar1);
    }
  }
  return param_1;
}

