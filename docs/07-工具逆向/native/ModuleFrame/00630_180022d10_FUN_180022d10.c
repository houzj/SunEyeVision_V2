
undefined1 FUN_180022d10(undefined8 param_1,char *param_2)

{
  undefined1 auVar1 [16];
  undefined1 uVar2;
  __uint64 _Var3;
  wchar_t *_Dest;
  size_t _MaxCount;
  size_t sVar4;
  
  _MaxCount = 0xffffffffffffffff;
  do {
    sVar4 = _MaxCount;
    _MaxCount = sVar4 + 1;
  } while (param_2[_MaxCount] != '\0');
  auVar1._8_8_ = 0;
  auVar1._0_8_ = sVar4 + 2;
  _Var3 = SUB168(ZEXT816(2) * auVar1,0);
  if (SUB168(ZEXT816(2) * auVar1,8) != 0) {
    _Var3 = 0xffffffffffffffff;
  }
  _Dest = operator_new(_Var3);
  mbstowcs(_Dest,param_2,_MaxCount);
  _Dest[_MaxCount] = L'\0';
  uVar2 = FUN_180022520(param_1,_Dest);
  operator_delete__(_Dest);
  return uVar2;
}

