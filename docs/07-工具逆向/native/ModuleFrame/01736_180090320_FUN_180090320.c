
basic_iostream<char,std::char_traits<char>_> *
FUN_180090320(basic_iostream<char,std::char_traits<char>_> *param_1,undefined8 param_2,
             undefined8 param_3,undefined8 param_4)

{
  int iVar1;
  undefined8 uVar2;
  
  uVar2 = 0xfffffffffffffffe;
  *(undefined **)param_1 = &DAT_180225b60;
  *(undefined **)(param_1 + 0x10) = &DAT_180225b68;
  std::basic_ios<char,std::char_traits<char>_>::basic_ios<char,std::char_traits<char>_>
            ((basic_ios<char,std::char_traits<char>_> *)(param_1 + 0x98));
  std::basic_iostream<char,std::char_traits<char>_>::basic_iostream<char,std::char_traits<char>_>
            (param_1,(basic_streambuf<char,std::char_traits<char>_> *)(param_1 + 0x18));
  *(undefined ***)(param_1 + *(int *)(*(longlong *)param_1 + 4)) =
       std::basic_stringstream<char,std::char_traits<char>,std::allocator<char>_>::vftable;
  iVar1 = *(int *)(*(longlong *)param_1 + 4) + -0x98;
  *(int *)(param_1 + (longlong)*(int *)(*(longlong *)param_1 + 4) + -4) = iVar1;
  FUN_180090b60(param_1 + 0x18,3,iVar1,param_4,uVar2);
  return param_1;
}

