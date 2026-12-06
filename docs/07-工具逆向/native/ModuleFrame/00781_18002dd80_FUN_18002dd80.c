
ulonglong FUN_18002dd80(longlong param_1,undefined8 param_2)

{
  int iVar1;
  ulonglong uVar2;
  __uint64 _Var3;
  wchar_t *_Dest;
  ulonglong extraout_RAX;
  
  if (*(longlong *)(param_1 + 0xe0) != 0) {
    FUN_180022780();
  }
  uVar2 = FUN_180022d10(param_1,param_2);
  if ((char)uVar2 != '\0') {
    _Var3 = SUB168(ZEXT816(2) * ZEXT816(9),0);
    if (SUB168(ZEXT816(2) * ZEXT816(9),8) != 0) {
      _Var3 = 0xffffffffffffffff;
    }
    _Dest = operator_new(_Var3);
    mbstowcs(_Dest,"Workbook",8);
    _Dest[8] = L'\0';
    iVar1 = FUN_180022b50(param_1,_Dest);
    operator_delete__(_Dest);
    uVar2 = extraout_RAX;
    if (iVar1 == 1) {
      uVar2 = FUN_18002dbb0(param_1);
      return uVar2;
    }
  }
  return uVar2 & 0xffffffffffffff00;
}

