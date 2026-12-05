
undefined1 FUN_180021200(longlong param_1,wchar_t *param_2)

{
  longlong *plVar1;
  undefined1 uVar2;
  char *_Dest;
  longlong lVar3;
  size_t _MaxCount;
  size_t sVar4;
  
  _MaxCount = 0xffffffffffffffff;
  do {
    sVar4 = _MaxCount;
    _MaxCount = sVar4 + 1;
  } while (param_2[_MaxCount] != L'\0');
  _Dest = operator_new(sVar4 + 2);
  wcstombs(_Dest,param_2,_MaxCount);
  _Dest[_MaxCount] = '\0';
  plVar1 = (longlong *)(param_1 + 0x20);
  lVar3 = FUN_180034c90(param_1 + 0x38);
  if (lVar3 == 0) {
    std::basic_ios<char,std::char_traits<char>_>::setstate
              ((basic_ios<char,std::char_traits<char>_> *)
               ((longlong)*(int *)(*plVar1 + 4) + (longlong)plVar1),2,false);
  }
  else {
    std::basic_ios<char,std::char_traits<char>_>::clear
              ((basic_ios<char,std::char_traits<char>_> *)
               ((longlong)*(int *)(*plVar1 + 4) + (longlong)plVar1),0,false);
  }
  lVar3 = FUN_180034da0(param_1 + 0x38);
  if (lVar3 == 0) {
    std::basic_ios<char,std::char_traits<char>_>::setstate
              ((basic_ios<char,std::char_traits<char>_> *)
               ((longlong)*(int *)(*plVar1 + 4) + (longlong)plVar1),2,false);
  }
  std::basic_ios<char,std::char_traits<char>_>::clear
            ((basic_ios<char,std::char_traits<char>_> *)
             ((longlong)*(int *)(*plVar1 + 4) + 0x20 + param_1),0,false);
  uVar2 = FUN_180021300(param_1,param_2);
  operator_delete__(_Dest);
  return uVar2;
}

