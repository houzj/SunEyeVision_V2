
longlong * FUN_180030f00(longlong *param_1,longlong *param_2)

{
  void *pvVar1;
  void *_Dst;
  longlong lVar2;
  char cVar3;
  void *pvVar4;
  size_t _Size;
  
  if (param_1 != param_2) {
    pvVar4 = (void *)*param_2;
    pvVar1 = (void *)param_2[1];
    if (pvVar4 == pvVar1) {
      param_1[1] = *param_1;
      return param_1;
    }
    _Dst = (void *)*param_1;
    if ((ulonglong)((longlong)pvVar1 - (longlong)pvVar4) <= (ulonglong)(param_1[1] - (longlong)_Dst)
       ) {
      memmove(_Dst,pvVar4,(longlong)pvVar1 - (longlong)pvVar4);
      param_1[1] = (param_2[1] - *param_2) + *param_1;
      return param_1;
    }
    if ((ulonglong)((longlong)pvVar1 - (longlong)pvVar4) <= (ulonglong)(param_1[2] - (longlong)_Dst)
       ) {
      pvVar1 = (void *)((param_1[1] - (longlong)_Dst) + (longlong)pvVar4);
      memmove(_Dst,pvVar4,(longlong)pvVar1 - (longlong)pvVar4);
      lVar2 = param_2[1];
      pvVar4 = memmove((void *)param_1[1],pvVar1,lVar2 - (longlong)pvVar1);
      param_1[1] = (longlong)pvVar4 + (lVar2 - (longlong)pvVar1);
      return param_1;
    }
    if (_Dst != (void *)0x0) {
      operator_delete(_Dst);
    }
    cVar3 = FUN_180034990(param_1,param_2[1] - *param_2);
    if (cVar3 != '\0') {
      _Size = param_2[1] - *param_2;
      pvVar4 = memmove((void *)*param_1,(void *)*param_2,_Size);
      param_1[1] = (longlong)pvVar4 + _Size;
    }
  }
  return param_1;
}

