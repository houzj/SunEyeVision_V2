
undefined8 FUN_180107310(undefined8 param_1,int *param_2)

{
  basic_ostream<char,std::char_traits<char>_> *pbVar1;
  basic_ostream<char,struct_std::char_traits<char>_> *pbVar2;
  undefined8 uVar3;
  int iVar4;
  int *piVar5;
  undefined8 local_120;
  longlong local_118 [2];
  undefined1 local_108 [8];
  undefined **local_100;
  basic_iostream<char,std::char_traits<char>_> local_f8 [16];
  undefined8 *local_e8;
  undefined8 *local_e0;
  undefined8 *local_c0;
  undefined4 *local_a8;
  undefined8 local_98;
  uint local_90;
  basic_ios<char,std::char_traits<char>_> local_80 [104];
  
  local_120 = 0xfffffffffffffffe;
  iVar4 = 0;
  FUN_180090320(local_118);
  pbVar1 = (basic_ostream<char,std::char_traits<char>_> *)
           FUN_180037640(local_108,"Next module list detail:  number=");
  pbVar2 = std::basic_ostream<char,std::char_traits<char>_>::operator<<(pbVar1,*param_2);
  FUN_180037640(pbVar2,&DAT_180229030);
  if (0 < *param_2) {
    piVar5 = param_2 + 1;
    do {
      pbVar1 = (basic_ostream<char,std::char_traits<char>_> *)FUN_180037640(local_108,"module id=");
      pbVar2 = std::basic_ostream<char,std::char_traits<char>_>::operator<<(pbVar1,*piVar5);
      uVar3 = FUN_180037640(pbVar2,", name=");
      uVar3 = FUN_180037640(uVar3,param_2 + (longlong)iVar4 * 0x91 + 2);
      uVar3 = FUN_180037640(uVar3,", displayName=");
      uVar3 = FUN_180037640(uVar3,param_2 + (longlong)iVar4 * 0x91 + 0x12);
      FUN_180037640(uVar3,&DAT_180229030);
      iVar4 = iVar4 + 1;
      piVar5 = piVar5 + 0x91;
    } while (iVar4 < *param_2);
  }
  FUN_1800903d0(local_118,param_1);
  *(undefined ***)((longlong)local_118 + (longlong)*(int *)(local_118[0] + 4)) =
       std::basic_stringstream<char,std::char_traits<char>,std::allocator<char>_>::vftable;
  *(int *)((longlong)local_118 + (longlong)*(int *)(local_118[0] + 4) + -4) =
       *(int *)(local_118[0] + 4) + -0x98;
  local_100 = std::basic_stringbuf<char,std::char_traits<char>,std::allocator<char>_>::vftable;
  if ((local_90 & 1) != 0) {
    operator_delete((void *)*local_e8);
  }
  std::basic_streambuf<char,std::char_traits<char>_>::setg
            ((basic_streambuf<char,std::char_traits<char>_> *)&local_100,(char *)0x0,(char *)0x0,
             (char *)0x0);
  *local_e0 = 0;
  *local_c0 = 0;
  *local_a8 = 0;
  local_98 = 0;
  local_90 = local_90 & 0xfffffffe;
  std::basic_streambuf<char,std::char_traits<char>_>::~basic_streambuf<char,std::char_traits<char>_>
            ((basic_streambuf<char,std::char_traits<char>_> *)&local_100);
  std::basic_iostream<char,std::char_traits<char>_>::~basic_iostream<char,std::char_traits<char>_>
            (local_f8);
  std::basic_ios<char,std::char_traits<char>_>::~basic_ios<char,std::char_traits<char>_>(local_80);
  return param_1;
}

