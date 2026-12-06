
basic_streambuf<char,std::char_traits<char>_> *
FUN_180034c90(basic_streambuf<char,std::char_traits<char>_> *param_1,char *param_2,int param_3)

{
  bool bVar1;
  _iobuf *p_Var2;
  undefined8 uVar3;
  codecvt_base *this;
  undefined8 *puVar4;
  longlong *local_res8;
  
  if ((*(longlong *)(param_1 + 0x90) == 0) &&
     (p_Var2 = std::_Fiopen(param_2,param_3,0x40), p_Var2 != (_iobuf *)0x0)) {
    param_1[0x88] = (basic_streambuf<char,std::char_traits<char>_>)0x1;
    param_1[0x81] = (basic_streambuf<char,std::char_traits<char>_>)0x0;
    std::basic_streambuf<char,std::char_traits<char>_>::_Init(param_1);
    *(char ***)(param_1 + 0x18) = &p_Var2->_base;
    *(char ***)(param_1 + 0x20) = &p_Var2->_base;
    *(_iobuf **)(param_1 + 0x38) = p_Var2;
    *(_iobuf **)(param_1 + 0x40) = p_Var2;
    *(int **)(param_1 + 0x50) = &p_Var2->_cnt;
    *(int **)(param_1 + 0x58) = &p_Var2->_cnt;
    *(_iobuf **)(param_1 + 0x90) = p_Var2;
    *(undefined4 *)(param_1 + 0x84) = DAT_1802b2280;
    *(undefined8 *)(param_1 + 0x78) = 0;
    uVar3 = std::basic_streambuf<char,std::char_traits<char>_>::getloc(param_1);
    this = (codecvt_base *)FUN_180037810(uVar3);
    bVar1 = std::codecvt_base::always_noconv(this);
    if (bVar1) {
      *(undefined8 *)(param_1 + 0x78) = 0;
    }
    else {
      *(codecvt_base **)(param_1 + 0x78) = this;
      std::basic_streambuf<char,std::char_traits<char>_>::_Init(param_1);
    }
    if ((local_res8 != (longlong *)0x0) &&
       (puVar4 = (undefined8 *)(**(code **)(*local_res8 + 0x10))(), puVar4 != (undefined8 *)0x0)) {
      (**(code **)*puVar4)(puVar4,1);
    }
  }
  else {
    param_1 = (basic_streambuf<char,std::char_traits<char>_> *)0x0;
  }
  return param_1;
}

