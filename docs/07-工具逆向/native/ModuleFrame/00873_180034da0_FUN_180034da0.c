
basic_streambuf<char,std::char_traits<char>_> *
FUN_180034da0(basic_streambuf<char,std::char_traits<char>_> *param_1)

{
  undefined4 uVar1;
  char cVar2;
  int iVar3;
  basic_streambuf<char,std::char_traits<char>_> *pbVar4;
  
  if (*(longlong *)(param_1 + 0x90) == 0) {
    pbVar4 = (basic_streambuf<char,std::char_traits<char>_> *)0x0;
  }
  else {
    cVar2 = FUN_180034e30();
    pbVar4 = param_1;
    if (cVar2 == '\0') {
      pbVar4 = (basic_streambuf<char,std::char_traits<char>_> *)0x0;
    }
    iVar3 = fclose(*(FILE **)(param_1 + 0x90));
    if (iVar3 != 0) {
      pbVar4 = (basic_streambuf<char,std::char_traits<char>_> *)0x0;
    }
  }
  param_1[0x88] = (basic_streambuf<char,std::char_traits<char>_>)0x0;
  param_1[0x81] = (basic_streambuf<char,std::char_traits<char>_>)0x0;
  std::basic_streambuf<char,std::char_traits<char>_>::_Init(param_1);
  uVar1 = DAT_1802b2280;
  *(undefined8 *)(param_1 + 0x90) = 0;
  *(undefined4 *)(param_1 + 0x84) = uVar1;
  *(undefined8 *)(param_1 + 0x78) = 0;
  return pbVar4;
}

