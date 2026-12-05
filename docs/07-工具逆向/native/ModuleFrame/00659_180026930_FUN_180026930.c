
undefined8 * FUN_180026930(undefined8 *param_1)

{
  wchar_t wVar1;
  __uint64 _Var2;
  wchar_t *pwVar3;
  wchar_t *pwVar4;
  
  *(undefined1 *)(param_1 + 2) = 1;
  if ((void *)param_1[1] != (void *)0x0) {
    operator_delete__((void *)param_1[1]);
    param_1[1] = 0;
  }
  if ((void *)*param_1 != (void *)0x0) {
    operator_delete__((void *)*param_1);
    *param_1 = 0;
  }
  _Var2 = SUB168(ZEXT816(2) * ZEXT816(6),0);
  if (SUB168(ZEXT816(2) * ZEXT816(6),8) != 0) {
    _Var2 = 0xffffffffffffffff;
  }
  pwVar3 = operator_new(_Var2);
  pwVar4 = L"Arial";
  *param_1 = pwVar3;
  do {
    wVar1 = *pwVar4;
    pwVar4 = pwVar4 + 1;
    *pwVar3 = wVar1;
    pwVar3 = pwVar3 + 1;
  } while (wVar1 != L'\0');
  return param_1;
}

