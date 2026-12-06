
undefined8 FUN_180106f70(undefined8 param_1,int *param_2,undefined8 param_3,undefined8 param_4)

{
  basic_ostream<char,std::char_traits<char>_> *pbVar1;
  basic_ostream<char,struct_std::char_traits<char>_> *pbVar2;
  int iVar3;
  int iVar4;
  int *piVar5;
  undefined4 uVar6;
  undefined8 uVar7;
  longlong local_118 [2];
  basic_ostream<char,std::char_traits<char>_> local_108 [8];
  undefined **local_100;
  basic_iostream<char,std::char_traits<char>_> local_f8 [16];
  undefined8 *local_e8;
  undefined8 *local_e0;
  undefined8 *local_c8;
  undefined8 *local_c0;
  undefined4 *local_b0;
  undefined4 *local_a8;
  undefined8 local_98;
  uint local_90;
  basic_ios<char,std::char_traits<char>_> local_80 [104];
  
  uVar7 = 0xfffffffffffffffe;
  iVar4 = 0;
  uVar6 = 0;
  FUN_180090320(local_118);
  uVar7 = FUN_180037640(local_108,"Loop detail: ",param_3,param_4,uVar6,uVar7);
  pbVar1 = (basic_ostream<char,std::char_traits<char>_> *)FUN_180037640(uVar7,"parent id=");
  pbVar2 = std::basic_ostream<char,std::char_traits<char>_>::operator<<(pbVar1,*param_2);
  pbVar1 = (basic_ostream<char,std::char_traits<char>_> *)FUN_180037640(pbVar2,", start=");
  pbVar2 = std::basic_ostream<char,std::char_traits<char>_>::operator<<(pbVar1,param_2[1]);
  pbVar1 = (basic_ostream<char,std::char_traits<char>_> *)FUN_180037640(pbVar2,",stop=");
  pbVar2 = std::basic_ostream<char,std::char_traits<char>_>::operator<<(pbVar1,param_2[2]);
  pbVar1 = (basic_ostream<char,std::char_traits<char>_> *)FUN_180037640(pbVar2,", interval=");
  std::basic_ostream<char,std::char_traits<char>_>::operator<<(pbVar1,param_2[3]);
  uVar7 = FUN_180037640(local_108,&DAT_180229030);
  pbVar1 = (basic_ostream<char,std::char_traits<char>_> *)FUN_180037640(uVar7,"inner head, number=")
  ;
  pbVar2 = std::basic_ostream<char,std::char_traits<char>_>::operator<<(pbVar1,param_2[4]);
  FUN_180037640(pbVar2,&DAT_180230584);
  if (0 < param_2[4]) {
    piVar5 = param_2 + 5;
    iVar3 = iVar4;
    do {
      pbVar2 = std::basic_ostream<char,std::char_traits<char>_>::operator<<(local_108,*piVar5);
      FUN_180037640(pbVar2,&DAT_18022902c);
      iVar3 = iVar3 + 1;
      piVar5 = piVar5 + 1;
    } while (iVar3 < param_2[4]);
  }
  uVar7 = FUN_180037640(local_108,&DAT_180229030);
  pbVar1 = (basic_ostream<char,std::char_traits<char>_> *)FUN_180037640(uVar7,"inner tail, number=")
  ;
  pbVar2 = std::basic_ostream<char,std::char_traits<char>_>::operator<<(pbVar1,param_2[0x115]);
  FUN_180037640(pbVar2,&DAT_180230584);
  if (0 < param_2[0x115]) {
    piVar5 = param_2 + 0x116;
    iVar3 = iVar4;
    do {
      pbVar2 = std::basic_ostream<char,std::char_traits<char>_>::operator<<(local_108,*piVar5);
      FUN_180037640(pbVar2,&DAT_18022902c);
      iVar3 = iVar3 + 1;
      piVar5 = piVar5 + 1;
    } while (iVar3 < param_2[0x115]);
  }
  uVar7 = FUN_180037640(local_108,&DAT_180229030);
  pbVar1 = (basic_ostream<char,std::char_traits<char>_> *)FUN_180037640(uVar7,"outer head, number=")
  ;
  pbVar2 = std::basic_ostream<char,std::char_traits<char>_>::operator<<(pbVar1,param_2[0x226]);
  FUN_180037640(pbVar2,&DAT_180230584);
  if (0 < param_2[0x226]) {
    piVar5 = param_2 + 0x227;
    iVar3 = iVar4;
    do {
      pbVar2 = std::basic_ostream<char,std::char_traits<char>_>::operator<<(local_108,*piVar5);
      FUN_180037640(pbVar2,&DAT_18022902c);
      iVar3 = iVar3 + 1;
      piVar5 = piVar5 + 1;
    } while (iVar3 < param_2[0x226]);
  }
  uVar7 = FUN_180037640(local_108,&DAT_180229030);
  pbVar1 = (basic_ostream<char,std::char_traits<char>_> *)FUN_180037640(uVar7,"outer tail, number=")
  ;
  pbVar2 = std::basic_ostream<char,std::char_traits<char>_>::operator<<(pbVar1,param_2[0x337]);
  FUN_180037640(pbVar2,&DAT_180230584);
  if (0 < param_2[0x337]) {
    piVar5 = param_2 + 0x338;
    do {
      pbVar2 = std::basic_ostream<char,std::char_traits<char>_>::operator<<(local_108,*piVar5);
      FUN_180037640(pbVar2,&DAT_18022902c);
      iVar4 = iVar4 + 1;
      piVar5 = piVar5 + 1;
    } while (iVar4 < param_2[0x337]);
  }
  FUN_180037640(local_108,&DAT_180229030);
  FUN_1800903d0(local_118,param_1);
  *(undefined ***)((longlong)local_118 + (longlong)*(int *)(local_118[0] + 4)) =
       std::basic_stringstream<char,std::char_traits<char>,std::allocator<char>_>::vftable;
  *(int *)(&stack0xfffffffffffffee4 + *(int *)(local_118[0] + 4)) =
       *(int *)(local_118[0] + 4) + -0x98;
  local_100 = std::basic_stringbuf<char,std::char_traits<char>,std::allocator<char>_>::vftable;
  if ((local_90 & 1) != 0) {
    operator_delete((void *)*local_e8);
  }
  *local_e8 = 0;
  *local_c8 = 0;
  *local_b0 = 0;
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

