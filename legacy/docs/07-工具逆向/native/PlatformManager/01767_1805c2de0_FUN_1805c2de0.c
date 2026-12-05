
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805c2de0(undefined8 param_1,longlong param_2,longlong *param_3,undefined8 param_4,
                  undefined8 param_5,undefined8 param_6)

{
  code *pcVar1;
  undefined8 *puVar2;
  char cVar3;
  int iVar4;
  undefined4 uVar5;
  undefined8 uVar6;
  longlong lVar7;
  longlong lVar8;
  undefined1 *puVar9;
  ulonglong uVar10;
  ulonglong uVar11;
  longlong *plVar12;
  ulonglong *puVar13;
  longlong lVar14;
  longlong lVar15;
  undefined8 **ppuVar16;
  longlong lVar17;
  char *pcVar18;
  ulonglong uVar19;
  longlong lVar20;
  undefined *puVar21;
  longlong *plVar22;
  undefined1 auStack_208 [32];
  undefined4 uStack_1e8;
  undefined *puStack_1e0;
  undefined4 uStack_1d8;
  undefined4 uStack_1d4;
  undefined8 uStack_1d0;
  undefined8 uStack_1c8;
  undefined8 uStack_1c0;
  undefined8 uStack_1b8;
  undefined4 uStack_1a8;
  undefined4 uStack_1a4;
  ulonglong uStack_158;
  longlong lStack_150;
  ulonglong uStack_148;
  ulonglong uStack_140;
  undefined8 *puStack_138;
  longlong lStack_130;
  undefined8 *puStack_128;
  ulonglong uStack_120;
  undefined8 *puStack_118;
  longlong lStack_110;
  undefined8 uStack_108;
  undefined4 uStack_100;
  undefined4 uStack_fc;
  undefined4 uStack_f8;
  undefined4 uStack_f4;
  undefined1 uStack_f0;
  undefined7 uStack_ef;
  undefined8 uStack_e0;
  ulonglong uStack_d8;
  undefined1 uStack_d0;
  undefined7 uStack_cf;
  undefined8 uStack_c0;
  ulonglong uStack_b8;
  undefined1 auStack_b0 [16];
  undefined8 uStack_a0;
  undefined8 uStack_98;
  undefined1 uStack_90;
  undefined7 uStack_8f;
  undefined8 uStack_80;
  ulonglong uStack_78;
  undefined1 uStack_70;
  undefined7 uStack_6f;
  undefined8 uStack_60;
  ulonglong uStack_58;
  ulonglong uStack_48;
  
  uStack_1b8 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_208;
  uStack_1d0 = param_5;
  uStack_1c8 = param_6;
  uStack_1c0 = param_4;
  if (param_2 == 0) {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar6 = FUN_18057a310();
      uStack_1e8 = 0xa4;
      FUN_18057a4b0(uVar6,4,&UNK_1807d1cf0,&UNK_1807d1be8);
    }
  }
  else {
    lVar7 = FUN_1806ac6c0(param_2,&UNK_1807d1ce0);
    if (lVar7 == 0) {
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 == '\0') goto code_r0x0001805c4333;
      uVar6 = FUN_18057a310();
      uStack_1e8 = 0xab;
      puVar21 = &UNK_1807d1cb0;
    }
    else {
      for (plVar12 = *(longlong **)(lVar7 + 0x28); plVar12 != (longlong *)0x0;
          plVar12 = (longlong *)plVar12[9]) {
        lVar7 = (**(code **)(*plVar12 + 0x30))(plVar12);
        if (lVar7 != 0) {
          lVar7 = (**(code **)(*plVar12 + 0x30))(plVar12);
          if (lVar7 != 0) {
            plVar12 = *(longlong **)(lVar7 + 0x28);
            goto joined_r0x0001805c2f11;
          }
          break;
        }
      }
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 == '\0') goto code_r0x0001805c4333;
      uVar6 = FUN_18057a310();
      uStack_1e8 = 0xb3;
      puVar21 = &UNK_1807d1c80;
    }
    FUN_18057a4b0(uVar6,4,puVar21,&UNK_1807d1be8);
  }
  goto code_r0x0001805c4333;
joined_r0x0001805c2f11:
  if (plVar12 == (longlong *)0x0) goto code_r0x0001805c36be;
  lVar8 = (**(code **)(*plVar12 + 0x30))(plVar12);
  if (lVar8 != 0) {
    lVar8 = (**(code **)(*plVar12 + 0x30))(plVar12);
    goto code_r0x0001805c2f42;
  }
  plVar12 = (longlong *)plVar12[9];
  goto joined_r0x0001805c2f11;
code_r0x0001805c2f42:
  if (lVar8 != 0) {
    uStack_d8 = 0xf;
    uStack_e0 = 0;
    uStack_f0 = 0;
    uStack_b8 = 0xf;
    uStack_c0 = 0;
    uStack_d0 = 0;
    uStack_98 = 0xf;
    uStack_a0 = 0;
    auStack_b0[0] = 0;
    uStack_78 = 0xf;
    uStack_80 = 0;
    uStack_90 = 0;
    uStack_58 = 0xf;
    uStack_60 = 0;
    uStack_70 = 0;
    uStack_108 = 0;
    uStack_100 = 0;
    uStack_f4 = 0xffffffff;
    FUN_180577de0(&uStack_f0,&UNK_1807c90ad,0);
    FUN_180577de0(&uStack_d0,&UNK_1807c90ad,0);
    FUN_180577de0(auStack_b0,&UNK_1807c90ad,0);
    FUN_180577de0(&uStack_90,&UNK_1807c90ad,0);
    uStack_fc = 1;
    uStack_f8 = 1;
    FUN_180577de0(&uStack_70,&UNK_1807c90ad,0);
    lVar15 = lVar8 + 0x50;
    for (lVar20 = *(longlong *)(lVar8 + 0x88); lVar20 != lVar15;
        lVar20 = *(longlong *)(lVar20 + 0x38)) {
      lVar14 = 0;
      while (lVar17 = lVar14 + 1,
            *(char *)(*(longlong *)(lVar20 + 0x20) + 0x10 + lVar14) == (&UNK_1807d1d64)[lVar14]) {
        lVar14 = lVar17;
        if (lVar17 == 6) {
          if (*(longlong *)(lVar20 + 0x28) == -0x10) goto code_r0x0001805c366f;
          uStack_f4 = atoi();
          lVar20 = *(longlong *)(lVar8 + 0x88);
          goto code_r0x0001805c3088;
        }
      }
    }
code_r0x0001805c366f:
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar6 = FUN_18057a310();
      puStack_1e0 = &UNK_1807d1d64;
      uStack_1e8 = 199;
      goto code_r0x0001805c3692;
    }
    goto code_r0x0001805c36ab;
  }
  goto code_r0x0001805c36be;
code_r0x0001805c3088:
  if (lVar20 == lVar15) goto code_r0x0001805c364d;
  lVar14 = 0;
  while (lVar17 = lVar14 + 1,
        *(char *)(*(longlong *)(lVar20 + 0x20) + 0x10 + lVar14) == (&UNK_1807d1d1c)[lVar14]) {
    lVar14 = lVar17;
    if (lVar17 == 5) {
      if (*(longlong *)(lVar20 + 0x28) == -0x10) goto code_r0x0001805c364d;
      puVar9 = (undefined1 *)FUN_1806ab400();
      if (&uStack_f0 != puVar9) {
        if (0xf < uStack_d8) {
          __3_YAXPEAX_Z(CONCAT71(uStack_ef,uStack_f0));
        }
        uStack_d8 = 0xf;
        uStack_e0 = 0;
        uStack_f0 = 0;
        FUN_180581c90(&uStack_f0,puVar9);
      }
      if (0xf < uStack_140) {
        __3_YAXPEAX_Z();
      }
      lVar20 = *(longlong *)(lVar8 + 0x88);
      goto code_r0x0001805c312c;
    }
  }
  lVar20 = *(longlong *)(lVar20 + 0x38);
  goto code_r0x0001805c3088;
code_r0x0001805c364d:
  cVar3 = FUN_18057a5b0(4);
  if (cVar3 == '\0') goto code_r0x0001805c36ab;
  uVar6 = FUN_18057a310();
  puStack_1e0 = &UNK_1807d1d1c;
  uStack_1e8 = 0xcf;
  goto code_r0x0001805c3692;
code_r0x0001805c312c:
  if (lVar20 == lVar15) goto code_r0x0001805c362b;
  lVar14 = 0;
  while (lVar17 = lVar14 + 1,
        *(char *)(*(longlong *)(lVar20 + 0x20) + 0x10 + lVar14) == (&UNK_1807d1d14)[lVar14]) {
    lVar14 = lVar17;
    if (lVar17 == 5) {
      if (*(longlong *)(lVar20 + 0x28) == -0x10) goto code_r0x0001805c362b;
      uVar5 = atoi();
      uStack_108 = CONCAT44(uStack_108._4_4_,uVar5);
      lVar20 = *(longlong *)(lVar8 + 0x88);
      goto code_r0x0001805c317e;
    }
  }
  lVar20 = *(longlong *)(lVar20 + 0x38);
  goto code_r0x0001805c312c;
code_r0x0001805c362b:
  cVar3 = FUN_18057a5b0(4);
  if (cVar3 == '\0') goto code_r0x0001805c36ab;
  uVar6 = FUN_18057a310();
  puStack_1e0 = &UNK_1807d1d14;
  uStack_1e8 = 0xd8;
  goto code_r0x0001805c3692;
code_r0x0001805c317e:
  if (lVar20 == lVar15) goto code_r0x0001805c3605;
  lVar14 = 0;
  while (lVar17 = lVar14 + 1,
        *(char *)(*(longlong *)(lVar20 + 0x20) + 0x10 + lVar14) == (&UNK_1807d1da0)[lVar14]) {
    lVar14 = lVar17;
    if (lVar17 == 8) {
      if (*(longlong *)(lVar20 + 0x28) == -0x10) goto code_r0x0001805c3605;
      uVar5 = atoi();
      uStack_108 = CONCAT44(uVar5,(undefined4)uStack_108);
      lVar20 = *(longlong *)(lVar8 + 0x88);
      goto code_r0x0001805c31c7;
    }
  }
  lVar20 = *(longlong *)(lVar20 + 0x38);
  goto code_r0x0001805c317e;
code_r0x0001805c3605:
  cVar3 = FUN_18057a5b0(4);
  if (cVar3 == '\0') goto code_r0x0001805c36ab;
  uVar6 = FUN_18057a310();
  puStack_1e0 = &UNK_1807d1da0;
  uStack_1e8 = 0xe1;
  goto code_r0x0001805c3692;
code_r0x0001805c31c7:
  if (lVar20 == lVar15) goto code_r0x0001805c35d2;
  iVar4 = func_0x0001807466d6(*(longlong *)(lVar20 + 0x20) + 0x10,&UNK_1807d1d90);
  if (iVar4 == 0) goto code_r0x0001805c31ee;
  lVar20 = *(longlong *)(lVar20 + 0x38);
  goto code_r0x0001805c31c7;
code_r0x0001805c31ee:
  pcVar18 = (char *)(*(longlong *)(lVar20 + 0x28) + 0x10);
  if (pcVar18 == (char *)0x0) {
code_r0x0001805c35d2:
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 == '\0') goto code_r0x0001805c36ab;
    uVar6 = FUN_18057a310();
    puStack_1e0 = &UNK_1807d1d90;
    uStack_1e8 = 0xe9;
  }
  else {
    if (*pcVar18 == '\0') {
      lVar20 = 0;
    }
    else {
      lVar20 = -1;
      do {
        lVar20 = lVar20 + 1;
      } while (pcVar18[lVar20] != '\0');
    }
    FUN_180577de0(auStack_b0,pcVar18,lVar20);
    lVar20 = *(longlong *)(lVar8 + 0x88);
    while( true ) {
      if (lVar20 == lVar15) goto code_r0x0001805c359f;
      iVar4 = func_0x0001807466d6(*(longlong *)(lVar20 + 0x20) + 0x10,&UNK_1807d1d80);
      if (iVar4 == 0) break;
      lVar20 = *(longlong *)(lVar20 + 0x38);
    }
    if (*(longlong *)(lVar20 + 0x28) == -0x10) {
code_r0x0001805c359f:
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 == '\0') goto code_r0x0001805c36ab;
      uVar6 = FUN_18057a310();
      puStack_1e0 = &UNK_1807d1d80;
      uStack_1e8 = 0xf1;
    }
    else {
      puVar9 = (undefined1 *)FUN_1806ab400(&uStack_158);
      if (&uStack_90 != puVar9) {
        if (0xf < uStack_78) {
          __3_YAXPEAX_Z(CONCAT71(uStack_8f,uStack_90));
        }
        uStack_78 = 0xf;
        uStack_80 = 0;
        uStack_90 = 0;
        FUN_180581c90(&uStack_90,puVar9);
      }
      if (0xf < uStack_140) {
        __3_YAXPEAX_Z(uStack_158);
      }
      lVar20 = *(longlong *)(lVar8 + 0x88);
      while( true ) {
        if (lVar20 == lVar15) goto code_r0x0001805c356c;
        iVar4 = func_0x0001807466d6(*(longlong *)(lVar20 + 0x20) + 0x10,&UNK_1807d1d70);
        if (iVar4 == 0) break;
        lVar20 = *(longlong *)(lVar20 + 0x38);
      }
      if (*(longlong *)(lVar20 + 0x28) != -0x10) {
        puVar9 = (undefined1 *)FUN_1806ab400();
        if (&uStack_d0 != puVar9) {
          if (0xf < uStack_b8) {
            __3_YAXPEAX_Z(CONCAT71(uStack_cf,uStack_d0));
          }
          uStack_b8 = 0xf;
          uStack_c0 = 0;
          uStack_d0 = 0;
          FUN_180581c90(&uStack_d0,puVar9);
        }
        if (0xf < uStack_140) {
          __3_YAXPEAX_Z();
        }
        for (lVar20 = *(longlong *)(lVar8 + 0x88); lVar20 != lVar15;
            lVar20 = *(longlong *)(lVar20 + 0x38)) {
          iVar4 = func_0x0001807466d6(*(longlong *)(lVar20 + 0x20) + 0x10,&UNK_1807d1e00);
          if (iVar4 == 0) {
            if (*(longlong *)(lVar20 + 0x28) != -0x10) {
              uStack_fc = atoi();
              goto code_r0x0001805c339f;
            }
            break;
          }
        }
        uStack_fc = 1;
code_r0x0001805c339f:
        for (lVar20 = *(longlong *)(lVar8 + 0x88); lVar20 != lVar15;
            lVar20 = *(longlong *)(lVar20 + 0x38)) {
          iVar4 = func_0x0001807466d6(*(longlong *)(lVar20 + 0x20) + 0x10,&UNK_1807d1df0);
          if (iVar4 == 0) {
            if (*(longlong *)(lVar20 + 0x28) != -0x10) {
              uStack_f8 = atoi();
              goto code_r0x0001805c33ef;
            }
            break;
          }
        }
        uStack_f8 = 1;
code_r0x0001805c33ef:
        for (lVar20 = *(longlong *)(lVar8 + 0x88); lVar20 != lVar15;
            lVar20 = *(longlong *)(lVar20 + 0x38)) {
          lVar14 = 0;
          while (lVar17 = lVar14 + 1,
                *(char *)(*(longlong *)(lVar20 + 0x20) + 0x10 + lVar14) == (&UNK_1807d1de8)[lVar14])
          {
            lVar14 = lVar17;
            if (lVar17 == 5) {
              pcVar18 = (char *)(*(longlong *)(lVar20 + 0x28) + 0x10);
              if (pcVar18 != (char *)0x0) {
                if (*pcVar18 == '\0') {
                  lVar15 = 0;
                }
                else {
                  lVar15 = -1;
                  do {
                    lVar15 = lVar15 + 1;
                  } while (pcVar18[lVar15] != '\0');
                }
                FUN_180577de0(&uStack_70,pcVar18,lVar15);
                goto code_r0x0001805c34d4;
              }
              goto code_r0x0001805c3468;
            }
          }
        }
code_r0x0001805c3468:
        puVar9 = (undefined1 *)FUN_18058c670(&uStack_158);
        if (&uStack_70 != puVar9) {
          if (0xf < uStack_58) {
            __3_YAXPEAX_Z(CONCAT71(uStack_6f,uStack_70));
          }
          uStack_58 = 0xf;
          uStack_60 = 0;
          uStack_70 = 0;
          FUN_180581c90(&uStack_70,puVar9);
        }
        if (0xf < uStack_140) {
          __3_YAXPEAX_Z(uStack_158);
        }
code_r0x0001805c34d4:
        lVar15 = *param_3;
        lVar20 = FUN_1805a3050();
        if (param_3[1] == 0x147ae147ae147ad) {
          __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
          pcVar1 = (code *)swi(3);
          (*pcVar1)();
          return;
        }
        param_3[1] = param_3[1] + 1;
        *(longlong *)(lVar15 + 8) = lVar20;
        **(longlong **)(lVar20 + 8) = lVar20;
        for (plVar12 = *(longlong **)(lVar8 + 0x48); plVar12 != (longlong *)0x0;
            plVar12 = (longlong *)plVar12[9]) {
          lVar8 = (**(code **)(*plVar12 + 0x30))(plVar12);
          if (lVar8 != 0) {
            lVar8 = (**(code **)(*plVar12 + 0x30))(plVar12);
            goto code_r0x0001805c354d;
          }
        }
        lVar8 = 0;
code_r0x0001805c354d:
        FUN_18059dba0(&uStack_108);
        goto code_r0x0001805c2f42;
      }
code_r0x0001805c356c:
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 == '\0') goto code_r0x0001805c36ab;
      uVar6 = FUN_18057a310();
      puStack_1e0 = &UNK_1807d1d70;
      uStack_1e8 = 0xfa;
    }
  }
code_r0x0001805c3692:
  FUN_18057a4b0(uVar6,4,&UNK_1807d1d28,&UNK_1807d1be8);
code_r0x0001805c36ab:
  FUN_18059dba0(&uStack_108);
  goto code_r0x0001805c4333;
joined_r0x0001805c370c:
  if (plVar12 == (longlong *)0x0) goto code_r0x0001805c3baa;
  lVar7 = (**(code **)(*plVar12 + 0x30))(plVar12);
  if (lVar7 != 0) {
    lVar7 = (**(code **)(*plVar12 + 0x30))();
    param_5 = uStack_1d0;
    if (lVar7 != 0) goto code_r0x0001805c3750;
    goto code_r0x0001805c3baa;
  }
  plVar12 = (longlong *)plVar12[9];
  goto joined_r0x0001805c370c;
code_r0x0001805c3750:
  lVar20 = 0;
  lStack_150 = 0;
  uVar10 = FUN_1805a18b0();
  uStack_148 = 0;
  uVar19 = 0;
  uStack_140 = 0;
  uStack_158 = uVar10;
  uVar11 = FUN_1805a18b0();
  for (lVar15 = *(longlong *)(lVar7 + 0x88); uStack_148 = uVar11, lVar15 != lVar7 + 0x50;
      lVar15 = *(longlong *)(lVar15 + 0x38)) {
    lVar14 = 0;
    while (lVar17 = lVar14 + 1,
          *(char *)(*(longlong *)(lVar15 + 0x20) + 0x10 + lVar14) == (&UNK_1807d1d64)[lVar14]) {
      lVar14 = lVar17;
      if (lVar17 == 6) {
        if (*(longlong *)(lVar15 + 0x28) == -0x10) goto code_r0x0001805c3b50;
        uStack_1d8 = atoi();
        lVar15 = FUN_1806ac6c0(lVar7,&UNK_1807d1e90);
        if (lVar15 != 0) {
          plVar12 = (longlong *)FUN_1806ac680();
          goto joined_r0x0001805c37ff;
        }
        cVar3 = FUN_18057a5b0(4);
        if (cVar3 == '\0') goto code_r0x0001805c3b90;
        uVar6 = FUN_18057a310();
        puStack_1e0 = &UNK_1807d1e90;
        uStack_1e8 = 0x140;
        puVar21 = &UNK_1807d1e60;
        goto code_r0x0001805c3b7a;
      }
    }
  }
code_r0x0001805c3b50:
  cVar3 = FUN_18057a5b0(4);
  if (cVar3 != '\0') {
    uVar6 = FUN_18057a310();
    puStack_1e0 = &UNK_1807d1d64;
    uStack_1e8 = 0x138;
    puVar21 = &UNK_1807d1da8;
code_r0x0001805c3b7a:
    FUN_18057a4b0(uVar6,4,puVar21,&UNK_1807d1be8);
  }
  goto code_r0x0001805c3b90;
joined_r0x0001805c37ff:
  if (plVar12 != (longlong *)0x0) {
    for (plVar22 = (longlong *)plVar12[0x11]; plVar22 != plVar12 + 10;
        plVar22 = (longlong *)plVar22[7]) {
      lVar15 = 0;
      while (lVar14 = lVar15 + 1, *(char *)(plVar22[4] + 0x10 + lVar15) == (&UNK_1807d1d64)[lVar15])
      {
        lVar15 = lVar14;
        if (lVar14 == 6) {
          if (plVar22[5] == -0x10) goto code_r0x0001805c3a6d;
          uStack_1d4 = atoi();
          lVar15 = FUN_1805a2b50();
          if (lVar20 == 0xaaaaaaaaaaaaaa9) {
            __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
            pcVar1 = (code *)swi(3);
            (*pcVar1)();
            return;
          }
          lVar20 = lVar20 + 1;
          *(longlong *)(uVar10 + 8) = lVar15;
          **(longlong **)(lVar15 + 8) = lVar15;
          lStack_150 = lVar20;
          goto code_r0x0001805c38a8;
        }
      }
    }
code_r0x0001805c3a6d:
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 == '\0') goto code_r0x0001805c3b90;
    uVar6 = FUN_18057a310();
    puStack_1e0 = &UNK_1807d1d64;
    uStack_1e8 = 0x14b;
    puVar21 = &UNK_1807d1e28;
    goto code_r0x0001805c3b7a;
  }
  goto code_r0x0001805c38d4;
  while (lVar15 = (**(code **)(*plVar12 + 0x30))(plVar12), lVar15 == 0) {
code_r0x0001805c38a8:
    plVar12 = (longlong *)plVar12[9];
    if (plVar12 == (longlong *)0x0) goto code_r0x0001805c38d4;
  }
  plVar12 = (longlong *)(**(code **)(*plVar12 + 0x30))();
  goto joined_r0x0001805c37ff;
code_r0x0001805c38d4:
  lVar15 = FUN_1806ac6c0(lVar7,&UNK_1807d1e10);
  if (lVar15 == 0) {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar6 = FUN_18057a310();
      puStack_1e0 = &UNK_1807d1e10;
      uStack_1e8 = 0x157;
      FUN_18057a4b0(uVar6,4,&UNK_1807d1e60,&UNK_1807d1be8);
    }
code_r0x0001805c3b90:
    FUN_18059dc80(&uStack_158);
    goto code_r0x0001805c4333;
  }
  for (plVar12 = *(longlong **)(lVar15 + 0x28); plVar12 != (longlong *)0x0;
      plVar12 = (longlong *)plVar12[9]) {
    lVar15 = (**(code **)(*plVar12 + 0x30))(plVar12);
    if (lVar15 != 0) {
      plVar12 = (longlong *)(**(code **)(*plVar12 + 0x30))();
      if (plVar12 != (longlong *)0x0) goto code_r0x0001805c3940;
      break;
    }
  }
code_r0x0001805c39fa:
  puVar13 = (ulonglong *)FUN_18059f490(uStack_1c0);
  if (puVar13 != &uStack_158) {
    FUN_1805a2030(puVar13);
  }
  if (puVar13 + 2 != &uStack_148) {
    FUN_1805a2030();
  }
  lVar7 = FUN_1806ac7a0(lVar7);
  FUN_18059dc80();
  param_5 = uStack_1d0;
  if (lVar7 == 0) goto code_r0x0001805c3baa;
  goto code_r0x0001805c3750;
code_r0x0001805c3940:
  for (plVar22 = (longlong *)plVar12[0x11]; plVar22 != plVar12 + 10;
      plVar22 = (longlong *)plVar22[7]) {
    lVar15 = 0;
    while (lVar20 = lVar15 + 1, *(char *)(plVar22[4] + 0x10 + lVar15) == (&UNK_1807d1d64)[lVar15]) {
      lVar15 = lVar20;
      if (lVar20 == 6) {
        if (plVar22[5] == -0x10) goto code_r0x0001805c3ab5;
        uStack_1d4 = atoi();
        lVar15 = FUN_1805a2b50();
        if (uVar19 == 0xaaaaaaaaaaaaaa9) {
          __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
          pcVar1 = (code *)swi(3);
          (*pcVar1)();
          return;
        }
        uVar19 = uVar19 + 1;
        *(longlong *)(uVar11 + 8) = lVar15;
        **(longlong **)(lVar15 + 8) = lVar15;
        uStack_140 = uVar19;
        goto code_r0x0001805c39ce;
      }
    }
  }
code_r0x0001805c3ab5:
  cVar3 = FUN_18057a5b0(4);
  if (cVar3 == '\0') goto code_r0x0001805c3b90;
  uVar6 = FUN_18057a310();
  puStack_1e0 = &UNK_1807d1d64;
  uStack_1e8 = 0x162;
  puVar21 = &UNK_1807d1f00;
  goto code_r0x0001805c3b7a;
  while (lVar15 = (**(code **)(*plVar12 + 0x30))(plVar12), lVar15 == 0) {
code_r0x0001805c39ce:
    plVar12 = (longlong *)plVar12[9];
    if (plVar12 == (longlong *)0x0) goto code_r0x0001805c39fa;
  }
  plVar12 = (longlong *)(**(code **)(*plVar12 + 0x30))();
  if (plVar12 == (longlong *)0x0) goto code_r0x0001805c39fa;
  goto code_r0x0001805c3940;
code_r0x0001805c3e16:
  if (lVar15 == lVar8 + 0x50) goto code_r0x0001805c40e1;
  iVar4 = func_0x0001807466d6(*(longlong *)(lVar15 + 0x20) + 0x10,&UNK_1807d1f98);
  if (iVar4 == 0) goto code_r0x0001805c3e39;
  lVar15 = *(longlong *)(lVar15 + 0x38);
  goto code_r0x0001805c3e16;
code_r0x0001805c3e39:
  if (*(longlong *)(lVar15 + 0x28) == -0x10) {
code_r0x0001805c40e1:
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 == '\0') goto code_r0x0001805c42e7;
    uVar6 = FUN_18057a310();
    puStack_1e0 = &UNK_1807d1f98;
    uStack_1e8 = 0x1b3;
    puVar21 = &UNK_1807d1e28;
    goto code_r0x0001805c42ce;
  }
  uStack_1a4 = atoi();
  puVar2 = puStack_138;
  uStack_1a8 = uVar5;
  lVar15 = FUN_1805a51c0();
  if (lStack_130 == 0x2e8ba2e8ba2e8b9) {
    __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
    pcVar1 = (code *)swi(3);
    (*pcVar1)();
    return;
  }
  lStack_130 = lStack_130 + 1;
  puVar2[1] = lVar15;
  **(longlong **)(lVar15 + 8) = lVar15;
  lVar8 = FUN_1806ac7a0(lVar8);
  if (lVar8 == 0) goto code_r0x0001805c3ec0;
  goto code_r0x0001805c3dc0;
code_r0x0001805c36be:
  lVar8 = 0;
  for (plVar12 = *(longlong **)(lVar7 + 0x48); plVar12 != (longlong *)0x0;
      plVar12 = (longlong *)plVar12[9]) {
    lVar7 = (**(code **)(*plVar12 + 0x30))(plVar12);
    if (lVar7 != 0) {
      lVar8 = (**(code **)(*plVar12 + 0x30))(plVar12);
      if (lVar8 != 0) {
        uStack_1d8 = 0;
        plVar12 = *(longlong **)(lVar8 + 0x28);
        goto joined_r0x0001805c370c;
      }
      break;
    }
  }
code_r0x0001805c3baa:
  lVar7 = FUN_1806ac7a0(lVar8);
  if (lVar7 != 0) {
    uStack_140 = 0xf;
    uStack_148 = 0;
    uStack_158 = uStack_158 & 0xffffffffffffff00;
    FUN_180577de0(&uStack_158,&UNK_1807c90ad,0);
    for (lVar8 = FUN_1806ac680(lVar7); lVar8 != 0; lVar8 = FUN_1806ac7a0(lVar8)) {
      lVar15 = *(longlong *)(lVar8 + 0x88);
      while( true ) {
        if (lVar15 == lVar8 + 0x50) goto code_r0x0001805c3cad;
        iVar4 = func_0x0001807466d6(*(longlong *)(lVar15 + 0x20) + 0x10,&UNK_1807d1ef0);
        if (iVar4 == 0) break;
        lVar15 = *(longlong *)(lVar15 + 0x38);
      }
      if (*(longlong *)(lVar15 + 0x28) == -0x10) {
code_r0x0001805c3cad:
        cVar3 = FUN_18057a5b0(4);
        if (cVar3 != '\0') {
          uVar6 = FUN_18057a310();
          puStack_1e0 = &UNK_1807d1ef0;
          uStack_1e8 = 0x17c;
          FUN_18057a4b0(uVar6,4,&UNK_1807d1eb0,&UNK_1807d1be8);
        }
        if (0xf < uStack_140) {
          __3_YAXPEAX_Z(uStack_158);
        }
        goto code_r0x0001805c4333;
      }
      puVar13 = (ulonglong *)FUN_1806ab400(&puStack_138);
      if (&uStack_158 != puVar13) {
        if (0xf < uStack_140) {
          __3_YAXPEAX_Z(uStack_158);
        }
        uStack_140 = 0xf;
        uStack_148 = 0;
        uStack_158 = uStack_158 & 0xffffffffffffff00;
        FUN_180581c90(&uStack_158,puVar13);
      }
      if (0xf < uStack_120) {
        __3_YAXPEAX_Z(puStack_138);
      }
      FUN_18059f1d0(param_5,&uStack_158);
    }
    if (0xf < uStack_140) {
      __3_YAXPEAX_Z(uStack_158);
    }
  }
  lVar7 = FUN_1806ac7a0(lVar7);
  if (lVar7 != 0) {
    uStack_1d8 = 0;
    lVar7 = FUN_1806ac680(lVar7);
    uVar6 = uStack_1c8;
    while (lVar7 != 0) {
      FUN_1805c4360(&puStack_138);
      lVar8 = func_0x0001806ac9c0(lVar7,&UNK_1807d1d64);
      if (lVar8 == 0) {
        cVar3 = FUN_18057a5b0(4);
        if (cVar3 != '\0') {
          uVar6 = FUN_18057a310();
          puStack_1e0 = &UNK_1807d1d64;
          uStack_1e8 = 0x197;
          puVar21 = &UNK_1807d1da8;
code_r0x0001805c42ce:
          FUN_18057a4b0(uVar6,4,puVar21,&UNK_1807d1be8);
        }
code_r0x0001805c42e7:
        FUN_1805a4e40(&puStack_138);
        break;
      }
      uStack_1d8 = atoi(lVar8);
      lVar8 = FUN_1806ac6c0(lVar7,&UNK_1807d1ea0);
      if (lVar8 == 0) {
        cVar3 = FUN_18057a5b0(4);
        if (cVar3 != '\0') {
          uVar6 = FUN_18057a310();
          puStack_1e0 = &UNK_1807d1ea0;
          uStack_1e8 = 0x19f;
code_r0x0001805c4285:
          FUN_18057a4b0(uVar6,4,&UNK_1807d1e60,&UNK_1807d1be8);
        }
        goto code_r0x0001805c42e7;
      }
      lVar8 = FUN_1806ac680(lVar8);
      if (lVar8 != 0) {
code_r0x0001805c3dc0:
        for (lVar15 = *(longlong *)(lVar8 + 0x88); lVar15 != lVar8 + 0x50;
            lVar15 = *(longlong *)(lVar15 + 0x38)) {
          lVar20 = 0;
          while (lVar14 = lVar20 + 1,
                *(char *)(*(longlong *)(lVar15 + 0x20) + 0x10 + lVar20) == (&UNK_1807d1d64)[lVar20])
          {
            lVar20 = lVar14;
            if (lVar14 == 6) {
              if (*(longlong *)(lVar15 + 0x28) == -0x10) goto code_r0x0001805c4111;
              uVar5 = atoi();
              lVar15 = *(longlong *)(lVar8 + 0x88);
              goto code_r0x0001805c3e16;
            }
          }
        }
code_r0x0001805c4111:
        cVar3 = FUN_18057a5b0(4);
        if (cVar3 == '\0') goto code_r0x0001805c42e7;
        uVar6 = FUN_18057a310();
        puStack_1e0 = &UNK_1807d1d64;
        uStack_1e8 = 0x1ab;
        puVar21 = &UNK_1807d1e28;
        goto code_r0x0001805c42ce;
      }
code_r0x0001805c3ec0:
      lVar8 = FUN_1806ac6c0(lVar7,&UNK_1807d1f88);
      if (lVar8 == 0) {
        cVar3 = FUN_18057a5b0(4);
        if (cVar3 != '\0') {
          uVar6 = FUN_18057a310();
          puStack_1e0 = &UNK_1807d1f88;
          uStack_1e8 = 0x1c3;
          goto code_r0x0001805c4285;
        }
        goto code_r0x0001805c42e7;
      }
      for (lVar8 = FUN_1806ac680(lVar8); lVar8 != 0; lVar8 = FUN_1806ac7a0(lVar8)) {
        lVar15 = func_0x0001806ac9c0(lVar8,&UNK_1807d1d64);
        if (lVar15 == 0) {
          cVar3 = FUN_18057a5b0(4);
          if (cVar3 == '\0') goto code_r0x0001805c42e7;
          uVar6 = FUN_18057a310();
          puStack_1e0 = &UNK_1807d1d64;
          uStack_1e8 = 0x1cf;
          puVar21 = &UNK_1807d1f50;
          goto code_r0x0001805c42ce;
        }
        uVar5 = atoi(lVar15);
        lVar15 = func_0x0001806ac9c0(lVar8,&UNK_1807d1f98);
        if (lVar15 == 0) {
          cVar3 = FUN_18057a5b0(4);
          if (cVar3 == '\0') goto code_r0x0001805c42e7;
          uVar6 = FUN_18057a310();
          puStack_1e0 = &UNK_1807d1f98;
          uStack_1e8 = 0x1d7;
          puVar21 = &UNK_1807d1f50;
          goto code_r0x0001805c42ce;
        }
        uStack_1a4 = atoi(lVar15);
        puVar2 = puStack_128;
        uStack_1a8 = uVar5;
        lVar15 = FUN_1805a51c0();
        if (uStack_120 == 0x2e8ba2e8ba2e8b9) {
          __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
          pcVar1 = (code *)swi(3);
          (*pcVar1)();
          return;
        }
        uStack_120 = uStack_120 + 1;
        puVar2[1] = lVar15;
        **(longlong **)(lVar15 + 8) = lVar15;
      }
      lVar8 = FUN_1806ac6c0(lVar7,&UNK_1807d1f40);
      if (lVar8 == 0) {
        cVar3 = FUN_18057a5b0(4);
        if (cVar3 != '\0') {
          uVar6 = FUN_18057a310();
          puStack_1e0 = &UNK_1807d1f40;
          uStack_1e8 = 0x1e7;
          goto code_r0x0001805c4285;
        }
        goto code_r0x0001805c42e7;
      }
      for (lVar8 = FUN_1806ac680(lVar8); lVar8 != 0; lVar8 = FUN_1806ac7a0(lVar8)) {
        lVar15 = func_0x0001806ac9c0(lVar8,&UNK_1807d1d64);
        if (lVar15 == 0) {
          cVar3 = FUN_18057a5b0(4);
          if (cVar3 == '\0') goto code_r0x0001805c42e7;
          uVar6 = FUN_18057a310();
          puStack_1e0 = &UNK_1807d1d64;
          uStack_1e8 = 499;
          puVar21 = &UNK_1807d1f00;
          goto code_r0x0001805c42ce;
        }
        uVar5 = atoi(lVar15);
        lVar15 = func_0x0001806ac9c0(lVar8,&UNK_1807d1f98);
        if (lVar15 == 0) {
          cVar3 = FUN_18057a5b0(4);
          if (cVar3 == '\0') goto code_r0x0001805c42e7;
          uVar6 = FUN_18057a310();
          puStack_1e0 = &UNK_1807d1f98;
          uStack_1e8 = 0x1fb;
          puVar21 = &UNK_1807d1f00;
          goto code_r0x0001805c42ce;
        }
        uStack_1a4 = atoi(lVar15);
        puVar2 = puStack_118;
        uStack_1a8 = uVar5;
        lVar15 = FUN_1805a51c0();
        if (lStack_110 == 0x2e8ba2e8ba2e8b9) {
          __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
          pcVar1 = (code *)swi(3);
          (*pcVar1)();
          return;
        }
        lStack_110 = lStack_110 + 1;
        puVar2[1] = lVar15;
        **(longlong **)(lVar15 + 8) = lVar15;
      }
      ppuVar16 = (undefined8 **)FUN_1805d2320(uVar6,&uStack_1d8);
      if (ppuVar16 != &puStack_138) {
        FUN_1805d2440(ppuVar16,*puStack_138,puStack_138);
      }
      if (ppuVar16 + 2 != &puStack_128) {
        FUN_1805d2440(ppuVar16 + 2,*puStack_128,puStack_128);
      }
      if (ppuVar16 + 4 != &puStack_118) {
        FUN_1805d2440(ppuVar16 + 4,*puStack_118,puStack_118);
      }
      lVar7 = FUN_1806ac7a0(lVar7);
      FUN_1805a4e40(&puStack_138);
    }
  }
code_r0x0001805c4333:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_208);
  return;
}

