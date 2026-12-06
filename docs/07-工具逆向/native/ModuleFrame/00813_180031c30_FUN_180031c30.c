
basic_streambuf<char,std::char_traits<char>_> *
FUN_180031c30(basic_streambuf<char,std::char_traits<char>_> *param_1,char *param_2,size_t param_3)

{
  longlong lVar1;
  undefined4 uVar2;
  int iVar3;
  
  if (*(FILE **)(param_1 + 0x90) != (FILE *)0x0) {
    if ((param_2 == (char *)0x0) && (param_3 == 0)) {
      iVar3 = 4;
    }
    else {
      iVar3 = 0;
    }
    iVar3 = setvbuf(*(FILE **)(param_1 + 0x90),param_2,iVar3,param_3);
    if (iVar3 == 0) {
      lVar1 = *(longlong *)(param_1 + 0x90);
      param_1[0x88] = (basic_streambuf<char,std::char_traits<char>_>)0x1;
      param_1[0x81] = (basic_streambuf<char,std::char_traits<char>_>)0x0;
      std::basic_streambuf<char,std::char_traits<char>_>::_Init(param_1);
      if (lVar1 != 0) {
        *(longlong *)(param_1 + 0x38) = lVar1;
        *(longlong *)(param_1 + 0x40) = lVar1;
        *(longlong *)(param_1 + 0x18) = lVar1 + 0x10;
        *(longlong *)(param_1 + 0x20) = lVar1 + 0x10;
        *(longlong *)(param_1 + 0x50) = lVar1 + 8;
        *(longlong *)(param_1 + 0x58) = lVar1 + 8;
      }
      uVar2 = DAT_1802b2280;
      *(longlong *)(param_1 + 0x90) = lVar1;
      *(undefined4 *)(param_1 + 0x84) = uVar2;
      *(undefined8 *)(param_1 + 0x78) = 0;
      return param_1;
    }
  }
  return (basic_streambuf<char,std::char_traits<char>_> *)0x0;
}

