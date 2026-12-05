
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805cd510(undefined8 param_1,longlong param_2,longlong *param_3)

{
  longlong *plVar1;
  code *pcVar2;
  char cVar3;
  undefined4 uVar4;
  int iVar5;
  undefined8 uVar6;
  longlong lVar7;
  undefined1 *puVar8;
  longlong lVar9;
  longlong lVar10;
  longlong lVar11;
  char *pcVar12;
  longlong lVar13;
  longlong lVar14;
  undefined1 auStack_168 [32];
  undefined4 uStack_148;
  undefined *puStack_140;
  undefined8 uStack_138;
  undefined8 auStack_130 [3];
  ulonglong uStack_118;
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
  
  uStack_138 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_168;
  if (param_2 == 0) {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar6 = FUN_18057a310();
      uStack_148 = 0xd92;
      FUN_18057a4b0(uVar6,4,&UNK_1807d36e8,&UNK_1807d3ac0);
    }
  }
  else {
    lVar7 = FUN_1806ac6c0(param_2,&UNK_1807d38e8);
    if (lVar7 == 0) {
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 != '\0') {
        uVar6 = FUN_18057a310();
        uStack_148 = 0xd99;
        FUN_18057a4b0(uVar6,4,&UNK_1807d36c8,&UNK_1807d3ac0);
      }
    }
    else {
      for (plVar1 = *(longlong **)(lVar7 + 0x28); plVar1 != (longlong *)0x0;
          plVar1 = (longlong *)plVar1[9]) {
        lVar7 = (**(code **)(*plVar1 + 0x30))(plVar1);
        if (lVar7 != 0) {
          lVar7 = (**(code **)(*plVar1 + 0x30))(plVar1);
          if (lVar7 != 0) {
            lVar14 = 0;
            goto code_r0x0001805cd640;
          }
          break;
        }
      }
    }
  }
code_r0x0001805cdd89:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_168);
  return;
code_r0x0001805cd640:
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
  lVar13 = lVar7 + 0x50;
  for (lVar10 = *(longlong *)(lVar7 + 0x88); lVar10 != lVar13; lVar10 = *(longlong *)(lVar10 + 0x38)
      ) {
    lVar9 = lVar14;
    while (lVar11 = lVar9 + 1,
          *(char *)(*(longlong *)(lVar10 + 0x20) + 0x10 + lVar9) == (&UNK_1807d1d64)[lVar9]) {
      lVar9 = lVar11;
      if (lVar11 == 6) {
        if (*(longlong *)(lVar10 + 0x28) == -0x10) goto code_r0x0001805cdd33;
        uStack_f4 = atoi();
        lVar10 = *(longlong *)(lVar7 + 0x88);
        goto code_r0x0001805cd782;
      }
    }
  }
code_r0x0001805cdd33:
  cVar3 = FUN_18057a5b0(4);
  if (cVar3 != '\0') {
    uVar6 = FUN_18057a310();
    puStack_140 = &UNK_1807d1d64;
    uStack_148 = 0xdab;
    goto code_r0x0001805cdd5d;
  }
  goto code_r0x0001805cdd76;
code_r0x0001805cd782:
  if (lVar10 == lVar13) goto code_r0x0001805cdd0e;
  lVar9 = lVar14;
  while (lVar11 = lVar9 + 1,
        *(char *)(*(longlong *)(lVar10 + 0x20) + 0x10 + lVar9) == (&UNK_1807d1d1c)[lVar9]) {
    lVar9 = lVar11;
    if (lVar11 == 5) {
      if (*(longlong *)(lVar10 + 0x28) == -0x10) goto code_r0x0001805cdd0e;
      puVar8 = (undefined1 *)FUN_1806ab400(auStack_130);
      if (&uStack_f0 != puVar8) {
        if (0xf < uStack_d8) {
          __3_YAXPEAX_Z(CONCAT71(uStack_ef,uStack_f0));
        }
        uStack_d8 = 0xf;
        uStack_e0 = 0;
        uStack_f0 = 0;
        FUN_180581c90(&uStack_f0,puVar8);
      }
      if (0xf < uStack_118) {
        __3_YAXPEAX_Z(auStack_130[0]);
      }
      lVar10 = *(longlong *)(lVar7 + 0x88);
      goto code_r0x0001805cd821;
    }
  }
  lVar10 = *(longlong *)(lVar10 + 0x38);
  goto code_r0x0001805cd782;
code_r0x0001805cdd0e:
  cVar3 = FUN_18057a5b0(4);
  if (cVar3 == '\0') goto code_r0x0001805cdd76;
  uVar6 = FUN_18057a310();
  puStack_140 = &UNK_1807d1d1c;
  uStack_148 = 0xdb3;
  goto code_r0x0001805cdd5d;
code_r0x0001805cd821:
  if (lVar10 == lVar13) goto code_r0x0001805cdce9;
  lVar9 = lVar14;
  while (lVar11 = lVar9 + 1,
        *(char *)(*(longlong *)(lVar10 + 0x20) + 0x10 + lVar9) == (&UNK_1807d1d14)[lVar9]) {
    lVar9 = lVar11;
    if (lVar11 == 5) {
      if (*(longlong *)(lVar10 + 0x28) == -0x10) goto code_r0x0001805cdce9;
      uVar4 = atoi();
      uStack_108 = CONCAT44(uStack_108._4_4_,uVar4);
      lVar10 = *(longlong *)(lVar7 + 0x88);
      goto code_r0x0001805cd869;
    }
  }
  lVar10 = *(longlong *)(lVar10 + 0x38);
  goto code_r0x0001805cd821;
code_r0x0001805cdce9:
  cVar3 = FUN_18057a5b0(4);
  if (cVar3 == '\0') goto code_r0x0001805cdd76;
  uVar6 = FUN_18057a310();
  puStack_140 = &UNK_1807d1d14;
  uStack_148 = 0xdbc;
  goto code_r0x0001805cdd5d;
code_r0x0001805cd869:
  if (lVar10 == lVar13) goto code_r0x0001805cdcc0;
  lVar9 = lVar14;
  while (lVar11 = lVar9 + 1,
        *(char *)(*(longlong *)(lVar10 + 0x20) + 0x10 + lVar9) == (&UNK_1807d1da0)[lVar9]) {
    lVar9 = lVar11;
    if (lVar11 == 8) {
      if (*(longlong *)(lVar10 + 0x28) == -0x10) goto code_r0x0001805cdcc0;
      uVar4 = atoi();
      uStack_108 = CONCAT44(uVar4,(undefined4)uStack_108);
      lVar10 = *(longlong *)(lVar7 + 0x88);
      goto code_r0x0001805cd8b9;
    }
  }
  lVar10 = *(longlong *)(lVar10 + 0x38);
  goto code_r0x0001805cd869;
code_r0x0001805cdcc0:
  cVar3 = FUN_18057a5b0(4);
  if (cVar3 == '\0') goto code_r0x0001805cdd76;
  uVar6 = FUN_18057a310();
  puStack_140 = &UNK_1807d1da0;
  uStack_148 = 0xdc5;
  goto code_r0x0001805cdd5d;
code_r0x0001805cd8b9:
  if (lVar10 == lVar13) goto code_r0x0001805cdc8d;
  iVar5 = func_0x0001807466d6(*(longlong *)(lVar10 + 0x20) + 0x10,&UNK_1807d1d90);
  if (iVar5 == 0) goto code_r0x0001805cd8e0;
  lVar10 = *(longlong *)(lVar10 + 0x38);
  goto code_r0x0001805cd8b9;
code_r0x0001805cd8e0:
  pcVar12 = (char *)(*(longlong *)(lVar10 + 0x28) + 0x10);
  if (pcVar12 == (char *)0x0) {
code_r0x0001805cdc8d:
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 == '\0') goto code_r0x0001805cdd76;
    uVar6 = FUN_18057a310();
    puStack_140 = &UNK_1807d1d90;
    uStack_148 = 0xdcd;
  }
  else {
    lVar10 = lVar14;
    if (*pcVar12 != '\0') {
      lVar10 = -1;
      do {
        lVar10 = lVar10 + 1;
      } while (pcVar12[lVar10] != '\0');
    }
    FUN_180577de0(auStack_b0,pcVar12,lVar10);
    lVar10 = *(longlong *)(lVar7 + 0x88);
    while( true ) {
      if (lVar10 == lVar13) goto code_r0x0001805cdc5a;
      iVar5 = func_0x0001807466d6(*(longlong *)(lVar10 + 0x20) + 0x10,&UNK_1807d1d80);
      if (iVar5 == 0) break;
      lVar10 = *(longlong *)(lVar10 + 0x38);
    }
    if (*(longlong *)(lVar10 + 0x28) == -0x10) {
code_r0x0001805cdc5a:
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 == '\0') goto code_r0x0001805cdd76;
      uVar6 = FUN_18057a310();
      puStack_140 = &UNK_1807d1d80;
      uStack_148 = 0xdd5;
    }
    else {
      puVar8 = (undefined1 *)FUN_1806ab400(auStack_130);
      if (&uStack_90 != puVar8) {
        if (0xf < uStack_78) {
          __3_YAXPEAX_Z(CONCAT71(uStack_8f,uStack_90));
        }
        uStack_78 = 0xf;
        uStack_80 = 0;
        uStack_90 = 0;
        FUN_180581c90(&uStack_90,puVar8);
      }
      if (0xf < uStack_118) {
        __3_YAXPEAX_Z(auStack_130[0]);
      }
      lVar10 = *(longlong *)(lVar7 + 0x88);
      while( true ) {
        if (lVar10 == lVar13) goto code_r0x0001805cdc27;
        iVar5 = func_0x0001807466d6(*(longlong *)(lVar10 + 0x20) + 0x10,&UNK_1807d1d70);
        if (iVar5 == 0) break;
        lVar10 = *(longlong *)(lVar10 + 0x38);
      }
      if (*(longlong *)(lVar10 + 0x28) != -0x10) {
        puVar8 = (undefined1 *)FUN_1806ab400(auStack_130);
        if (&uStack_d0 != puVar8) {
          if (0xf < uStack_b8) {
            __3_YAXPEAX_Z(CONCAT71(uStack_cf,uStack_d0));
          }
          uStack_b8 = 0xf;
          uStack_c0 = 0;
          uStack_d0 = 0;
          FUN_180581c90(&uStack_d0,puVar8);
        }
        if (0xf < uStack_118) {
          __3_YAXPEAX_Z(auStack_130[0]);
        }
        for (lVar10 = *(longlong *)(lVar7 + 0x88); lVar10 != lVar13;
            lVar10 = *(longlong *)(lVar10 + 0x38)) {
          iVar5 = func_0x0001807466d6(*(longlong *)(lVar10 + 0x20) + 0x10,&UNK_1807d1e00);
          if (iVar5 == 0) {
            if (*(longlong *)(lVar10 + 0x28) != -0x10) {
              uStack_fc = atoi();
              goto code_r0x0001805cda81;
            }
            break;
          }
        }
        uStack_fc = 1;
code_r0x0001805cda81:
        for (lVar10 = *(longlong *)(lVar7 + 0x88); lVar10 != lVar13;
            lVar10 = *(longlong *)(lVar10 + 0x38)) {
          iVar5 = func_0x0001807466d6(*(longlong *)(lVar10 + 0x20) + 0x10,&UNK_1807d1df0);
          if (iVar5 == 0) {
            if (*(longlong *)(lVar10 + 0x28) != -0x10) {
              uStack_f8 = atoi();
              goto code_r0x0001805cdad1;
            }
            break;
          }
        }
        uStack_f8 = 1;
code_r0x0001805cdad1:
        for (lVar10 = *(longlong *)(lVar7 + 0x88); lVar10 != lVar13;
            lVar10 = *(longlong *)(lVar10 + 0x38)) {
          lVar9 = lVar14;
          while (lVar11 = lVar9 + 1,
                *(char *)(*(longlong *)(lVar10 + 0x20) + 0x10 + lVar9) == (&UNK_1807d1de8)[lVar9]) {
            lVar9 = lVar11;
            if (lVar11 == 5) {
              pcVar12 = (char *)(*(longlong *)(lVar10 + 0x28) + 0x10);
              if (pcVar12 != (char *)0x0) {
                lVar13 = lVar14;
                if (*pcVar12 != '\0') {
                  lVar13 = -1;
                  do {
                    lVar13 = lVar13 + 1;
                  } while (pcVar12[lVar13] != '\0');
                }
                FUN_180577de0(&uStack_70,pcVar12,lVar13);
                goto code_r0x0001805cdb81;
              }
              goto code_r0x0001805cdb2b;
            }
          }
        }
code_r0x0001805cdb2b:
        puVar8 = (undefined1 *)FUN_18058c670(auStack_130);
        if (&uStack_70 != puVar8) {
          if (0xf < uStack_58) {
            __3_YAXPEAX_Z(CONCAT71(uStack_6f,uStack_70));
          }
          uStack_58 = 0xf;
          uStack_60 = 0;
          uStack_70 = 0;
          FUN_180581c90(&uStack_70,puVar8);
        }
        if (0xf < uStack_118) {
          __3_YAXPEAX_Z(auStack_130[0]);
        }
code_r0x0001805cdb81:
        lVar13 = *param_3;
        lVar10 = FUN_1805a3050();
        if (param_3[1] == 0x147ae147ae147ad) {
          __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
          pcVar2 = (code *)swi(3);
          (*pcVar2)();
          return;
        }
        param_3[1] = param_3[1] + 1;
        *(longlong *)(lVar13 + 8) = lVar10;
        **(longlong **)(lVar10 + 8) = lVar10;
        for (plVar1 = *(longlong **)(lVar7 + 0x48); lVar7 = lVar14, plVar1 != (longlong *)0x0;
            plVar1 = (longlong *)plVar1[9]) {
          lVar7 = (**(code **)(*plVar1 + 0x30))(plVar1);
          if (lVar7 != 0) {
            lVar7 = (**(code **)(*plVar1 + 0x30))(plVar1);
            break;
          }
        }
        FUN_18059dba0(&uStack_108);
        if (lVar7 == 0) goto code_r0x0001805cdd89;
        goto code_r0x0001805cd640;
      }
code_r0x0001805cdc27:
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 == '\0') goto code_r0x0001805cdd76;
      uVar6 = FUN_18057a310();
      puStack_140 = &UNK_1807d1d70;
      uStack_148 = 0xdde;
    }
  }
code_r0x0001805cdd5d:
  FUN_18057a4b0(uVar6,4,&UNK_1807d1d28,&UNK_1807d3ac0);
code_r0x0001805cdd76:
  FUN_18059dba0(&uStack_108);
  goto code_r0x0001805cdd89;
}

