
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined1 FUN_1801cf320(longlong param_1,longlong *param_2)

{
  bool bVar1;
  ulonglong uVar2;
  char cVar3;
  uint uVar4;
  int iVar5;
  int iVar6;
  longlong *plVar7;
  longlong *plVar8;
  undefined8 uVar9;
  longlong lVar10;
  undefined8 *puVar11;
  undefined8 *puVar12;
  undefined1 *_Buf2;
  undefined1 *puVar13;
  undefined1 uVar14;
  longlong lVar15;
  bool bVar16;
  ulonglong _Size;
  ulonglong uVar17;
  ulonglong uVar18;
  undefined1 auStack_198 [32];
  undefined1 local_178 [4];
  uint local_174;
  undefined4 local_170 [2];
  longlong local_168;
  undefined4 local_160;
  undefined4 local_15c;
  undefined8 local_158;
  undefined8 local_150;
  undefined8 local_148;
  undefined1 local_140;
  undefined7 uStack_13f;
  ulonglong local_130;
  ulonglong local_128;
  undefined1 local_120;
  undefined7 uStack_11f;
  ulonglong local_110;
  ulonglong local_108;
  undefined1 local_100;
  undefined7 uStack_ff;
  undefined8 local_f0;
  ulonglong local_e8;
  undefined1 local_e0;
  undefined7 uStack_df;
  longlong local_d0;
  ulonglong local_c8;
  undefined1 local_c0 [16];
  undefined8 local_b0;
  undefined8 local_a8;
  void *local_a0 [3];
  ulonglong local_88;
  undefined1 local_68;
  undefined7 uStack_67;
  undefined8 local_58;
  ulonglong local_50;
  ulonglong local_48;
  
  local_148 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_198;
  bVar16 = false;
  local_174 = 0;
  plVar7 = (longlong *)(**(code **)(*param_2 + 0xa8))(param_2);
  plVar8 = (longlong *)(**(code **)(*param_2 + 0xb0))(param_2,&local_68);
  local_168 = *plVar8;
  local_a8 = 0xf;
  local_b0 = 0;
  local_c0[0] = 0;
  local_160 = *(undefined4 *)(param_1 + 0x50);
  local_15c = *(undefined4 *)(param_1 + 0x54);
  cVar3 = FUN_1801e3660(param_2,&local_150,&local_158);
  if (cVar3 == '\0') {
LAB_1801cf46e:
    bVar1 = false;
  }
  else {
    local_128 = 0xf;
    local_130 = 0;
    local_140 = 0;
    FUN_180006300(&local_140,&DAT_18022ed60,1);
    uVar2 = local_130;
    bVar16 = true;
    local_174 = 1;
    puVar11 = (undefined8 *)(param_1 + 0x30);
    puVar13 = &local_140;
    if (0xf < local_128) {
      puVar13 = (undefined1 *)CONCAT71(uStack_13f,local_140);
    }
    uVar18 = *(ulonglong *)(param_1 + 0x40);
    if (0xf < *(ulonglong *)(param_1 + 0x48)) {
      puVar11 = (undefined8 *)*puVar11;
    }
    uVar17 = local_130;
    if (uVar18 < local_130) {
      uVar17 = uVar18;
    }
    uVar4 = 0;
    if (uVar17 != 0) {
      uVar4 = memcmp(puVar11,puVar13,uVar17);
    }
    if (uVar4 == 0) {
      if (uVar18 < uVar2) {
        uVar4 = 0xffffffff;
      }
      else {
        uVar4 = (uint)(uVar18 != uVar2);
      }
    }
    if (uVar4 != 0) goto LAB_1801cf46e;
    FUN_1801d8080(param_1 + 0x28);
    bVar1 = true;
  }
  if ((bVar16) && (0xf < local_128)) {
    operator_delete((void *)CONCAT71(uStack_13f,local_140));
  }
  iVar5 = 0;
  if (!bVar1) {
    local_108 = 0xf;
    local_110 = 0;
    local_120 = 0;
    FUN_180006300(&local_120,&DAT_18022ed60,1);
    uVar2 = local_110;
    puVar11 = (undefined8 *)(param_1 + 0x30);
    puVar13 = &local_120;
    if (0xf < local_108) {
      puVar13 = (undefined1 *)CONCAT71(uStack_11f,local_120);
    }
    uVar18 = *(ulonglong *)(param_1 + 0x40);
    puVar12 = puVar11;
    if (0xf < *(ulonglong *)(param_1 + 0x48)) {
      puVar12 = (undefined8 *)*puVar11;
    }
    uVar17 = local_110;
    if (uVar18 < local_110) {
      uVar17 = uVar18;
    }
    if (uVar17 == 0) {
      uVar4 = 0;
    }
    else {
      uVar4 = memcmp(puVar12,puVar13,uVar17);
    }
    if (uVar4 == 0) {
      if (uVar18 < uVar2) {
        uVar4 = 0xffffffff;
      }
      else {
        uVar4 = (uint)(uVar18 != uVar2);
      }
    }
    if (uVar4 == 0) {
      FUN_1801d8080(param_1 + 0x28);
    }
    if (0xf < local_108) {
      operator_delete((void *)CONCAT71(uStack_11f,local_120));
    }
    if (uVar4 == 0) {
      cVar3 = FUN_1801d1130();
      if (cVar3 != '\0') {
        local_e8 = 0xf;
        local_f0 = 0;
        local_100 = 0;
        FUN_180006300(&local_100,&DAT_18020cb94,1);
        cVar3 = FUN_1801ce6e0(param_1,&local_100);
        if (0xf < local_e8) {
          operator_delete((void *)CONCAT71(uStack_ff,local_100));
        }
        if (cVar3 != '\0') {
          plVar8 = *(longlong **)(param_1 + 8);
          if (plVar8 == (longlong *)0x0) {
            lVar10 = (**(code **)(*plVar7 + 0x260))(plVar7,local_c0);
          }
          else {
            lVar10 = (**(code **)(*plVar8 + 8))(plVar8,param_2,local_c0);
          }
          if (lVar10 == 0) {
            if (*(char *)(param_1 + 0xf5) == '\0') {
              uVar9 = FUN_18016e4c0(&local_e0,"Extension \"",local_c0);
              uVar9 = FUN_18001f730(&local_140,uVar9,
                                    "\" is not defined or is not an extension of \"");
              uVar9 = FUN_18016e480(&local_120,uVar9,*(undefined8 *)(local_168 + 8));
              uVar9 = FUN_18001f730(&local_100,uVar9,&DAT_18020ce60);
              FUN_1801d4640(param_1,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0x54),
                            uVar9);
              if (0xf < local_e8) {
                operator_delete((void *)CONCAT71(uStack_ff,local_100));
              }
              local_e8 = 0xf;
              local_f0 = 0;
              local_100 = 0;
              if (0xf < local_108) {
                operator_delete((void *)CONCAT71(uStack_11f,local_120));
              }
              local_108 = 0xf;
              local_110 = 0;
              local_120 = 0;
              if (0xf < local_128) {
                operator_delete((void *)CONCAT71(uStack_13f,local_140));
              }
              goto LAB_1801cf90a;
            }
            uVar9 = FUN_18016e4c0(&local_e0,"Extension \"",local_c0);
            uVar9 = FUN_18001f730(&local_140,uVar9,"\" is not defined or is not an extension of \"")
            ;
            uVar9 = FUN_18016e480(&local_120,uVar9,*(undefined8 *)(local_168 + 8));
            uVar9 = FUN_18001f730(&local_100,uVar9,&DAT_18020ce60);
            FUN_1801d47d0(param_1,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0x54),
                          uVar9);
            if (0xf < local_e8) {
              operator_delete((void *)CONCAT71(uStack_ff,local_100));
            }
            local_e8 = 0xf;
            local_f0 = 0;
            local_100 = 0;
            if (0xf < local_108) {
              operator_delete((void *)CONCAT71(uStack_11f,local_120));
            }
            local_108 = 0xf;
            local_110 = 0;
            local_120 = 0;
            if (0xf < local_128) {
              operator_delete((void *)CONCAT71(uStack_13f,local_140));
            }
            goto LAB_1801cfd19;
          }
          goto LAB_1801cfeeb;
        }
      }
      goto LAB_1801d03d3;
    }
    cVar3 = FUN_1801d1350(param_1,local_c0);
    if (cVar3 == '\0') goto LAB_1801d03d3;
    if ((*(char *)(param_1 + 0xf7) == '\0') ||
       (cVar3 = FUN_1801b07f0(local_c0,local_170), lVar15 = local_168, cVar3 == '\0')) {
      lVar15 = local_168;
      lVar10 = FUN_1801837b0(local_168,local_c0);
      if (lVar10 == 0) {
        local_c8 = 0xf;
        local_e0 = 0;
        local_d0 = lVar10;
        FUN_180006470(&local_e0,local_c0,0,0xffffffffffffffff);
        FUN_180187670(&local_e0);
        lVar10 = FUN_1801837b0(lVar15,&local_e0);
        if ((lVar10 != 0) && (*(int *)(lVar10 + 0x3c) != 10)) {
          lVar10 = 0;
        }
        if (0xf < local_c8) {
          operator_delete((void *)CONCAT71(uStack_df,local_e0));
        }
        local_c8 = 0xf;
        local_d0 = 0;
        local_e0 = 0;
        if (lVar10 != 0) goto LAB_1801cfadb;
      }
      else {
LAB_1801cfadb:
        if ((*(int *)(lVar10 + 0x3c) != 10) ||
           (iVar6 = FUN_180020a60(**(undefined8 **)(lVar10 + 0x68),local_c0), iVar6 == 0))
        goto LAB_1801cfeeb;
        lVar10 = 0;
      }
      if (*(char *)(param_1 + 0xf4) != '\0') {
        local_128 = 0xf;
        local_130 = 0;
        local_140 = 0;
        FUN_180006470(&local_140,local_c0,0,0xffffffffffffffff);
        FUN_180187670(&local_140);
        lVar10 = FUN_180183750(lVar15,&local_140);
        if (0xf < local_128) {
          operator_delete((void *)CONCAT71(uStack_13f,local_140));
        }
        local_128 = 0xf;
        local_130 = 0;
        local_140 = 0;
      }
    }
    else {
      lVar10 = FUN_180183710(local_168,local_170[0]);
      if (lVar10 == 0) {
        lVar10 = FUN_180183840(lVar15,local_170[0]);
      }
      else {
        lVar10 = (**(code **)(*plVar7 + 0x268))(plVar7);
      }
    }
    if (lVar10 == 0) {
      if (*(char *)(param_1 + 0xf5) == '\0') {
        uVar9 = FUN_18016e4c0(&local_e0,"Message type \"",*(undefined8 *)(lVar15 + 8));
        uVar9 = FUN_18001f730(&local_140,uVar9,"\" has no field named \"");
        uVar9 = FUN_18016e480(&local_120,uVar9,local_c0);
        uVar9 = FUN_18001f730(&local_100,uVar9,&DAT_18020ce60);
        FUN_1801d4640(param_1,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0x54),uVar9)
        ;
        if (0xf < local_e8) {
          operator_delete((void *)CONCAT71(uStack_ff,local_100));
        }
        local_e8 = 0xf;
        local_f0 = 0;
        local_100 = 0;
        if (0xf < local_108) {
          operator_delete((void *)CONCAT71(uStack_11f,local_120));
        }
        local_108 = 0xf;
        local_110 = 0;
        local_120 = 0;
        if (0xf < local_128) {
          operator_delete((void *)CONCAT71(uStack_13f,local_140));
        }
LAB_1801cf90a:
        local_128 = 0xf;
        local_130 = 0;
        local_140 = 0;
        if (local_c8 < 0x10) goto LAB_1801d03d3;
        local_a0[0] = (void *)CONCAT71(uStack_df,local_e0);
        goto LAB_1801cf919;
      }
      uVar9 = FUN_18016e4c0(&local_e0,"Message type \"",*(undefined8 *)(lVar15 + 8));
      uVar9 = FUN_18001f730(&local_140,uVar9,"\" has no field named \"");
      uVar9 = FUN_18016e480(&local_120,uVar9,local_c0);
      uVar9 = FUN_18001f730(&local_100,uVar9,&DAT_18020ce60);
      FUN_1801d47d0(param_1,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0x54),uVar9);
      if (0xf < local_e8) {
        operator_delete((void *)CONCAT71(uStack_ff,local_100));
      }
      local_e8 = 0xf;
      local_f0 = 0;
      local_100 = 0;
      if (0xf < local_108) {
        operator_delete((void *)CONCAT71(uStack_11f,local_120));
      }
      local_108 = 0xf;
      local_110 = 0;
      local_120 = 0;
      if (0xf < local_128) {
        operator_delete((void *)CONCAT71(uStack_13f,local_140));
      }
LAB_1801cfd19:
      local_128 = 0xf;
      local_130 = 0;
      local_140 = 0;
      if (0xf < local_c8) {
        operator_delete((void *)CONCAT71(uStack_df,local_e0));
      }
      if (*(char *)(param_1 + 0xf5) == '\0') {
        local_178[0] = 0;
        uVar9 = FUN_180193b80(local_a0,3,
                              "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\text_format.cc"
                              ,0x1da);
        local_174 = 2;
        iVar5 = 2;
        uVar9 = FUN_180193d70(uVar9,"CHECK failed: allow_unknown_field_: ");
        FUN_180193ca0(local_178,uVar9);
      }
      if (iVar5 != 0) {
        FUN_180193c40(local_a0);
      }
      local_e8 = 0xf;
      local_f0 = 0;
      local_100 = 0;
      FUN_180006300(&local_100,&DAT_180230714,1);
      uVar4 = 4;
      local_174 = uVar4;
      iVar5 = FUN_180020a60(puVar11,&local_100);
      if (iVar5 == 0) {
        FUN_1801d8080(param_1 + 0x28);
        local_128 = 0xf;
        local_130 = 0;
        local_140 = 0;
        FUN_180006300(&local_140,&DAT_180217868,1);
        uVar4 = 0xc;
        local_174 = uVar4;
        iVar5 = FUN_180020a60(puVar11,&local_140);
        if (iVar5 == 0) goto LAB_1801cfe56;
        local_108 = 0xf;
        local_110 = 0;
        local_120 = 0;
        FUN_180006300(&local_120,&DAT_18022fb78,1);
        uVar4 = 0x1c;
        iVar5 = FUN_180020a60(puVar11,&local_120);
        if (iVar5 == 0) goto LAB_1801cfe56;
        bVar16 = true;
      }
      else {
LAB_1801cfe56:
        bVar16 = false;
      }
      if ((uVar4 & 0x10) != 0) {
        uVar4 = uVar4 & 0xffffffef;
        if (0xf < local_108) {
          operator_delete((void *)CONCAT71(uStack_11f,local_120));
        }
        local_108 = 0xf;
        local_110 = 0;
        local_120 = 0;
      }
      if ((uVar4 & 8) != 0) {
        uVar4 = uVar4 & 0xfffffff7;
        if (0xf < local_128) {
          operator_delete((void *)CONCAT71(uStack_13f,local_140));
        }
        local_128 = 0xf;
        local_130 = 0;
        local_140 = 0;
      }
      if (((uVar4 & 4) != 0) && (0xf < local_e8)) {
        operator_delete((void *)CONCAT71(uStack_ff,local_100));
      }
      if (bVar16) {
        uVar14 = FUN_1801d50f0();
      }
      else {
        uVar14 = FUN_1801d4ea0(param_1);
      }
      goto LAB_1801d03d5;
    }
LAB_1801cfeeb:
    if (*(int *)(param_1 + 0xf0) == 1) {
      if ((*(int *)(lVar10 + 0x40) == 3) ||
         (cVar3 = (**(code **)(*plVar7 + 0x20))(plVar7,param_2,lVar10), cVar3 == '\0')) {
        puVar12 = *(undefined8 **)(lVar10 + 0x58);
        if ((puVar12 == (undefined8 *)0x0) ||
           (cVar3 = (**(code **)(*plVar7 + 0x38))(plVar7,param_2,puVar12), cVar3 == '\0'))
        goto LAB_1801d0101;
        puVar11 = (undefined8 *)(**(code **)(*plVar7 + 0x48))(plVar7,param_2,puVar12);
        uVar9 = FUN_18016e4c0(local_a0,"Field \"",local_c0);
        uVar9 = FUN_18001f730(&local_68,uVar9,"\" is specified along with field \"");
        uVar9 = FUN_18016e480(&local_e0,uVar9,*puVar11);
        uVar9 = FUN_18001f730(&local_140,uVar9,"\", another member of oneof \"");
        uVar9 = FUN_18016e480(&local_120,uVar9,*puVar12);
        uVar9 = FUN_18001f730(&local_100,uVar9,&DAT_18020ce60);
        FUN_1801d4640(param_1,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0x54),uVar9)
        ;
        if (0xf < local_e8) {
          operator_delete((void *)CONCAT71(uStack_ff,local_100));
        }
        local_e8 = 0xf;
        local_f0 = 0;
        local_100 = 0;
        if (0xf < local_108) {
          operator_delete((void *)CONCAT71(uStack_11f,local_120));
        }
        local_108 = 0xf;
        local_110 = 0;
        local_120 = 0;
        if (0xf < local_128) {
          operator_delete((void *)CONCAT71(uStack_13f,local_140));
        }
        local_128 = 0xf;
        local_130 = 0;
        local_140 = 0;
        if (0xf < local_c8) {
          operator_delete((void *)CONCAT71(uStack_df,local_e0));
        }
        local_c8 = 0xf;
        local_d0 = 0;
        local_e0 = 0;
        if (0xf < local_50) {
          operator_delete((void *)CONCAT71(uStack_67,local_68));
        }
        local_50 = 0xf;
        local_58 = 0;
        local_68 = 0;
        if (0xf < local_88) goto LAB_1801cf919;
      }
      else {
        uVar9 = FUN_18016e4c0(&local_120,"Non-repeated field \"",local_c0);
        uVar9 = FUN_18001f730(&local_100,uVar9,"\" is specified multiple times.");
        FUN_1801d4640(param_1,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0x54),uVar9)
        ;
        if (0xf < local_e8) {
          operator_delete((void *)CONCAT71(uStack_ff,local_100));
        }
        local_e8 = 0xf;
        local_f0 = 0;
        local_100 = 0;
        if (0xf < local_108) {
          local_a0[0] = (void *)CONCAT71(uStack_11f,local_120);
LAB_1801cf919:
          operator_delete(local_a0[0]);
        }
      }
    }
    else {
LAB_1801d0101:
      if (*(int *)(&DAT_18020a030 + (longlong)*(int *)(lVar10 + 0x3c) * 4) == 10) {
        local_108 = 0xf;
        local_110 = 0;
        local_120 = 0;
        FUN_180006300(&local_120,&DAT_180230714,1);
        iVar6 = FUN_180020a60(puVar11,&local_120);
        if (iVar6 == 0) {
          FUN_1801d8080(param_1 + 0x28);
        }
        if (0xf < local_108) {
          lVar15 = local_108 + 1;
          uVar9 = FUN_180006690(&local_120,local_178);
          FUN_180006890(uVar9,CONCAT71(uStack_11f,local_120),lVar15);
        }
        local_108 = 0xf;
        FUN_1800065a0(&local_120,0);
      }
      else {
        FUN_180006280(local_a0,&DAT_180230714);
        cVar3 = FUN_1801ce6e0(param_1,local_a0);
        FUN_1800062c0(local_a0);
        if (cVar3 == '\0') goto LAB_1801d03d3;
      }
      cVar3 = FUN_18016e100(lVar10);
      if (cVar3 == '\0') {
LAB_1801d01f9:
        bVar16 = false;
      }
      else {
        FUN_180006280(local_a0,&DAT_18022ed60);
        local_174 = 0x20;
        iVar5 = 0x20;
        cVar3 = FUN_1801d57e0(param_1,local_a0);
        if (cVar3 == '\0') goto LAB_1801d01f9;
        bVar16 = true;
      }
      if (iVar5 != 0) {
        FUN_1800062c0(local_a0);
      }
      if (bVar16) {
        do {
          iVar5 = FUN_18016dcd0(lVar10);
          if (iVar5 == 10) {
            cVar3 = FUN_1801d0410();
          }
          else {
            cVar3 = FUN_1801d0560(param_1,param_2,plVar7,lVar10);
          }
          if (cVar3 == '\0') break;
          FUN_180006280(local_a0,&DAT_18020cb94);
          cVar3 = FUN_1801d57e0(param_1,local_a0);
          FUN_1800062c0(local_a0);
          if (cVar3 != '\0') goto LAB_1801d02d9;
          FUN_180006280(local_a0,&DAT_18022549c);
          cVar3 = FUN_1801ce6e0(param_1,local_a0);
          FUN_1800062c0(local_a0);
        } while (cVar3 != '\0');
      }
      else {
        iVar5 = FUN_18016dcd0(lVar10);
        if (iVar5 == 10) {
          cVar3 = FUN_1801d0410();
        }
        else {
          cVar3 = FUN_1801d0560(param_1,param_2,plVar7,lVar10);
        }
        if (cVar3 != '\0') {
LAB_1801d02d9:
          FUN_180006280(&local_100,&DAT_1802394dc);
          uVar4 = 0x40;
          local_174 = uVar4;
          cVar3 = FUN_1801d57e0(param_1,&local_100);
          if (cVar3 == '\0') {
            FUN_180006280(local_a0,&DAT_18022549c);
            uVar4 = 0xc0;
            local_174 = uVar4;
            FUN_1801d57e0(param_1,local_a0);
          }
          if ((char)uVar4 < '\0') {
            uVar4 = uVar4 & 0xffffff7f;
            FUN_1800062c0(local_a0);
          }
          if ((uVar4 & 0x40) != 0) {
            FUN_1800062c0(&local_100);
          }
          uVar9 = FUN_18016e110(lVar10);
          cVar3 = FUN_1801c7020(uVar9);
          if (cVar3 != '\0') {
            uVar9 = FUN_18016e4c0(&local_100,"text format contains deprecated field \"",local_c0);
            uVar9 = FUN_18001f730(local_a0,uVar9,&DAT_18020ca24);
            FUN_1801d47c0(param_1,uVar9);
            FUN_1800062c0(local_a0);
            FUN_1800062c0(&local_100);
          }
          lVar15 = *(longlong *)(param_1 + 0x10);
          if (lVar15 != 0) {
            puVar11 = (undefined8 *)FUN_1801cde50(&local_168,local_160,local_15c);
            FUN_1801d4610(lVar15,lVar10,*puVar11);
          }
          uVar14 = 1;
          goto LAB_1801d03d5;
        }
      }
    }
LAB_1801d03d3:
    uVar14 = 0;
    goto LAB_1801d03d5;
  }
  local_e8 = 0xf;
  local_f0 = 0;
  local_100 = 0;
  local_108 = 0xf;
  local_110 = 0;
  local_120 = 0;
  cVar3 = FUN_1801ce850(param_1,&local_100,&local_120);
  if (cVar3 == '\0') {
LAB_1801cf69c:
    uVar14 = 0;
  }
  else {
    local_128 = 0xf;
    local_130 = 0;
    local_140 = 0;
    FUN_180006300(&local_140,&DAT_18020cb94,1);
    cVar3 = FUN_1801ce6e0(param_1,&local_140);
    if (0xf < local_128) {
      operator_delete((void *)CONCAT71(uStack_13f,local_140));
    }
    if (cVar3 == '\0') goto LAB_1801cf69c;
    local_128 = 0xf;
    local_130 = 0;
    local_140 = 0;
    FUN_180006300(&local_140,&DAT_180230714,1);
    uVar18 = local_128;
    uVar2 = local_130;
    puVar11 = (undefined8 *)(param_1 + 0x30);
    puVar13 = (undefined1 *)CONCAT71(uStack_13f,local_140);
    _Buf2 = &local_140;
    if (0xf < local_128) {
      _Buf2 = puVar13;
    }
    uVar17 = *(ulonglong *)(param_1 + 0x40);
    if (0xf < *(ulonglong *)(param_1 + 0x48)) {
      puVar11 = (undefined8 *)*puVar11;
    }
    _Size = local_130;
    if (uVar17 < local_130) {
      _Size = uVar17;
    }
    if (_Size == 0) {
      uVar4 = 0;
    }
    else {
      uVar4 = memcmp(puVar11,_Buf2,_Size);
    }
    if (uVar4 == 0) {
      if (uVar17 < uVar2) {
        uVar4 = 0xffffffff;
      }
      else {
        uVar4 = (uint)(uVar17 != uVar2);
      }
    }
    if (uVar4 == 0) {
      FUN_1801d8080(param_1 + 0x28);
      puVar13 = (undefined1 *)CONCAT71(uStack_13f,local_140);
      uVar18 = local_128;
    }
    if (0xf < uVar18) {
      operator_delete(puVar13);
    }
    local_c8 = 0xf;
    local_d0 = 0;
    local_e0 = 0;
    plVar8 = (longlong *)(**(code **)(*param_2 + 0xb0))(param_2,&local_68);
    cVar3 = FUN_1801cecf0(param_1,&local_100,*(undefined8 *)(*(longlong *)(*plVar8 + 0x10) + 0x10),
                          &local_e0);
    if (cVar3 == '\0') {
      uVar14 = 0;
    }
    else {
      uVar9 = FUN_1801a2cd0(&local_140,&local_120,&local_100);
      (**(code **)(*plVar7 + 0x118))(plVar7,param_2,local_150,uVar9);
      if (0xf < local_128) {
        operator_delete((void *)CONCAT71(uStack_13f,local_140));
      }
      (**(code **)(*plVar7 + 0x118))(plVar7,param_2,local_158,&local_e0);
      uVar14 = 1;
    }
    if (0xf < local_c8) {
      operator_delete((void *)CONCAT71(uStack_df,local_e0));
    }
    local_c8 = 0xf;
    local_d0 = 0;
    local_e0 = 0;
  }
  if (0xf < local_108) {
    operator_delete((void *)CONCAT71(uStack_11f,local_120));
  }
  local_108 = 0xf;
  local_110 = 0;
  local_120 = 0;
  if (0xf < local_e8) {
    operator_delete((void *)CONCAT71(uStack_ff,local_100));
  }
LAB_1801d03d5:
  FUN_1800062c0(local_c0);
  return uVar14;
}

