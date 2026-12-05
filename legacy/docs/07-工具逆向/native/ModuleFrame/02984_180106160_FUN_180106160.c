
void FUN_180106160(longlong *param_1,undefined8 param_2)

{
  undefined1 auVar1 [16];
  int iVar2;
  __uint64 _Var3;
  void *_Dst;
  
  iVar2 = *(int *)((longlong)param_1 + 0x5c) + 1;
  if ((int)param_1[0xb] < iVar2) {
    iVar2 = iVar2 * 2;
    auVar1._8_8_ = 0;
    auVar1._0_8_ = (longlong)iVar2;
    _Var3 = SUB168(ZEXT816(8) * auVar1,0);
    if (SUB168(ZEXT816(8) * auVar1,8) != 0) {
      _Var3 = 0xffffffffffffffff;
    }
    _Dst = operator_new(_Var3);
    memcpy(_Dst,(void *)*param_1,(longlong)*(int *)((longlong)param_1 + 0x5c) << 3);
    if ((longlong *)*param_1 != param_1 + 1) {
      operator_delete__((longlong *)*param_1);
    }
    *param_1 = (longlong)_Dst;
    *(int *)(param_1 + 0xb) = iVar2;
  }
  *(undefined8 *)(*param_1 + (longlong)*(int *)((longlong)param_1 + 0x5c) * 8) = param_2;
  *(int *)((longlong)param_1 + 0x5c) = *(int *)((longlong)param_1 + 0x5c) + 1;
  return;
}

