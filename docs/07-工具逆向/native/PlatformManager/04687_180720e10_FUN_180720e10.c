
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180720e10(longlong param_1,longlong *param_2)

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
  longlong *plVar13;
  undefined1 *puVar14;
  undefined1 *puVar15;
  longlong lVar16;
  bool bVar17;
  ulonglong uVar18;
  ulonglong uVar19;
  ulonglong uVar20;
  undefined1 auStack_198 [32];
  undefined1 auStack_178 [4];
  uint uStack_174;
  undefined4 auStack_170 [2];
  longlong lStack_168;
  undefined4 uStack_160;
  undefined4 uStack_15c;
  undefined8 uStack_158;
  undefined8 uStack_150;
  undefined8 uStack_148;
  undefined1 uStack_140;
  undefined7 uStack_13f;
  ulonglong uStack_130;
  ulonglong uStack_128;
  undefined1 uStack_120;
  undefined7 uStack_11f;
  ulonglong uStack_110;
  ulonglong uStack_108;
  undefined1 uStack_100;
  undefined7 uStack_ff;
  undefined8 uStack_f0;
  ulonglong uStack_e8;
  undefined1 uStack_e0;
  undefined7 uStack_df;
  longlong lStack_d0;
  ulonglong uStack_c8;
  undefined1 auStack_c0 [16];
  undefined8 uStack_b0;
  undefined8 uStack_a8;
  undefined8 auStack_a0 [3];
  ulonglong uStack_88;
  undefined1 uStack_68;
  undefined7 uStack_67;
  undefined8 uStack_58;
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  uStack_148 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_198;
  bVar17 = false;
  uStack_174 = 0;
  plVar7 = (longlong *)(**(code **)(*param_2 + 0xa8))(param_2);
  plVar8 = (longlong *)(**(code **)(*param_2 + 0xb0))(param_2,&uStack_68);
  lStack_168 = *plVar8;
  uStack_a8 = 0xf;
  uStack_b0 = 0;
  auStack_c0[0] = 0;
  uStack_160 = *(undefined4 *)(param_1 + 0x50);
  uStack_15c = *(undefined4 *)(param_1 + 0x54);
  cVar3 = FUN_1807358c0(param_2,&uStack_150,&uStack_158);
  if (cVar3 == '\0') {
code_r0x000180720f5e:
    bVar1 = false;
  }
  else {
    uStack_128 = 0xf;
    uStack_130 = 0;
    uStack_140 = 0;
    FUN_180577de0(&uStack_140,&UNK_1807699c8,1);
    uVar2 = uStack_130;
    bVar17 = true;
    uStack_174 = 1;
    plVar8 = (longlong *)(param_1 + 0x30);
    puVar15 = &uStack_140;
    if (0xf < uStack_128) {
      puVar15 = (undefined1 *)CONCAT71(uStack_13f,uStack_140);
    }
    uVar20 = *(ulonglong *)(param_1 + 0x40);
    if (0xf < *(ulonglong *)(param_1 + 0x48)) {
      plVar8 = (longlong *)*plVar8;
    }
    uVar19 = uStack_130;
    if (uVar20 < uStack_130) {
      uVar19 = uVar20;
    }
    uVar4 = 0;
    if (uVar19 != 0) {
      uVar4 = func_0x00018074660a(plVar8,puVar15);
    }
    if (uVar4 == 0) {
      if (uVar20 < uVar2) {
        uVar4 = 0xffffffff;
      }
      else {
        uVar4 = (uint)(uVar20 != uVar2);
      }
    }
    if (uVar4 != 0) goto code_r0x000180720f5e;
    FUN_180729cb0(param_1 + 0x28);
    bVar1 = true;
  }
  if ((bVar17) && (0xf < uStack_128)) {
    func_0x000180745cac(CONCAT71(uStack_13f,uStack_140));
  }
  iVar5 = 0;
  if (bVar1) {
    uStack_e8 = 0xf;
    uStack_f0 = 0;
    uStack_100 = 0;
    uStack_108 = 0xf;
    uStack_110 = 0;
    uStack_120 = 0;
    cVar3 = FUN_180720340(param_1,&uStack_100,&uStack_120);
    if (cVar3 != '\0') {
      uStack_128 = 0xf;
      uStack_130 = 0;
      uStack_140 = 0;
      FUN_180577de0(&uStack_140,&UNK_180765904,1);
      cVar3 = FUN_1807201d0(param_1,&uStack_140);
      if (0xf < uStack_128) {
        func_0x000180745cac(CONCAT71(uStack_13f,uStack_140));
      }
      if (cVar3 != '\0') {
        uStack_128 = 0xf;
        uStack_130 = 0;
        uStack_140 = 0;
        FUN_180577de0(&uStack_140,&UNK_1807ebe90,1);
        uVar20 = uStack_128;
        uVar2 = uStack_130;
        plVar8 = (longlong *)(param_1 + 0x30);
        puVar15 = (undefined1 *)CONCAT71(uStack_13f,uStack_140);
        puVar14 = &uStack_140;
        if (0xf < uStack_128) {
          puVar14 = puVar15;
        }
        uVar19 = *(ulonglong *)(param_1 + 0x40);
        if (0xf < *(ulonglong *)(param_1 + 0x48)) {
          plVar8 = (longlong *)*plVar8;
        }
        uVar18 = uStack_130;
        if (uVar19 < uStack_130) {
          uVar18 = uVar19;
        }
        if (uVar18 == 0) {
          uVar4 = 0;
        }
        else {
          uVar4 = func_0x00018074660a(plVar8,puVar14);
        }
        if (uVar4 == 0) {
          if (uVar19 < uVar2) {
            uVar4 = 0xffffffff;
          }
          else {
            uVar4 = (uint)(uVar19 != uVar2);
          }
        }
        if (uVar4 == 0) {
          FUN_180729cb0(param_1 + 0x28);
          puVar15 = (undefined1 *)CONCAT71(uStack_13f,uStack_140);
          uVar20 = uStack_128;
        }
        if (0xf < uVar20) {
          func_0x000180745cac(puVar15);
        }
        uStack_c8 = 0xf;
        lStack_d0 = 0;
        uStack_e0 = 0;
        plVar8 = (longlong *)(**(code **)(*param_2 + 0xb0))(param_2,&uStack_68);
        cVar3 = FUN_1807207e0(param_1,&uStack_100,
                              *(undefined8 *)(*(longlong *)(*plVar8 + 0x10) + 0x10),&uStack_e0);
        if (cVar3 != '\0') {
          uVar9 = FUN_1805a1f70(&uStack_140,&uStack_120,&uStack_100);
          (**(code **)(*plVar7 + 0x118))(plVar7,param_2,uStack_150,uVar9);
          if (0xf < uStack_128) {
            func_0x000180745cac(CONCAT71(uStack_13f,uStack_140));
          }
          (**(code **)(*plVar7 + 0x118))(plVar7,param_2,uStack_158,&uStack_e0);
        }
        if (0xf < uStack_c8) {
          func_0x000180745cac(CONCAT71(uStack_df,uStack_e0));
        }
        uStack_c8 = 0xf;
        lStack_d0 = 0;
        uStack_e0 = 0;
      }
    }
    if (0xf < uStack_108) {
      func_0x000180745cac(CONCAT71(uStack_11f,uStack_120));
    }
    uStack_108 = 0xf;
    uStack_110 = 0;
    uStack_120 = 0;
    if (0xf < uStack_e8) {
      func_0x000180745cac(CONCAT71(uStack_ff,uStack_100));
    }
    goto code_r0x000180721ec5;
  }
  uStack_108 = 0xf;
  uStack_110 = 0;
  uStack_120 = 0;
  FUN_180577de0(&uStack_120,&UNK_1807699c8,1);
  uVar2 = uStack_110;
  plVar8 = (longlong *)(param_1 + 0x30);
  puVar15 = &uStack_120;
  if (0xf < uStack_108) {
    puVar15 = (undefined1 *)CONCAT71(uStack_11f,uStack_120);
  }
  uVar20 = *(ulonglong *)(param_1 + 0x40);
  plVar13 = plVar8;
  if (0xf < *(ulonglong *)(param_1 + 0x48)) {
    plVar13 = (longlong *)*plVar8;
  }
  uVar19 = uStack_110;
  if (uVar20 < uStack_110) {
    uVar19 = uVar20;
  }
  if (uVar19 == 0) {
    uVar4 = 0;
  }
  else {
    uVar4 = func_0x00018074660a(plVar13,puVar15);
  }
  if (uVar4 == 0) {
    if (uVar20 < uVar2) {
      uVar4 = 0xffffffff;
    }
    else {
      uVar4 = (uint)(uVar20 != uVar2);
    }
  }
  if (uVar4 == 0) {
    FUN_180729cb0(param_1 + 0x28);
  }
  if (0xf < uStack_108) {
    func_0x000180745cac(CONCAT71(uStack_11f,uStack_120));
  }
  if (uVar4 != 0) {
    cVar3 = FUN_180722e40(param_1,auStack_c0);
    if (cVar3 == '\0') goto code_r0x000180721ec5;
    if ((*(char *)(param_1 + 0xf7) == '\0') ||
       (cVar3 = FUN_1807020f0(auStack_c0,auStack_170), lVar16 = lStack_168, cVar3 == '\0')) {
      lVar16 = lStack_168;
      lVar10 = FUN_1806d5a70(lStack_168,auStack_c0);
      if (lVar10 == 0) {
        uStack_c8 = 0xf;
        uStack_e0 = 0;
        lStack_d0 = lVar10;
        FUN_180577f30(&uStack_e0,auStack_c0,0,0xffffffffffffffff);
        func_0x0001806d9930(&uStack_e0);
        lVar10 = FUN_1806d5a70(lVar16,&uStack_e0);
        if ((lVar10 != 0) && (*(int *)(lVar10 + 0x3c) != 10)) {
          lVar10 = 0;
        }
        if (0xf < uStack_c8) {
          func_0x000180745cac(CONCAT71(uStack_df,uStack_e0));
        }
        uStack_c8 = 0xf;
        lStack_d0 = 0;
        uStack_e0 = 0;
        if (lVar10 != 0) goto code_r0x0001807215cb;
      }
      else {
code_r0x0001807215cb:
        if ((*(int *)(lVar10 + 0x3c) != 10) ||
           (iVar6 = FUN_1805b2b90(**(undefined8 **)(lVar10 + 0x68),auStack_c0), iVar6 == 0))
        goto code_r0x0001807219db;
        lVar10 = 0;
      }
      if (*(char *)(param_1 + 0xf4) != '\0') {
        uStack_128 = 0xf;
        uStack_130 = 0;
        uStack_140 = 0;
        FUN_180577f30(&uStack_140,auStack_c0,0,0xffffffffffffffff);
        func_0x0001806d9930(&uStack_140);
        lVar10 = FUN_1806d5a10(lVar16,&uStack_140);
        if (0xf < uStack_128) {
          func_0x000180745cac(CONCAT71(uStack_13f,uStack_140));
        }
        uStack_128 = 0xf;
        uStack_130 = 0;
        uStack_140 = 0;
      }
    }
    else {
      lVar10 = func_0x0001806d59d0(lStack_168,auStack_170[0]);
      if (lVar10 == 0) {
        lVar10 = FUN_1806d5b00(lVar16,auStack_170[0]);
      }
      else {
        lVar10 = (**(code **)(*plVar7 + 0x268))(plVar7);
      }
    }
    if (lVar10 != 0) goto code_r0x0001807219db;
    if (*(char *)(param_1 + 0xf5) != '\0') {
      uVar9 = FUN_1805fb7b0(&uStack_e0,&UNK_180770578,*(undefined8 *)(lVar16 + 8));
      uVar9 = FUN_180583260(&uStack_140,uVar9,&UNK_180770560);
      uVar9 = FUN_1806c0350(&uStack_120,uVar9,auStack_c0);
      uVar9 = FUN_180583260(&uStack_100,uVar9,&UNK_180765bd0);
      FUN_1807262c0(param_1,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0x54),uVar9);
      if (0xf < uStack_e8) {
        func_0x000180745cac(CONCAT71(uStack_ff,uStack_100));
      }
      uStack_e8 = 0xf;
      uStack_f0 = 0;
      uStack_100 = 0;
      if (0xf < uStack_108) {
        func_0x000180745cac(CONCAT71(uStack_11f,uStack_120));
      }
      uStack_108 = 0xf;
      uStack_110 = 0;
      uStack_120 = 0;
      if (0xf < uStack_128) {
        func_0x000180745cac(CONCAT71(uStack_13f,uStack_140));
      }
code_r0x000180721809:
      uStack_128 = 0xf;
      uStack_130 = 0;
      uStack_140 = 0;
      if (0xf < uStack_c8) {
        func_0x000180745cac(CONCAT71(uStack_df,uStack_e0));
      }
      if (*(char *)(param_1 + 0xf5) == '\0') {
        auStack_178[0] = 0;
        uVar9 = func_0x0001806e5510(auStack_a0,3,&UNK_180770460,0x1da);
        uStack_174 = 2;
        iVar5 = 2;
        uVar9 = FUN_1806e5700(uVar9,&UNK_180770588);
        func_0x0001806e5630(auStack_178,uVar9);
      }
      if (iVar5 != 0) {
        FUN_1806e55d0(auStack_a0);
      }
      uStack_e8 = 0xf;
      uStack_f0 = 0;
      uStack_100 = 0;
      FUN_180577de0(&uStack_100,&UNK_1807ebe90,1);
      uVar4 = 4;
      uStack_174 = uVar4;
      iVar5 = FUN_1805b2b90(plVar8,&uStack_100);
      if (iVar5 == 0) {
        FUN_180729cb0(param_1 + 0x28);
        uStack_128 = 0xf;
        uStack_130 = 0;
        uStack_140 = 0;
        FUN_180577de0(&uStack_140,&UNK_180770518,1);
        uVar4 = 0xc;
        uStack_174 = uVar4;
        iVar5 = FUN_1805b2b90(plVar8,&uStack_140);
        if (iVar5 == 0) goto code_r0x000180721946;
        uStack_108 = 0xf;
        uStack_110 = 0;
        uStack_120 = 0;
        FUN_180577de0(&uStack_120,&UNK_1807ecadc,1);
        uVar4 = 0x1c;
        iVar5 = FUN_1805b2b90(plVar8,&uStack_120);
        if (iVar5 == 0) goto code_r0x000180721946;
        bVar17 = true;
      }
      else {
code_r0x000180721946:
        bVar17 = false;
      }
      if ((uVar4 & 0x10) != 0) {
        uVar4 = uVar4 & 0xffffffef;
        if (0xf < uStack_108) {
          func_0x000180745cac(CONCAT71(uStack_11f,uStack_120));
        }
        uStack_108 = 0xf;
        uStack_110 = 0;
        uStack_120 = 0;
      }
      if ((uVar4 & 8) != 0) {
        uVar4 = uVar4 & 0xfffffff7;
        if (0xf < uStack_128) {
          func_0x000180745cac(CONCAT71(uStack_13f,uStack_140));
        }
        uStack_128 = 0xf;
        uStack_130 = 0;
        uStack_140 = 0;
      }
      if (((uVar4 & 4) != 0) && (0xf < uStack_e8)) {
        func_0x000180745cac(CONCAT71(uStack_ff,uStack_100));
      }
      if (bVar17) {
        FUN_180726be0();
      }
      else {
        FUN_180726990(param_1);
      }
      goto code_r0x000180721ec5;
    }
    uVar9 = FUN_1805fb7b0(&uStack_e0,&UNK_180770578,*(undefined8 *)(lVar16 + 8));
    uVar9 = FUN_180583260(&uStack_140,uVar9,&UNK_180770560);
    uVar9 = FUN_1806c0350(&uStack_120,uVar9,auStack_c0);
    uVar9 = FUN_180583260(&uStack_100,uVar9,&UNK_180765bd0);
    FUN_180726130(param_1,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0x54),uVar9);
    if (0xf < uStack_e8) {
      func_0x000180745cac(CONCAT71(uStack_ff,uStack_100));
    }
    uStack_e8 = 0xf;
    uStack_f0 = 0;
    uStack_100 = 0;
    if (0xf < uStack_108) {
      func_0x000180745cac(CONCAT71(uStack_11f,uStack_120));
    }
    uStack_108 = 0xf;
    uStack_110 = 0;
    uStack_120 = 0;
    if (0xf < uStack_128) {
      func_0x000180745cac(CONCAT71(uStack_13f,uStack_140));
    }
code_r0x0001807213fa:
    uStack_128 = 0xf;
    uStack_130 = 0;
    uStack_140 = 0;
    if (uStack_c8 < 0x10) goto code_r0x000180721ec5;
    auStack_a0[0] = CONCAT71(uStack_df,uStack_e0);
  }
  else {
    cVar3 = FUN_180722c20();
    if (cVar3 == '\0') goto code_r0x000180721ec5;
    uStack_e8 = 0xf;
    uStack_f0 = 0;
    uStack_100 = 0;
    FUN_180577de0(&uStack_100,&UNK_180765904,1);
    cVar3 = FUN_1807201d0(param_1,&uStack_100);
    if (0xf < uStack_e8) {
      func_0x000180745cac(CONCAT71(uStack_ff,uStack_100));
    }
    if (cVar3 == '\0') goto code_r0x000180721ec5;
    plVar13 = *(longlong **)(param_1 + 8);
    if (plVar13 == (longlong *)0x0) {
      lVar10 = (**(code **)(*plVar7 + 0x260))(plVar7,auStack_c0);
    }
    else {
      lVar10 = (**(code **)(*plVar13 + 8))(plVar13,param_2,auStack_c0);
    }
    if (lVar10 == 0) {
      if (*(char *)(param_1 + 0xf5) == '\0') {
        uVar9 = FUN_1805fb7b0(&uStack_e0,&UNK_180770550,auStack_c0);
        uVar9 = FUN_180583260(&uStack_140,uVar9,&UNK_180770520);
        uVar9 = FUN_1806c0350(&uStack_120,uVar9,*(undefined8 *)(lStack_168 + 8));
        uVar9 = FUN_180583260(&uStack_100,uVar9,&UNK_180765bd0);
        FUN_180726130(param_1,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0x54),uVar9)
        ;
        if (0xf < uStack_e8) {
          func_0x000180745cac(CONCAT71(uStack_ff,uStack_100));
        }
        uStack_e8 = 0xf;
        uStack_f0 = 0;
        uStack_100 = 0;
        if (0xf < uStack_108) {
          func_0x000180745cac(CONCAT71(uStack_11f,uStack_120));
        }
        uStack_108 = 0xf;
        uStack_110 = 0;
        uStack_120 = 0;
        if (0xf < uStack_128) {
          func_0x000180745cac(CONCAT71(uStack_13f,uStack_140));
        }
        goto code_r0x0001807213fa;
      }
      uVar9 = FUN_1805fb7b0(&uStack_e0,&UNK_180770550,auStack_c0);
      uVar9 = FUN_180583260(&uStack_140,uVar9,&UNK_180770520);
      uVar9 = FUN_1806c0350(&uStack_120,uVar9,*(undefined8 *)(lStack_168 + 8));
      uVar9 = FUN_180583260(&uStack_100,uVar9,&UNK_180765bd0);
      FUN_1807262c0(param_1,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0x54),uVar9);
      if (0xf < uStack_e8) {
        func_0x000180745cac(CONCAT71(uStack_ff,uStack_100));
      }
      uStack_e8 = 0xf;
      uStack_f0 = 0;
      uStack_100 = 0;
      if (0xf < uStack_108) {
        func_0x000180745cac(CONCAT71(uStack_11f,uStack_120));
      }
      uStack_108 = 0xf;
      uStack_110 = 0;
      uStack_120 = 0;
      if (0xf < uStack_128) {
        func_0x000180745cac(CONCAT71(uStack_13f,uStack_140));
      }
      goto code_r0x000180721809;
    }
code_r0x0001807219db:
    if (*(int *)(param_1 + 0xf0) != 1) {
code_r0x000180721bf1:
      if (*(int *)(&UNK_180762cf0 + (longlong)*(int *)(lVar10 + 0x3c) * 4) == 10) {
        uStack_108 = 0xf;
        uStack_110 = 0;
        uStack_120 = 0;
        FUN_180577de0(&uStack_120,&UNK_1807ebe90,1);
        iVar6 = FUN_1805b2b90(plVar8,&uStack_120);
        if (iVar6 == 0) {
          FUN_180729cb0(param_1 + 0x28);
        }
        if (0xf < uStack_108) {
          lVar16 = uStack_108 + 1;
          uVar9 = func_0x000180578150(&uStack_120,auStack_178);
          func_0x000180578350(uVar9,CONCAT71(uStack_11f,uStack_120),lVar16);
        }
        uStack_108 = 0xf;
        func_0x000180578060(&uStack_120,0);
      }
      else {
        FUN_180577d30(auStack_a0,&UNK_1807ebe90);
        cVar3 = FUN_1807201d0(param_1,auStack_a0);
        FUN_180577d70(auStack_a0);
        if (cVar3 == '\0') goto code_r0x000180721ec5;
      }
      cVar3 = func_0x0001806bfed0(lVar10);
      if (cVar3 == '\0') {
code_r0x000180721ce9:
        bVar17 = false;
      }
      else {
        FUN_180577d30(auStack_a0,&UNK_1807699c8);
        uStack_174 = 0x20;
        iVar5 = 0x20;
        cVar3 = FUN_1807272d0(param_1,auStack_a0);
        if (cVar3 == '\0') goto code_r0x000180721ce9;
        bVar17 = true;
      }
      if (iVar5 != 0) {
        FUN_180577d70(auStack_a0);
      }
      if (bVar17) {
        do {
          iVar5 = func_0x0001806bfaa0(lVar10);
          if (iVar5 == 10) {
            cVar3 = FUN_180721f00();
          }
          else {
            cVar3 = FUN_180722050(param_1,param_2,plVar7,lVar10);
          }
          if (cVar3 == '\0') break;
          FUN_180577d30(auStack_a0,&UNK_180765904);
          cVar3 = FUN_1807272d0(param_1,auStack_a0);
          FUN_180577d70(auStack_a0);
          if (cVar3 != '\0') goto code_r0x000180721dc9;
          FUN_180577d30(auStack_a0,&UNK_1807db468);
          cVar3 = FUN_1807201d0(param_1,auStack_a0);
          FUN_180577d70(auStack_a0);
        } while (cVar3 != '\0');
      }
      else {
        iVar5 = func_0x0001806bfaa0(lVar10);
        if (iVar5 == 10) {
          cVar3 = FUN_180721f00();
        }
        else {
          cVar3 = FUN_180722050(param_1,param_2,plVar7,lVar10);
        }
        if (cVar3 != '\0') {
code_r0x000180721dc9:
          FUN_180577d30(&uStack_100,&UNK_1807db3cc);
          uVar4 = 0x40;
          uStack_174 = uVar4;
          cVar3 = FUN_1807272d0(param_1,&uStack_100);
          if (cVar3 == '\0') {
            FUN_180577d30(auStack_a0,&UNK_1807db468);
            uVar4 = 0xc0;
            uStack_174 = uVar4;
            FUN_1807272d0(param_1,auStack_a0);
          }
          if ((char)uVar4 < '\0') {
            uVar4 = uVar4 & 0xffffff7f;
            FUN_180577d70(auStack_a0);
          }
          if ((uVar4 & 0x40) != 0) {
            FUN_180577d70(&uStack_100);
          }
          uVar9 = func_0x0001806bffe0(lVar10);
          cVar3 = func_0x000180718b90(uVar9);
          if (cVar3 != '\0') {
            uVar9 = FUN_1805fb7b0(&uStack_100,&UNK_180770638,auStack_c0);
            uVar9 = FUN_180583260(auStack_a0,uVar9,&UNK_1807ec9e8);
            func_0x0001807262b0(param_1,uVar9);
            FUN_180577d70(auStack_a0);
            FUN_180577d70(&uStack_100);
          }
          lVar16 = *(longlong *)(param_1 + 0x10);
          if (lVar16 != 0) {
            puVar12 = (undefined8 *)func_0x00018071f910(&lStack_168,uStack_160,uStack_15c);
            FUN_180726100(lVar16,lVar10,*puVar12);
          }
        }
      }
      goto code_r0x000180721ec5;
    }
    if ((*(int *)(lVar10 + 0x40) == 3) ||
       (cVar3 = (**(code **)(*plVar7 + 0x20))(plVar7,param_2,lVar10), cVar3 == '\0')) {
      puVar12 = *(undefined8 **)(lVar10 + 0x58);
      if ((puVar12 == (undefined8 *)0x0) ||
         (cVar3 = (**(code **)(*plVar7 + 0x38))(plVar7,param_2,puVar12), cVar3 == '\0'))
      goto code_r0x000180721bf1;
      puVar11 = (undefined8 *)(**(code **)(*plVar7 + 0x48))(plVar7,param_2,puVar12);
      uVar9 = FUN_1805fb7b0(auStack_a0,&UNK_180770630,auStack_c0);
      uVar9 = FUN_180583260(&uStack_68,uVar9,&UNK_180770608);
      uVar9 = FUN_1806c0350(&uStack_e0,uVar9,*puVar11);
      uVar9 = FUN_180583260(&uStack_140,uVar9,&UNK_1807705e8);
      uVar9 = FUN_1806c0350(&uStack_120,uVar9,*puVar12);
      uVar9 = FUN_180583260(&uStack_100,uVar9,&UNK_180765bd0);
      FUN_180726130(param_1,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0x54),uVar9);
      if (0xf < uStack_e8) {
        func_0x000180745cac(CONCAT71(uStack_ff,uStack_100));
      }
      uStack_e8 = 0xf;
      uStack_f0 = 0;
      uStack_100 = 0;
      if (0xf < uStack_108) {
        func_0x000180745cac(CONCAT71(uStack_11f,uStack_120));
      }
      uStack_108 = 0xf;
      uStack_110 = 0;
      uStack_120 = 0;
      if (0xf < uStack_128) {
        func_0x000180745cac(CONCAT71(uStack_13f,uStack_140));
      }
      uStack_128 = 0xf;
      uStack_130 = 0;
      uStack_140 = 0;
      if (0xf < uStack_c8) {
        func_0x000180745cac(CONCAT71(uStack_df,uStack_e0));
      }
      uStack_c8 = 0xf;
      lStack_d0 = 0;
      uStack_e0 = 0;
      if (0xf < uStack_50) {
        func_0x000180745cac(CONCAT71(uStack_67,uStack_68));
      }
      uStack_50 = 0xf;
      uStack_58 = 0;
      uStack_68 = 0;
      if (uStack_88 < 0x10) goto code_r0x000180721ec5;
    }
    else {
      uVar9 = FUN_1805fb7b0(&uStack_120,&UNK_1807705d0,auStack_c0);
      uVar9 = FUN_180583260(&uStack_100,uVar9,&UNK_1807705b0);
      FUN_180726130(param_1,*(undefined4 *)(param_1 + 0x50),*(undefined4 *)(param_1 + 0x54),uVar9);
      if (0xf < uStack_e8) {
        func_0x000180745cac(CONCAT71(uStack_ff,uStack_100));
      }
      uStack_e8 = 0xf;
      uStack_f0 = 0;
      uStack_100 = 0;
      if (uStack_108 < 0x10) goto code_r0x000180721ec5;
      auStack_a0[0] = CONCAT71(uStack_11f,uStack_120);
    }
  }
  func_0x000180745cac(auStack_a0[0]);
code_r0x000180721ec5:
  FUN_180577d70(auStack_c0);
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_198);
  return;
}

