
undefined8 FUN_180107500(undefined8 param_1,int *param_2,undefined8 param_3,undefined8 param_4)

{
  int iVar1;
  basic_ostream<char,std::char_traits<char>_> *pbVar2;
  undefined1 *puVar3;
  basic_ostream<char,struct_std::char_traits<char>_> *pbVar4;
  char *pcVar5;
  undefined4 uVar6;
  undefined8 uVar7;
  longlong local_108 [2];
  undefined1 local_f8 [8];
  undefined1 local_f0 [8];
  basic_iostream<char,std::char_traits<char>_> local_e8 [120];
  basic_ios<char,std::char_traits<char>_> local_70 [104];
  
  uVar7 = 0xfffffffffffffffe;
  uVar6 = 0;
  FUN_180090320(local_108);
  FUN_180037640(local_f8,"Subscribe detail: ");
  iVar1 = *param_2;
  puVar3 = local_f8;
  if (iVar1 == 1) {
    puVar3 = (undefined1 *)FUN_180037640(puVar3,"constant, value=",0,param_4,uVar6,uVar7);
    pcVar5 = (char *)(param_2 + 1);
  }
  else if (iVar1 == 2) {
    pcVar5 = "global value, refer to trigger string";
  }
  else if (iVar1 == 3) {
    FUN_180037640(puVar3,"variable value: ",0,param_4,uVar6,uVar7);
    pbVar2 = (basic_ostream<char,std::char_traits<char>_> *)FUN_180037640(local_f8,"module id=");
    pbVar4 = std::basic_ostream<char,std::char_traits<char>_>::operator<<(pbVar2,param_2[0x33]);
    uVar7 = FUN_180037640(pbVar4,", var name=");
    uVar7 = FUN_180037640(uVar7,param_2 + 0x34);
    FUN_180037640(uVar7,&DAT_180229030);
    FUN_180037640(local_f8,"variable index: ");
    iVar1 = param_2[1];
    if (iVar1 == 1) {
      pcVar5 = &DAT_18022555c;
      puVar3 = local_f8;
    }
    else {
      if (iVar1 == 2) {
        pbVar2 = (basic_ostream<char,std::char_traits<char>_> *)
                 FUN_180037640(local_f8,"constant, value=");
        pbVar4 = std::basic_ostream<char,std::char_traits<char>_>::operator<<(pbVar2,param_2[2]);
        goto LAB_180107673;
      }
      puVar3 = local_f8;
      if (iVar1 == 3) {
        pbVar2 = (basic_ostream<char,std::char_traits<char>_> *)
                 FUN_180037640(puVar3,"variable, moduleid=");
        pbVar4 = std::basic_ostream<char,std::char_traits<char>_>::operator<<(pbVar2,param_2[2]);
        puVar3 = (undefined1 *)FUN_180037640(pbVar4,", var name=");
        pcVar5 = (char *)(param_2 + 3);
      }
      else {
        pcVar5 = "invalid index";
      }
    }
  }
  else {
    pcVar5 = "invalid param";
  }
  pbVar4 = (basic_ostream<char,struct_std::char_traits<char>_> *)FUN_180037640(puVar3,pcVar5);
LAB_180107673:
  FUN_180037640(pbVar4,&DAT_180229030);
  FUN_180037640(local_f8,&DAT_180229030);
  FUN_1800903d0(local_108,param_1);
  *(undefined ***)((longlong)local_108 + (longlong)*(int *)(local_108[0] + 4)) =
       std::basic_stringstream<char,std::char_traits<char>,std::allocator<char>_>::vftable;
  *(int *)(local_f0 + (longlong)*(int *)(local_108[0] + 4) + -0x1c) =
       *(int *)(local_108[0] + 4) + -0x98;
  FUN_180090400(local_f0);
  std::basic_iostream<char,std::char_traits<char>_>::~basic_iostream<char,std::char_traits<char>_>
            (local_e8);
  std::basic_ios<char,std::char_traits<char>_>::~basic_ios<char,std::char_traits<char>_>(local_70);
  return param_1;
}

