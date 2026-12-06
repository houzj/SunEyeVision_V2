
undefined8 FUN_180106dd0(undefined8 param_1,longlong *param_2)

{
  __uint64 _Var1;
  undefined8 uVar2;
  basic_ostream<char,std::char_traits<char>_> *this;
  basic_ostream<char,struct_std::char_traits<char>_> *pbVar3;
  longlong *plVar4;
  undefined8 local_110;
  longlong local_108 [2];
  basic_ostream<char,std::char_traits<char>_> local_f8 [8];
  undefined **local_f0;
  basic_iostream<char,std::char_traits<char>_> local_e8 [16];
  undefined8 *local_d8;
  undefined8 *local_d0;
  undefined8 *local_b0;
  undefined4 *local_98;
  undefined8 local_88;
  uint local_80;
  basic_ios<char,std::char_traits<char>_> local_70 [104];
  
  local_110 = 0xfffffffffffffffe;
  FUN_180090320(local_108);
  _Var1 = param_2[1];
  uVar2 = FUN_180037640(local_f8,"Module list detail: ");
  this = (basic_ostream<char,std::char_traits<char>_> *)FUN_180037640(uVar2,"number=");
  pbVar3 = std::basic_ostream<char,std::char_traits<char>_>::operator<<(this,_Var1);
  FUN_180037640(pbVar3,&DAT_180229030);
  plVar4 = *(longlong **)*param_2;
  if (plVar4 != (longlong *)*param_2) {
    do {
      pbVar3 = std::basic_ostream<char,std::char_traits<char>_>::operator<<
                         (local_f8,*(int *)(plVar4[2] + 0x2c));
      FUN_180037640(pbVar3,&DAT_18022902c);
      plVar4 = (longlong *)*plVar4;
    } while (plVar4 != (longlong *)*param_2);
  }
  FUN_180037640(local_f8,&DAT_180229030);
  FUN_1800903d0(local_108,param_1);
  *(undefined ***)((longlong)local_108 + (longlong)*(int *)(local_108[0] + 4)) =
       std::basic_stringstream<char,std::char_traits<char>,std::allocator<char>_>::vftable;
  *(int *)((longlong)local_108 + (longlong)*(int *)(local_108[0] + 4) + -4) =
       *(int *)(local_108[0] + 4) + -0x98;
  local_f0 = std::basic_stringbuf<char,std::char_traits<char>,std::allocator<char>_>::vftable;
  if ((local_80 & 1) != 0) {
    operator_delete((void *)*local_d8);
  }
  std::basic_streambuf<char,std::char_traits<char>_>::setg
            ((basic_streambuf<char,std::char_traits<char>_> *)&local_f0,(char *)0x0,(char *)0x0,
             (char *)0x0);
  *local_d0 = 0;
  *local_b0 = 0;
  *local_98 = 0;
  local_88 = 0;
  local_80 = local_80 & 0xfffffffe;
  std::basic_streambuf<char,std::char_traits<char>_>::~basic_streambuf<char,std::char_traits<char>_>
            ((basic_streambuf<char,std::char_traits<char>_> *)&local_f0);
  std::basic_iostream<char,std::char_traits<char>_>::~basic_iostream<char,std::char_traits<char>_>
            (local_e8);
  std::basic_ios<char,std::char_traits<char>_>::~basic_ios<char,std::char_traits<char>_>(local_70);
  return param_1;
}

