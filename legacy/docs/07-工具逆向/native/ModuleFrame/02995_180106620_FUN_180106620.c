
undefined8 FUN_180106620(undefined8 param_1,int *param_2)

{
  char cVar1;
  int iVar2;
  longlong *plVar3;
  longlong *plVar4;
  undefined8 uVar5;
  basic_ostream<char,std::char_traits<char>_> *pbVar6;
  basic_ostream<char,struct_std::char_traits<char>_> *pbVar7;
  longlong *plVar8;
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
  iVar2 = param_2[2];
  uVar5 = FUN_180037640(local_f8,"LoopNodeInfo Detail: ");
  uVar5 = FUN_180037640(uVar5,&DAT_180229030);
  pbVar6 = (basic_ostream<char,std::char_traits<char>_> *)FUN_180037640(uVar5,"parentId=");
  pbVar7 = std::basic_ostream<char,std::char_traits<char>_>::operator<<(pbVar6,*param_2);
  uVar5 = FUN_180037640(pbVar7,&DAT_18022902c);
  pbVar6 = (basic_ostream<char,std::char_traits<char>_> *)FUN_180037640(uVar5,"startIndex=");
  pbVar7 = std::basic_ostream<char,std::char_traits<char>_>::operator<<(pbVar6,param_2[1]);
  uVar5 = FUN_180037640(pbVar7,&DAT_18022902c);
  pbVar6 = (basic_ostream<char,std::char_traits<char>_> *)FUN_180037640(uVar5,"stopIndex=");
  pbVar7 = std::basic_ostream<char,std::char_traits<char>_>::operator<<(pbVar6,iVar2);
  uVar5 = FUN_180037640(pbVar7,&DAT_18022902c);
  pbVar6 = (basic_ostream<char,std::char_traits<char>_> *)FUN_180037640(uVar5,"interval=");
  pbVar7 = std::basic_ostream<char,std::char_traits<char>_>::operator<<(pbVar6,iVar2);
  FUN_180037640(pbVar7,&DAT_180229030);
  FUN_180037640(local_f8,"InnerHead: ");
  plVar8 = (longlong *)**(longlong **)(param_2 + 4);
  if (plVar8 != *(longlong **)(param_2 + 4)) {
    do {
      pbVar7 = std::basic_ostream<char,std::char_traits<char>_>::operator<<
                         (local_f8,*(int *)((longlong)plVar8 + 0x1c));
      FUN_180037640(pbVar7,&DAT_18022902c);
      if (*(char *)((longlong)plVar8 + 0x19) == '\0') {
        plVar3 = (longlong *)plVar8[2];
        if (*(char *)((longlong)plVar3 + 0x19) == '\0') {
          cVar1 = *(char *)(*plVar3 + 0x19);
          plVar8 = plVar3;
          plVar3 = (longlong *)*plVar3;
          while (cVar1 == '\0') {
            cVar1 = *(char *)(*plVar3 + 0x19);
            plVar8 = plVar3;
            plVar3 = (longlong *)*plVar3;
          }
        }
        else {
          cVar1 = *(char *)(plVar8[1] + 0x19);
          plVar4 = (longlong *)plVar8[1];
          plVar3 = plVar8;
          while ((plVar8 = plVar4, cVar1 == '\0' && (plVar3 == (longlong *)plVar8[2]))) {
            cVar1 = *(char *)(plVar8[1] + 0x19);
            plVar4 = (longlong *)plVar8[1];
            plVar3 = plVar8;
          }
        }
      }
    } while (plVar8 != *(longlong **)(param_2 + 4));
  }
  FUN_180037640(local_f8,&DAT_180229030);
  FUN_180037640(local_f8,"InnerTail: ");
  plVar8 = (longlong *)**(longlong **)(param_2 + 8);
  if (plVar8 != *(longlong **)(param_2 + 8)) {
    do {
      pbVar7 = std::basic_ostream<char,std::char_traits<char>_>::operator<<
                         (local_f8,*(int *)((longlong)plVar8 + 0x1c));
      FUN_180037640(pbVar7,&DAT_18022902c);
      if (*(char *)((longlong)plVar8 + 0x19) == '\0') {
        plVar3 = (longlong *)plVar8[2];
        if (*(char *)((longlong)plVar3 + 0x19) == '\0') {
          cVar1 = *(char *)(*plVar3 + 0x19);
          plVar8 = plVar3;
          plVar3 = (longlong *)*plVar3;
          while (cVar1 == '\0') {
            cVar1 = *(char *)(*plVar3 + 0x19);
            plVar8 = plVar3;
            plVar3 = (longlong *)*plVar3;
          }
        }
        else {
          cVar1 = *(char *)(plVar8[1] + 0x19);
          plVar4 = (longlong *)plVar8[1];
          plVar3 = plVar8;
          while ((plVar8 = plVar4, cVar1 == '\0' && (plVar3 == (longlong *)plVar8[2]))) {
            cVar1 = *(char *)(plVar8[1] + 0x19);
            plVar4 = (longlong *)plVar8[1];
            plVar3 = plVar8;
          }
        }
      }
    } while (plVar8 != *(longlong **)(param_2 + 8));
  }
  FUN_180037640(local_f8,&DAT_180229030);
  FUN_180037640(local_f8,"OuterHead: ");
  plVar8 = (longlong *)**(longlong **)(param_2 + 0xc);
  if (plVar8 != *(longlong **)(param_2 + 0xc)) {
    do {
      pbVar7 = std::basic_ostream<char,std::char_traits<char>_>::operator<<
                         (local_f8,*(int *)((longlong)plVar8 + 0x1c));
      FUN_180037640(pbVar7,&DAT_18022902c);
      if (*(char *)((longlong)plVar8 + 0x19) == '\0') {
        plVar3 = (longlong *)plVar8[2];
        if (*(char *)((longlong)plVar3 + 0x19) == '\0') {
          cVar1 = *(char *)(*plVar3 + 0x19);
          plVar8 = plVar3;
          plVar3 = (longlong *)*plVar3;
          while (cVar1 == '\0') {
            cVar1 = *(char *)(*plVar3 + 0x19);
            plVar8 = plVar3;
            plVar3 = (longlong *)*plVar3;
          }
        }
        else {
          cVar1 = *(char *)(plVar8[1] + 0x19);
          plVar4 = (longlong *)plVar8[1];
          plVar3 = plVar8;
          while ((plVar8 = plVar4, cVar1 == '\0' && (plVar3 == (longlong *)plVar8[2]))) {
            cVar1 = *(char *)(plVar8[1] + 0x19);
            plVar4 = (longlong *)plVar8[1];
            plVar3 = plVar8;
          }
        }
      }
    } while (plVar8 != *(longlong **)(param_2 + 0xc));
  }
  FUN_180037640(local_f8,&DAT_180229030);
  FUN_180037640(local_f8,"OuterTail: ");
  plVar8 = (longlong *)**(longlong **)(param_2 + 0x10);
  if (plVar8 != *(longlong **)(param_2 + 0x10)) {
    do {
      pbVar7 = std::basic_ostream<char,std::char_traits<char>_>::operator<<
                         (local_f8,*(int *)((longlong)plVar8 + 0x1c));
      FUN_180037640(pbVar7,&DAT_18022902c);
      if (*(char *)((longlong)plVar8 + 0x19) == '\0') {
        plVar3 = (longlong *)plVar8[2];
        if (*(char *)((longlong)plVar3 + 0x19) == '\0') {
          cVar1 = *(char *)(*plVar3 + 0x19);
          plVar8 = plVar3;
          plVar3 = (longlong *)*plVar3;
          while (cVar1 == '\0') {
            cVar1 = *(char *)(*plVar3 + 0x19);
            plVar8 = plVar3;
            plVar3 = (longlong *)*plVar3;
          }
        }
        else {
          cVar1 = *(char *)(plVar8[1] + 0x19);
          plVar4 = (longlong *)plVar8[1];
          plVar3 = plVar8;
          while ((plVar8 = plVar4, cVar1 == '\0' && (plVar3 == (longlong *)plVar8[2]))) {
            cVar1 = *(char *)(plVar8[1] + 0x19);
            plVar4 = (longlong *)plVar8[1];
            plVar3 = plVar8;
          }
        }
      }
    } while (plVar8 != *(longlong **)(param_2 + 0x10));
  }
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

