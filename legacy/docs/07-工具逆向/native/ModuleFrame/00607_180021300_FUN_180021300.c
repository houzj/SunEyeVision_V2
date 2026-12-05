
ulonglong FUN_180021300(undefined8 *param_1,wchar_t *param_2,uint param_3)

{
  basic_istream<char,std::char_traits<char>_> *this;
  undefined1 auVar1 [16];
  undefined1 auVar2 [16];
  longlong lVar3;
  ulonglong extraout_RAX;
  ulonglong extraout_RAX_00;
  longlong *plVar4;
  ulonglong uVar5;
  size_t _MaxCount;
  uint local_res18 [4];
  size_t sVar6;
  
  _MaxCount = 0xffffffffffffffff;
  do {
    sVar6 = _MaxCount;
    _MaxCount = sVar6 + 1;
  } while (param_2[_MaxCount] != L'\0');
  local_res18[0] = param_3 & 0xffffff00;
  FUN_1800310d0(param_1,sVar6 + 2,local_res18);
  wcstombs((char *)*param_1,param_2,_MaxCount);
  this = (basic_istream<char,std::char_traits<char>_> *)(param_1 + 4);
  lVar3 = FUN_180034c90(param_1 + 7);
  if (lVar3 == 0) {
    std::basic_ios<char,std::char_traits<char>_>::setstate
              ((basic_ios<char,std::char_traits<char>_> *)(this + *(int *)(*(longlong *)this + 4)),2
               ,false);
    uVar5 = extraout_RAX;
  }
  else {
    std::basic_ios<char,std::char_traits<char>_>::clear
              ((basic_ios<char,std::char_traits<char>_> *)(this + *(int *)(*(longlong *)this + 4)),0
               ,false);
    uVar5 = extraout_RAX_00;
  }
  if (param_1[0x19] == 0) {
    return uVar5 & 0xffffffffffffff00;
  }
  *(undefined4 *)(param_1 + 3) = 3;
  std::basic_istream<char,std::char_traits<char>_>::seekg(this,0,2);
  plVar4 = (longlong *)std::basic_istream<char,std::char_traits<char>_>::tellg(this);
  uVar5 = *plVar4 + plVar4[1];
  param_1[0x29] = uVar5;
  auVar1._8_8_ = 0;
  auVar1._0_8_ = param_1[0x27];
  auVar2._8_8_ = 0;
  auVar2._0_8_ = uVar5;
  param_1[0x28] = (ulonglong)(uVar5 % (ulonglong)param_1[0x27] != 0) + SUB168(auVar2 / auVar1,0);
  return CONCAT71(SUB167(auVar2 / auVar1,1),1);
}

