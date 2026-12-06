
longlong * FUN_180032d30(longlong *param_1,longlong *param_2)

{
  void *pvVar1;
  void *_Dst;
  size_t sVar2;
  char cVar3;
  void *pvVar4;
  ulonglong uVar5;
  ulonglong uVar6;
  
  if (param_1 != param_2) {
    pvVar4 = (void *)*param_2;
    pvVar1 = (void *)param_2[1];
    if (pvVar4 == pvVar1) {
      param_1[1] = *param_1;
      return param_1;
    }
    _Dst = (void *)*param_1;
    uVar6 = param_1[1] - (longlong)_Dst >> 1;
    uVar5 = (longlong)pvVar1 - (longlong)pvVar4 >> 1;
    if (uVar5 <= uVar6) {
      memmove(_Dst,pvVar4,((longlong)pvVar1 - (longlong)pvVar4 >> 1) * 2);
      param_1[1] = *param_1 + (param_2[1] - *param_2 >> 1) * 2;
      return param_1;
    }
    if (uVar5 <= (ulonglong)(param_1[2] - (longlong)_Dst >> 1)) {
      pvVar1 = (void *)((longlong)pvVar4 + uVar6 * 2);
      memmove(_Dst,pvVar4,((longlong)pvVar1 - (longlong)pvVar4 >> 1) * 2);
      sVar2 = (param_2[1] - (longlong)pvVar1 >> 1) * 2;
      pvVar4 = memmove((void *)param_1[1],pvVar1,sVar2);
      param_1[1] = (longlong)((longlong)pvVar4 + sVar2);
      return param_1;
    }
    if (_Dst != (void *)0x0) {
      operator_delete(_Dst);
    }
    cVar3 = FUN_180035580(param_1,param_2[1] - *param_2 >> 1);
    if (cVar3 != '\0') {
      sVar2 = (param_2[1] - *param_2 >> 1) * 2;
      pvVar4 = memmove((void *)*param_1,(void *)*param_2,sVar2);
      param_1[1] = (longlong)((longlong)pvVar4 + sVar2);
    }
  }
  return param_1;
}

