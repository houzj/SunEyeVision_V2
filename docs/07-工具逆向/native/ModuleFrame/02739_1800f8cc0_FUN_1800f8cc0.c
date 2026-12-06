
undefined1 *
FUN_1800f8cc0(longlong param_1,undefined1 *param_2,undefined8 param_3,undefined8 param_4,int param_5
             )

{
  longlong lVar1;
  longlong lVar2;
  char cVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  longlong lVar8;
  int iVar9;
  basic_ostream<char,std::char_traits<char>_> *pbVar10;
  basic_ostream<char,struct_std::char_traits<char>_> *pbVar11;
  undefined8 uVar12;
  undefined8 local_140;
  longlong local_138 [2];
  undefined1 local_128 [8];
  undefined **local_120;
  basic_iostream<char,std::char_traits<char>_> local_118 [16];
  undefined8 *local_108;
  undefined8 *local_100;
  undefined8 *local_e0;
  undefined4 *local_c8;
  undefined8 local_b8;
  uint local_b0;
  basic_ios<char,std::char_traits<char>_> local_a0 [104];
  
  local_140 = 0xfffffffffffffffe;
  lVar1 = param_1 + 0xf0;
  iVar9 = _Mtx_lock(lVar1);
  if (iVar9 != 0) {
    std::_Throw_C_error(iVar9);
  }
  lVar2 = param_1 + 0xf8;
  iVar9 = _Mtx_lock(lVar2);
  if (iVar9 != 0) {
    std::_Throw_C_error(iVar9);
  }
  if ((*(longlong *)(param_1 + 0x98) == 0) && (*(longlong *)(param_1 + 0xa8) == 0)) {
    *(undefined8 *)(param_2 + 0x18) = 0xf;
    *(undefined8 *)(param_2 + 0x10) = 0;
    *param_2 = 0;
    FUN_180006300(param_2,&DAT_18021cf35,0);
    iVar9 = _Mtx_unlock(lVar2);
    if (iVar9 != 0) {
      std::_Throw_C_error(iVar9);
    }
    iVar9 = _Mtx_unlock(lVar1);
    if (iVar9 != 0) {
      std::_Throw_C_error(iVar9);
    }
  }
  else {
    FUN_180090320(local_138);
    pbVar10 = (basic_ostream<char,std::char_traits<char>_> *)FUN_180037640(local_128,&DAT_18022ed60)
    ;
    pbVar11 = std::basic_ostream<char,std::char_traits<char>_>::operator<<(pbVar10,param_5);
    uVar12 = FUN_180037640(pbVar11,&DAT_18022902c);
    uVar12 = FUN_180091aa0(uVar12,param_3);
    uVar12 = FUN_180037640(uVar12,&DAT_18022902c);
    uVar12 = FUN_180091aa0(uVar12,param_4);
    uVar12 = FUN_180037640(uVar12,&DAT_18022ed64);
    FUN_180037640(uVar12,&DAT_180229030);
    puVar4 = *(undefined8 **)(param_1 + 0x90);
    puVar5 = (undefined8 *)*puVar4;
    while (puVar5 != puVar4) {
      iVar9 = 0;
      puVar6 = (undefined8 *)puVar5[8];
      for (puVar7 = (undefined8 *)*puVar6; puVar7 != puVar6; puVar7 = (undefined8 *)*puVar7) {
        lVar8 = puVar7[2];
        uVar12 = FUN_180037640(local_128,"image[name=");
        uVar12 = FUN_180091aa0(uVar12,puVar5 + 4);
        pbVar10 = (basic_ostream<char,std::char_traits<char>_> *)FUN_180037640(uVar12,", index=");
        pbVar11 = std::basic_ostream<char,std::char_traits<char>_>::operator<<(pbVar10,iVar9);
        pbVar10 = (basic_ostream<char,std::char_traits<char>_> *)FUN_180037640(pbVar11,"] used ");
        pbVar11 = std::basic_ostream<char,std::char_traits<char>_>::operator<<
                            (pbVar10,*(__uint64 *)(lVar8 + 0x28));
        uVar12 = FUN_180037640(pbVar11," bytes");
        FUN_180037640(uVar12,&DAT_180229030);
        iVar9 = iVar9 + 1;
      }
      if (*(char *)((longlong)puVar5 + 0x19) == '\0') {
        puVar6 = (undefined8 *)puVar5[2];
        if (*(char *)((longlong)puVar6 + 0x19) == '\0') {
          cVar3 = *(char *)((longlong)*puVar6 + 0x19);
          puVar5 = puVar6;
          puVar6 = (undefined8 *)*puVar6;
          while (cVar3 == '\0') {
            cVar3 = *(char *)((longlong)*puVar6 + 0x19);
            puVar5 = puVar6;
            puVar6 = (undefined8 *)*puVar6;
          }
        }
        else {
          cVar3 = *(char *)((longlong)puVar5[1] + 0x19);
          puVar7 = (undefined8 *)puVar5[1];
          puVar6 = puVar5;
          while ((puVar5 = puVar7, cVar3 == '\0' && (puVar6 == (undefined8 *)puVar5[2]))) {
            cVar3 = *(char *)((longlong)puVar5[1] + 0x19);
            puVar7 = (undefined8 *)puVar5[1];
            puVar6 = puVar5;
          }
        }
      }
    }
    puVar4 = *(undefined8 **)(param_1 + 0xa0);
    puVar5 = (undefined8 *)*puVar4;
    while (puVar5 != puVar4) {
      iVar9 = 0;
      puVar6 = (undefined8 *)puVar5[8];
      for (puVar7 = (undefined8 *)*puVar6; puVar7 != puVar6; puVar7 = (undefined8 *)*puVar7) {
        lVar8 = puVar7[2];
        uVar12 = FUN_180037640(local_128,"pointset[name=");
        uVar12 = FUN_180091aa0(uVar12,puVar5 + 4);
        pbVar10 = (basic_ostream<char,std::char_traits<char>_> *)FUN_180037640(uVar12,", index=");
        pbVar11 = std::basic_ostream<char,std::char_traits<char>_>::operator<<(pbVar10,iVar9);
        pbVar10 = (basic_ostream<char,std::char_traits<char>_> *)FUN_180037640(pbVar11,"] used ");
        pbVar11 = std::basic_ostream<char,std::char_traits<char>_>::operator<<
                            (pbVar10,*(__uint64 *)(lVar8 + 0x28));
        uVar12 = FUN_180037640(pbVar11," bytes");
        FUN_180037640(uVar12,&DAT_180229030);
        iVar9 = iVar9 + 1;
      }
      if (*(char *)((longlong)puVar5 + 0x19) == '\0') {
        puVar6 = (undefined8 *)puVar5[2];
        if (*(char *)((longlong)puVar6 + 0x19) == '\0') {
          cVar3 = *(char *)((longlong)*puVar6 + 0x19);
          puVar5 = puVar6;
          puVar6 = (undefined8 *)*puVar6;
          while (cVar3 == '\0') {
            cVar3 = *(char *)((longlong)*puVar6 + 0x19);
            puVar5 = puVar6;
            puVar6 = (undefined8 *)*puVar6;
          }
        }
        else {
          cVar3 = *(char *)((longlong)puVar5[1] + 0x19);
          puVar7 = (undefined8 *)puVar5[1];
          puVar6 = puVar5;
          while ((puVar5 = puVar7, cVar3 == '\0' && (puVar6 == (undefined8 *)puVar5[2]))) {
            cVar3 = *(char *)((longlong)puVar5[1] + 0x19);
            puVar7 = (undefined8 *)puVar5[1];
            puVar6 = puVar5;
          }
        }
      }
    }
    FUN_1800903d0(local_138,param_2);
    *(undefined ***)((longlong)local_138 + (longlong)*(int *)(local_138[0] + 4)) =
         std::basic_stringstream<char,std::char_traits<char>,std::allocator<char>_>::vftable;
    *(int *)((longlong)local_138 + (longlong)*(int *)(local_138[0] + 4) + -4) =
         *(int *)(local_138[0] + 4) + -0x98;
    local_120 = std::basic_stringbuf<char,std::char_traits<char>,std::allocator<char>_>::vftable;
    if ((local_b0 & 1) != 0) {
      operator_delete((void *)*local_108);
    }
    std::basic_streambuf<char,std::char_traits<char>_>::setg
              ((basic_streambuf<char,std::char_traits<char>_> *)&local_120,(char *)0x0,(char *)0x0,
               (char *)0x0);
    *local_100 = 0;
    *local_e0 = 0;
    *local_c8 = 0;
    local_b8 = 0;
    local_b0 = local_b0 & 0xfffffffe;
    std::basic_streambuf<char,std::char_traits<char>_>::
    ~basic_streambuf<char,std::char_traits<char>_>
              ((basic_streambuf<char,std::char_traits<char>_> *)&local_120);
    std::basic_iostream<char,std::char_traits<char>_>::~basic_iostream<char,std::char_traits<char>_>
              (local_118);
    std::basic_ios<char,std::char_traits<char>_>::~basic_ios<char,std::char_traits<char>_>(local_a0)
    ;
    iVar9 = _Mtx_unlock(lVar2);
    if (iVar9 != 0) {
      std::_Throw_C_error(iVar9);
    }
    iVar9 = _Mtx_unlock(lVar1);
    if (iVar9 != 0) {
      std::_Throw_C_error(iVar9);
    }
  }
  return param_2;
}

