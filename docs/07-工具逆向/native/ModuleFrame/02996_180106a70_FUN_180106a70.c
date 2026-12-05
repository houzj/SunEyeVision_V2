
undefined8 FUN_180106a70(undefined8 param_1,int *param_2,undefined8 param_3,undefined8 param_4)

{
  int iVar1;
  undefined8 uVar2;
  basic_ostream<char,std::char_traits<char>_> *pbVar3;
  basic_ostream<char,struct_std::char_traits<char>_> *pbVar4;
  undefined1 *puVar5;
  char *pcVar6;
  int *piVar7;
  int iVar8;
  undefined4 uVar9;
  int iStack_12c;
  longlong local_128 [2];
  undefined1 local_118 [8];
  undefined **local_110;
  basic_iostream<char,std::char_traits<char>_> local_108 [16];
  undefined8 *local_f8;
  undefined8 *local_f0;
  undefined8 *local_d8;
  undefined8 *local_d0;
  undefined4 *local_c0;
  undefined4 *local_b8;
  undefined8 local_a8;
  uint local_a0;
  basic_ios<char,std::char_traits<char>_> local_90 [104];
  undefined8 local_28;
  
  local_28 = 0xfffffffffffffffe;
  iVar8 = 0;
  uVar9 = 0;
  FUN_180090320(local_128);
  uVar2 = FUN_180037640(local_118,"Subscribe detail: ",param_3,param_4,uVar9);
  pbVar3 = (basic_ostream<char,std::char_traits<char>_> *)FUN_180037640(uVar2,"number=");
  pbVar4 = std::basic_ostream<char,std::char_traits<char>_>::operator<<(pbVar3,*param_2);
  FUN_180037640(pbVar4,&DAT_180229030);
  if (0 < *param_2) {
    piVar7 = param_2 + 0x65;
    do {
      pbVar3 = (basic_ostream<char,std::char_traits<char>_> *)FUN_180037640(local_118,"Index:");
      pbVar4 = std::basic_ostream<char,std::char_traits<char>_>::operator<<(pbVar3,iVar8);
      FUN_180037640(pbVar4,&DAT_180229030);
      pbVar3 = (basic_ostream<char,std::char_traits<char>_> *)
               FUN_180037640(local_118,"Src var: module id=");
      pbVar4 = std::basic_ostream<char,std::char_traits<char>_>::operator<<(pbVar3,piVar7[-100]);
      uVar2 = FUN_180037640(pbVar4,", var name=");
      uVar2 = FUN_180037640(uVar2,piVar7 + -99);
      FUN_180037640(uVar2,&DAT_180229030);
      FUN_180037640(local_118,"Dst Var: ");
      iVar1 = piVar7[-0x33];
      if (iVar1 == 1) {
        puVar5 = (undefined1 *)FUN_180037640(local_118,"constant, value=");
        pcVar6 = (char *)(piVar7 + -0x32);
LAB_180106cc8:
        pbVar4 = (basic_ostream<char,struct_std::char_traits<char>_> *)FUN_180037640(puVar5,pcVar6);
      }
      else {
        if (iVar1 == 2) {
          pcVar6 = "global value, refer to trigger string";
          puVar5 = local_118;
          goto LAB_180106cc8;
        }
        puVar5 = local_118;
        if (iVar1 != 3) {
          pcVar6 = "invalid param";
          goto LAB_180106cc8;
        }
        FUN_180037640(puVar5,"variable value: ");
        pbVar3 = (basic_ostream<char,std::char_traits<char>_> *)
                 FUN_180037640(local_118,"module id=");
        pbVar4 = std::basic_ostream<char,std::char_traits<char>_>::operator<<(pbVar3,*piVar7);
        uVar2 = FUN_180037640(pbVar4,", var name=");
        uVar2 = FUN_180037640(uVar2,piVar7 + 1);
        FUN_180037640(uVar2,&DAT_180229030);
        FUN_180037640(local_118,"variable index: ");
        iVar1 = piVar7[-0x32];
        if (iVar1 == 1) {
          pcVar6 = &DAT_18022555c;
          puVar5 = local_118;
          goto LAB_180106cc8;
        }
        if (iVar1 != 2) {
          puVar5 = local_118;
          if (iVar1 == 3) {
            pbVar3 = (basic_ostream<char,std::char_traits<char>_> *)
                     FUN_180037640(puVar5,"variable, moduleid=");
            pbVar4 = std::basic_ostream<char,std::char_traits<char>_>::operator<<
                               (pbVar3,piVar7[-0x31]);
            puVar5 = (undefined1 *)FUN_180037640(pbVar4,", var name=");
            pcVar6 = (char *)(piVar7 + -0x30);
          }
          else {
            pcVar6 = "invalid index";
          }
          goto LAB_180106cc8;
        }
        pbVar3 = (basic_ostream<char,std::char_traits<char>_> *)
                 FUN_180037640(local_118,"constant, value=");
        pbVar4 = std::basic_ostream<char,std::char_traits<char>_>::operator<<(pbVar3,piVar7[-0x31]);
      }
      FUN_180037640(pbVar4,&DAT_180229030);
      iVar8 = iVar8 + 1;
      piVar7 = piVar7 + 0xb5;
    } while (iVar8 < *param_2);
  }
  FUN_180037640(local_118,&DAT_180229030);
  FUN_1800903d0(local_128,param_1);
  *(undefined ***)((longlong)local_128 + (longlong)*(int *)(local_128[0] + 4)) =
       std::basic_stringstream<char,std::char_traits<char>,std::allocator<char>_>::vftable;
  *(int *)((longlong)&iStack_12c + (longlong)*(int *)(local_128[0] + 4)) =
       *(int *)(local_128[0] + 4) + -0x98;
  local_110 = std::basic_stringbuf<char,std::char_traits<char>,std::allocator<char>_>::vftable;
  if ((local_a0 & 1) != 0) {
    operator_delete((void *)*local_f8);
  }
  *local_f8 = 0;
  *local_d8 = 0;
  *local_c0 = 0;
  *local_f0 = 0;
  *local_d0 = 0;
  *local_b8 = 0;
  local_a8 = 0;
  local_a0 = local_a0 & 0xfffffffe;
  std::basic_streambuf<char,std::char_traits<char>_>::~basic_streambuf<char,std::char_traits<char>_>
            ((basic_streambuf<char,std::char_traits<char>_> *)&local_110);
  std::basic_iostream<char,std::char_traits<char>_>::~basic_iostream<char,std::char_traits<char>_>
            (local_108);
  std::basic_ios<char,std::char_traits<char>_>::~basic_ios<char,std::char_traits<char>_>(local_90);
  return param_1;
}

