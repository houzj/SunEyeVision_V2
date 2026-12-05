
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_180107820(undefined8 param_1,int *param_2)

{
  undefined8 uVar1;
  basic_ostream<char,std::char_traits<char>_> *pbVar2;
  basic_ostream<char,struct_std::char_traits<char>_> *pbVar3;
  undefined8 uVar4;
  int *piVar5;
  int iVar6;
  undefined1 auStack_198 [32];
  undefined4 local_178;
  undefined8 local_170;
  longlong local_168 [2];
  undefined1 local_158 [8];
  undefined **local_150;
  basic_iostream<char,std::char_traits<char>_> local_148 [16];
  undefined8 *local_138;
  undefined8 *local_130;
  undefined8 *local_110;
  undefined4 *local_f8;
  undefined8 local_e8;
  uint local_e0;
  basic_ios<char,std::char_traits<char>_> local_d0 [104];
  void *local_68 [3];
  ulonglong local_50;
  ulonglong local_48;
  
  local_170 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_198;
  iVar6 = 0;
  local_178 = 0;
  FUN_180090320(local_168);
  uVar1 = FUN_180037640(local_158,"Custom output record list detail: ");
  pbVar2 = (basic_ostream<char,std::char_traits<char>_> *)FUN_180037640(uVar1,"number=");
  pbVar3 = std::basic_ostream<char,std::char_traits<char>_>::operator<<(pbVar2,*param_2);
  FUN_180037640(pbVar3,&DAT_180229030);
  if (0 < *param_2) {
    piVar5 = param_2 + 0x22;
    do {
      uVar1 = FUN_180107710(local_68,piVar5[-0x21]);
      pbVar2 = (basic_ostream<char,std::char_traits<char>_> *)
               FUN_180037640(local_158,"Custom output[");
      pbVar3 = std::basic_ostream<char,std::char_traits<char>_>::operator<<(pbVar2,iVar6);
      uVar4 = FUN_180037640(pbVar3,"] : (");
      uVar1 = FUN_180091aa0(uVar4,uVar1);
      uVar1 = FUN_180037640(uVar1,&DAT_18022902c);
      uVar1 = FUN_180037640(uVar1,piVar5 + -0x20);
      uVar1 = FUN_180037640(uVar1,") -->");
      FUN_180037640(uVar1,&DAT_180229030);
      if (0xf < local_50) {
        operator_delete(local_68[0]);
      }
      uVar1 = FUN_180107500(local_68,piVar5);
      FUN_180091aa0(local_158,uVar1);
      if (0xf < local_50) {
        operator_delete(local_68[0]);
      }
      iVar6 = iVar6 + 1;
      piVar5 = piVar5 + 0xa5;
    } while (iVar6 < *param_2);
  }
  FUN_1800903d0(local_168,param_1);
  *(undefined ***)((longlong)local_168 + (longlong)*(int *)(local_168[0] + 4)) =
       std::basic_stringstream<char,std::char_traits<char>,std::allocator<char>_>::vftable;
  *(int *)((longlong)local_168 + (longlong)*(int *)(local_168[0] + 4) + -4) =
       *(int *)(local_168[0] + 4) + -0x98;
  local_150 = std::basic_stringbuf<char,std::char_traits<char>,std::allocator<char>_>::vftable;
  if ((local_e0 & 1) != 0) {
    operator_delete((void *)*local_138);
  }
  std::basic_streambuf<char,std::char_traits<char>_>::setg
            ((basic_streambuf<char,std::char_traits<char>_> *)&local_150,(char *)0x0,(char *)0x0,
             (char *)0x0);
  *local_130 = 0;
  *local_110 = 0;
  *local_f8 = 0;
  local_e8 = 0;
  local_e0 = local_e0 & 0xfffffffe;
  std::basic_streambuf<char,std::char_traits<char>_>::~basic_streambuf<char,std::char_traits<char>_>
            ((basic_streambuf<char,std::char_traits<char>_> *)&local_150);
  std::basic_iostream<char,std::char_traits<char>_>::~basic_iostream<char,std::char_traits<char>_>
            (local_148);
  std::basic_ios<char,std::char_traits<char>_>::~basic_ios<char,std::char_traits<char>_>(local_d0);
  return param_1;
}

