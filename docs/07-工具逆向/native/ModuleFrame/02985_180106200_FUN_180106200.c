
longlong FUN_180106200(longlong *param_1,int param_2)

{
  longlong lVar1;
  void *_Dst;
  int iVar2;
  
  iVar2 = (int)param_1[4] + param_2;
  if (*(int *)((longlong)param_1 + 0x1c) < iVar2) {
    iVar2 = iVar2 * 2;
    _Dst = operator_new((longlong)iVar2);
    memcpy(_Dst,(void *)*param_1,(longlong)(int)param_1[4]);
    if ((longlong *)*param_1 != param_1 + 1) {
      operator_delete__((longlong *)*param_1);
    }
    *param_1 = (longlong)_Dst;
    *(int *)((longlong)param_1 + 0x1c) = iVar2;
  }
  lVar1 = param_1[4];
  *(int *)(param_1 + 4) = (int)lVar1 + param_2;
  return (longlong)(int)lVar1 + *param_1;
}

