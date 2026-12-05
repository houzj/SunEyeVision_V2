
undefined8 FUN_180108040(undefined8 param_1,int *param_2)

{
  longlong lVar1;
  basic_ostream<char,std::char_traits<char>_> *pbVar2;
  basic_ostream<char,struct_std::char_traits<char>_> *pbVar3;
  undefined8 uVar4;
  uint uVar5;
  ulonglong uVar7;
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
  ulonglong uVar6;
  
  local_120 = 0xfffffffffffffffe;
  uVar6 = 0;
  FUN_180090320(local_118);
  pbVar2 = (basic_ostream<char,std::char_traits<char>_> *)FUN_180037640(local_108,"procedure id = ")
  ;
  pbVar3 = std::basic_ostream<char,std::char_traits<char>_>::operator<<(pbVar2,*param_2);
  pbVar2 = (basic_ostream<char,std::char_traits<char>_> *)FUN_180037640(pbVar3,", state number=");
  pbVar3 = std::basic_ostream<char,std::char_traits<char>_>::operator<<(pbVar2,param_2[1]);
  FUN_180037640(pbVar3,&DAT_180229030);
  uVar7 = uVar6;
  if (0 < param_2[1]) {
    do {
      lVar1 = *(longlong *)(param_2 + 2);
      pbVar2 = (basic_ostream<char,std::char_traits<char>_> *)
               FUN_180037640(local_108,&DAT_18022ed60);
      pbVar3 = std::basic_ostream<char,std::char_traits<char>_>::operator<<(pbVar2,(int)uVar6);
      uVar4 = FUN_180037640(pbVar3,"] : (");
      pbVar2 = (basic_ostream<char,std::char_traits<char>_> *)FUN_180037640(uVar4,"module id=");
      pbVar3 = std::basic_ostream<char,std::char_traits<char>_>::operator<<
                         (pbVar2,*(int *)(lVar1 + uVar7));
      pbVar2 = (basic_ostream<char,std::char_traits<char>_> *)
               FUN_180037640(pbVar3,", process return=");
      pbVar3 = std::basic_ostream<char,std::char_traits<char>_>::operator<<
                         (pbVar2,*(int *)(lVar1 + 4 + uVar7));
      pbVar2 = (basic_ostream<char,std::char_traits<char>_> *)
               FUN_180037640(pbVar3,", module status=");
      pbVar3 = std::basic_ostream<char,std::char_traits<char>_>::operator<<
                         (pbVar2,*(int *)(lVar1 + 8 + uVar7));
      FUN_180037640(pbVar3,&DAT_180229030);
      uVar5 = (int)uVar6 + 1;
      uVar6 = (ulonglong)uVar5;
      uVar7 = uVar7 + 0x28;
    } while ((int)uVar5 < param_2[1]);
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

