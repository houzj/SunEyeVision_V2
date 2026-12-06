
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_180107a70(undefined8 param_1,int *param_2)

{
  int iVar1;
  undefined8 uVar2;
  undefined1 *puVar3;
  basic_ostream<char,std::char_traits<char>_> *pbVar4;
  basic_ostream<char,struct_std::char_traits<char>_> *pbVar5;
  char *pcVar6;
  longlong lVar7;
  int *piVar8;
  int iVar9;
  undefined1 auStack_1f8 [32];
  undefined4 local_1d8;
  undefined8 local_1d0;
  longlong local_1c8 [2];
  undefined1 local_1b8 [8];
  undefined **local_1b0;
  basic_iostream<char,std::char_traits<char>_> local_1a8 [16];
  undefined8 *local_198;
  undefined8 *local_190;
  undefined8 *local_170;
  undefined4 *local_158;
  undefined8 local_148;
  uint local_140;
  basic_ios<char,std::char_traits<char>_> local_130 [104];
  undefined1 local_c8;
  undefined7 uStack_c7;
  undefined8 local_b8;
  ulonglong local_b0;
  undefined1 local_a8;
  undefined7 uStack_a7;
  undefined8 local_98;
  ulonglong local_90;
  undefined1 local_88;
  undefined7 uStack_87;
  undefined8 local_78;
  ulonglong local_70;
  char local_68 [32];
  ulonglong local_48;
  
  local_1d0 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_1f8;
  iVar9 = 0;
  local_1d8 = 0;
  FUN_180090320(local_1c8);
  uVar2 = FUN_180037640(local_1b8,"Procedure running policy -->");
  FUN_180037640(uVar2,&DAT_180229030);
  iVar1 = *param_2;
  if (iVar1 == 1) {
    pcVar6 = "high speed";
  }
  else {
    if (iVar1 == 2) {
      uVar2 = FUN_180037640(local_1b8,"custom, detail:");
      FUN_180037640(uVar2,&DAT_180229030);
      local_68[0] = '\0';
      local_68[1] = '\0';
      local_68[2] = '\0';
      local_68[3] = '\0';
      local_68[4] = '\0';
      local_68[5] = '\0';
      local_68[6] = '\0';
      local_68[7] = '\0';
      local_68[8] = '\0';
      local_68[9] = '\0';
      local_68[10] = '\0';
      local_68[0xb] = '\0';
      local_68[0xc] = '\0';
      local_68[0xd] = '\0';
      local_68[0xe] = '\0';
      local_68[0xf] = '\0';
      local_68[0x10] = '\0';
      local_68[0x11] = '\0';
      local_68[0x12] = '\0';
      local_68[0x13] = '\0';
      local_68[0x14] = '\0';
      local_68[0x15] = '\0';
      local_68[0x16] = '\0';
      local_68[0x17] = '\0';
      local_68[0x18] = '\0';
      local_68[0x19] = '\0';
      local_68[0x1a] = '\0';
      local_68[0x1b] = '\0';
      local_68[0x1c] = '\0';
      local_68[0x1d] = '\0';
      local_68[0x1e] = '\0';
      local_68[0x1f] = 0;
      if (0 < param_2[1]) {
        piVar8 = param_2 + 4;
        do {
          lVar7 = 0;
          local_b0 = 0xf;
          local_b8 = 0;
          local_c8 = 0;
          FUN_180006300(&local_c8,&DAT_18021cf35);
          do {
            if (*(char *)((longlong)piVar8 + lVar7) != '\0') {
              sprintf_s(local_68,0x20,"%d");
              uVar2 = FUN_180108270(&local_88,&local_c8,local_68);
              puVar3 = (undefined1 *)FUN_18001f730(&local_a8,uVar2);
              if (&local_c8 != puVar3) {
                if (0xf < local_b0) {
                  operator_delete((void *)CONCAT71(uStack_c7,local_c8));
                }
                local_b0 = 0xf;
                local_b8 = 0;
                local_c8 = 0;
                FUN_18001f540(&local_c8,puVar3);
              }
              if (0xf < local_90) {
                operator_delete((void *)CONCAT71(uStack_a7,local_a8));
              }
              local_90 = 0xf;
              local_98 = 0;
              local_a8 = 0;
              if (0xf < local_70) {
                operator_delete((void *)CONCAT71(uStack_87,local_88));
              }
              local_70 = 0xf;
              local_78 = 0;
              local_88 = 0;
            }
            lVar7 = lVar7 + 1;
          } while (lVar7 < 0x400);
          pbVar4 = (basic_ostream<char,std::char_traits<char>_> *)
                   FUN_180037640(local_1b8,&DAT_18022ed60);
          pbVar5 = std::basic_ostream<char,std::char_traits<char>_>::operator<<(pbVar4,iVar9);
          pbVar4 = (basic_ostream<char,std::char_traits<char>_> *)
                   FUN_180037640(pbVar5,"]: procedure id=");
          pbVar5 = std::basic_ostream<char,std::char_traits<char>_>::operator<<(pbVar4,piVar8[-2]);
          pbVar4 = (basic_ostream<char,std::char_traits<char>_> *)
                   FUN_180037640(pbVar5,", thread number=");
          pbVar5 = std::basic_ostream<char,std::char_traits<char>_>::operator<<(pbVar4,piVar8[-1]);
          uVar2 = FUN_180037640(pbVar5,", cpu affinity=");
          uVar2 = FUN_180091aa0(uVar2,&local_c8);
          FUN_180037640(uVar2,&DAT_180229030);
          if (0xf < local_b0) {
            operator_delete((void *)CONCAT71(uStack_c7,local_c8));
          }
          iVar9 = iVar9 + 1;
          piVar8 = piVar8 + 0x11a;
        } while (iVar9 < param_2[1]);
      }
      goto LAB_180107d63;
    }
    if (iVar1 == 3) {
      pcVar6 = "ensure time stability";
    }
    else {
      pcVar6 = "invalid policy parameters";
    }
  }
  uVar2 = FUN_180037640(local_1b8,pcVar6);
  FUN_180037640(uVar2,&DAT_180229030);
LAB_180107d63:
  FUN_1800903d0(local_1c8,param_1);
  *(undefined ***)((longlong)local_1c8 + (longlong)*(int *)(local_1c8[0] + 4)) =
       std::basic_stringstream<char,std::char_traits<char>,std::allocator<char>_>::vftable;
  *(int *)((longlong)local_1c8 + (longlong)*(int *)(local_1c8[0] + 4) + -4) =
       *(int *)(local_1c8[0] + 4) + -0x98;
  local_1b0 = std::basic_stringbuf<char,std::char_traits<char>,std::allocator<char>_>::vftable;
  if ((local_140 & 1) != 0) {
    operator_delete((void *)*local_198);
  }
  std::basic_streambuf<char,std::char_traits<char>_>::setg
            ((basic_streambuf<char,std::char_traits<char>_> *)&local_1b0,(char *)0x0,(char *)0x0,
             (char *)0x0);
  *local_190 = 0;
  *local_170 = 0;
  *local_158 = 0;
  local_148 = 0;
  local_140 = local_140 & 0xfffffffe;
  std::basic_streambuf<char,std::char_traits<char>_>::~basic_streambuf<char,std::char_traits<char>_>
            ((basic_streambuf<char,std::char_traits<char>_> *)&local_1b0);
  std::basic_iostream<char,std::char_traits<char>_>::~basic_iostream<char,std::char_traits<char>_>
            (local_1a8);
  std::basic_ios<char,std::char_traits<char>_>::~basic_ios<char,std::char_traits<char>_>(local_130);
  return param_1;
}

