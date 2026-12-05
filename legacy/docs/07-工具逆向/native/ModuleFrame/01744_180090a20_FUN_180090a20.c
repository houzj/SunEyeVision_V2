
basic_ios<char,std::char_traits<char>_> *
FUN_180090a20(basic_ios<char,std::char_traits<char>_> *param_1,uint param_2)

{
  basic_ios<char,std::char_traits<char>_> *pbVar1;
  
  pbVar1 = param_1 + -0x98;
  *(undefined ***)(param_1 + (longlong)*(int *)(*(longlong *)pbVar1 + 4) + -0x98) =
       std::basic_stringstream<char,std::char_traits<char>,std::allocator<char>_>::vftable;
  *(int *)(param_1 + (longlong)*(int *)(*(longlong *)(param_1 + -0x98) + 4) + -0x9c) =
       *(int *)(*(longlong *)(param_1 + -0x98) + 4) + -0x98;
  FUN_180090400(param_1 + -0x80);
  std::basic_iostream<char,std::char_traits<char>_>::~basic_iostream<char,std::char_traits<char>_>
            ((basic_iostream<char,std::char_traits<char>_> *)(param_1 + -0x78));
  std::basic_ios<char,std::char_traits<char>_>::~basic_ios<char,std::char_traits<char>_>(param_1);
  if ((param_2 & 1) != 0) {
    operator_delete(pbVar1);
  }
  return pbVar1;
}

