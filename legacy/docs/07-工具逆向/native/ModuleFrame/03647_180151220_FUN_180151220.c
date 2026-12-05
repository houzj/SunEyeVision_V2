
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_180151220(undefined8 param_1,undefined8 param_2)

{
  codecvt<wchar_t,char,int> *this;
  undefined8 *puVar1;
  codecvt<wchar_t,char,int> *pcVar2;
  undefined1 auStack_c8 [32];
  undefined **local_a8 [2];
  _Locimp *local_98;
  undefined1 local_90;
  undefined7 uStack_8f;
  undefined8 local_80;
  ulonglong local_78;
  undefined2 local_70;
  undefined6 uStack_6e;
  undefined8 local_60;
  ulonglong local_58;
  undefined2 local_4c;
  undefined1 local_4a;
  ulonglong local_38;
  
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_c8;
  local_a8[0] = std::
                wstring_convert<std::codecvt_utf8<wchar_t,1114111,0>,wchar_t,std::allocator<wchar_t>,std::allocator<char>_>
                ::vftable;
  local_98 = std::locale::_Init(true);
  pcVar2 = (codecvt<wchar_t,char,int> *)0x0;
  local_78 = 0xf;
  local_58 = 7;
  local_80 = 0;
  local_90 = 0;
  local_60 = 0;
  local_70 = 0;
  local_4c = 0;
  local_4a = 0;
  this = operator_new(0x40);
  if (this != (codecvt<wchar_t,char,int> *)0x0) {
    std::codecvt<wchar_t,char,int>::codecvt<wchar_t,char,int>(this,0);
    *(undefined ***)this = std::codecvt_utf8<wchar_t,1114111,0>::vftable;
    pcVar2 = this;
  }
  FUN_1801507b0(local_a8,pcVar2);
  FUN_1801511e0(local_a8,param_1,param_2);
  local_a8[0] = std::
                wstring_convert<std::codecvt_utf8<wchar_t,1114111,0>,wchar_t,std::allocator<wchar_t>,std::allocator<char>_>
                ::vftable;
  if (7 < local_58) {
    operator_delete((void *)CONCAT62(uStack_6e,local_70));
  }
  local_58 = 7;
  local_60 = 0;
  local_70 = 0;
  if (0xf < local_78) {
    operator_delete((void *)CONCAT71(uStack_8f,local_90));
  }
  local_78 = 0xf;
  local_80 = 0;
  local_90 = 0;
  if ((local_98 != (_Locimp *)0x0) &&
     (puVar1 = (undefined8 *)(**(code **)(*(longlong *)local_98 + 0x10))(),
     puVar1 != (undefined8 *)0x0)) {
    (**(code **)*puVar1)(puVar1,1);
  }
  return param_1;
}

