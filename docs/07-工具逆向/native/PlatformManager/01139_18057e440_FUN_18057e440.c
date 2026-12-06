
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18057e440(undefined8 param_1,undefined1 *param_2,longlong param_3,int *param_4,int *param_5
                  )

{
  int *piVar1;
  char cVar2;
  int iVar3;
  char cVar4;
  int iVar5;
  int iVar6;
  undefined2 *puVar7;
  undefined8 uVar8;
  longlong lVar9;
  longlong lVar10;
  longlong lVar11;
  char *pcVar12;
  longlong lVar13;
  int *piVar14;
  undefined1 *puVar15;
  int *piVar16;
  longlong *plVar17;
  int iVar18;
  ulonglong uVar19;
  ulonglong uVar20;
  ulonglong uVar21;
  int *piVar22;
  undefined4 uVar23;
  undefined1 auStack_2c8 [32];
  undefined8 uStack_2a8;
  undefined1 *puStack_2a0;
  undefined8 uStack_298;
  undefined4 uStack_290;
  int iStack_288;
  int iStack_284;
  longlong lStack_280;
  int *piStack_278;
  int *piStack_270;
  longlong lStack_268;
  int *piStack_258;
  longlong lStack_248;
  undefined8 uStack_240;
  char cStack_238;
  undefined7 uStack_237;
  undefined8 uStack_228;
  ulonglong uStack_220;
  undefined2 uStack_218;
  undefined6 uStack_216;
  undefined8 uStack_208;
  ulonglong uStack_200;
  undefined1 uStack_1f8;
  undefined7 uStack_1f7;
  undefined8 uStack_1e8;
  ulonglong uStack_1e0;
  int aiStack_1d8 [4];
  undefined8 auStack_1c8 [3];
  ulonglong uStack_1b0;
  undefined1 auStack_1a8 [32];
  longlong lStack_188;
  char acStack_148 [272];
  ulonglong uStack_38;
  
  uStack_240 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_2c8;
  piStack_270 = param_5;
  piStack_258 = param_5;
  piStack_278 = param_4;
  lStack_268 = param_3;
  if (((param_2 == (undefined1 *)0x0) || (param_4 == (int *)0x0)) || (param_5 == (int *)0x0))
  goto code_r0x00018057ed97;
  iVar18 = 0;
  iStack_288 = 0;
  if (*param_4 < 1) goto code_r0x00018057ed97;
  func_0x000180746610(param_5,0,0x1198);
  uStack_200 = 7;
  uStack_208 = 0;
  uStack_218 = 0;
  uVar23 = FUN_180582c10(&uStack_218,&UNK_1807c92c0,0);
  puVar7 = (undefined2 *)FUN_18057b460(uVar23,&uStack_1f8,param_2);
  if (&uStack_218 != puVar7) {
    if (7 < uStack_200) {
      __3_YAXPEAX_Z(CONCAT62(uStack_216,uStack_218));
    }
    uStack_200 = 7;
    uStack_208 = 0;
    uStack_218 = 0;
    FUN_180582320(&uStack_218,puVar7);
  }
  if (7 < uStack_1e0) {
    __3_YAXPEAX_Z(CONCAT71(uStack_1f7,uStack_1f8));
  }
  puVar7 = &uStack_218;
  if (7 < uStack_200) {
    puVar7 = (undefined2 *)CONCAT62(uStack_216,uStack_218);
  }
  iVar5 = _waccess(puVar7,0);
  if (iVar5 == -1) {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar23 = GetLastError();
      uVar8 = FUN_18057a310();
      uStack_298 = CONCAT44(uStack_298._4_4_,uVar23);
      uStack_2a8 = CONCAT44(uStack_2a8._4_4_,0xc12);
      puStack_2a0 = param_2;
      FUN_18057a4b0(uVar8,4,&UNK_1807c9950,&UNK_1807c9928);
    }
    if (7 < uStack_200) {
      __3_YAXPEAX_Z(CONCAT62(uStack_216,uStack_218));
    }
    goto code_r0x00018057ed97;
  }
  lVar9 = func_0x000180745d3c(0x40000,0x180878bb9);
  lStack_248 = lVar9;
  if (lVar9 == 0) {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar8 = FUN_18057a310();
      uStack_2a8 = CONCAT44(uStack_2a8._4_4_,0xc19);
      FUN_18057a4b0(uVar8,4,&UNK_1807c9978,&UNK_1807c9928);
    }
    if (7 < uStack_200) {
      __3_YAXPEAX_Z(CONCAT62(uStack_216,uStack_218));
    }
    goto code_r0x00018057ed97;
  }
  func_0x000180746610(lVar9,0,0x40000);
  puVar7 = &uStack_218;
  if (7 < uStack_200) {
    puVar7 = (undefined2 *)CONCAT62(uStack_216,uStack_218);
  }
  lVar10 = func_0x000180736bd0(puVar7);
  lStack_280 = lVar10;
  if (lVar10 == 0) {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar23 = GetLastError();
      uVar8 = FUN_18057a310();
      uStack_298 = CONCAT44(uStack_298._4_4_,uVar23);
      uStack_2a8 = CONCAT44(uStack_2a8._4_4_,0xc28);
      puStack_2a0 = param_2;
      FUN_18057a4b0(uVar8,4,&UNK_1807c99a0,&UNK_1807c9928);
      lVar10 = lStack_280;
    }
code_r0x00018057ed09:
    iVar5 = -0x1ffffdfc;
    iStack_288 = iVar5;
  }
  else {
    iVar5 = func_0x000180736a70(lVar10,aiStack_1d8);
    if (iVar5 != 0) {
      cVar4 = FUN_18057a5b0(4);
      if (cVar4 != '\0') {
        uVar23 = GetLastError();
        uVar8 = FUN_18057a310();
        puStack_2a0 = (undefined1 *)CONCAT44(puStack_2a0._4_4_,uVar23);
        uStack_2a8 = CONCAT44(uStack_2a8._4_4_,0xc30);
        FUN_18057a4b0(uVar8,4,&UNK_1807c99c8,&UNK_1807c9928);
        lVar10 = lStack_280;
      }
      goto code_r0x00018057ed09;
    }
    while( true ) {
      uVar19 = 0;
      iVar5 = iStack_288;
      iStack_284 = iVar18;
      if ((aiStack_1d8[0] <= iVar18) || (iStack_288 != 0)) goto code_r0x00018057ed12;
      acStack_148[0] = '\0';
      func_0x000180746610(acStack_148 + 1,0,0x103);
      uStack_290 = 0;
      uStack_298 = 0;
      puStack_2a0 = (undefined1 *)((ulonglong)puStack_2a0 & 0xffffffff00000000);
      uStack_2a8 = 0;
      iVar18 = FUN_180736a20(lVar10,auStack_1a8,acStack_148,0x104);
      if (iVar18 != 0) break;
      if (param_3 == 0) {
        lVar13 = 0;
      }
      else {
        lVar11 = -1;
        do {
          lVar11 = lVar11 + 1;
        } while (*(char *)(param_3 + lVar11) != '\0');
        lVar13 = param_3;
        if (lVar11 == 0) {
          lVar13 = 0;
        }
      }
      iVar5 = FUN_180736f40(lVar10,lVar13);
      uStack_1e0 = 0xf;
      uStack_1e8 = 0;
      uStack_1f8 = 0;
      uVar21 = uVar19;
      if (acStack_148[0] != '\0') {
        uVar20 = 0xffffffffffffffff;
        do {
          lVar11 = uVar20 + 1;
          uVar21 = uVar20 + 1;
          uVar20 = uVar20 + 1;
        } while (acStack_148[lVar11] != '\0');
      }
      iStack_288 = iVar5;
      FUN_180577de0(&uStack_1f8,acStack_148,uVar21);
      uStack_220 = 0xf;
      uStack_228 = 0;
      cStack_238 = '\0';
      FUN_180577de0(&cStack_238,&UNK_1807c90ad,0);
      lVar11 = FUN_180581560(&uStack_1f8,0x5c,0xffffffffffffffff);
      if ((lVar11 == -1) &&
         (lVar11 = FUN_180581560(&uStack_1f8,0x2f,0xffffffffffffffff), lVar11 == -1)) {
        cVar4 = FUN_18057a5b0(4);
        if (cVar4 != '\0') {
          puVar15 = &uStack_1f8;
          if (0xf < uStack_1e0) {
            puVar15 = (undefined1 *)CONCAT71(uStack_1f7,uStack_1f8);
          }
          uVar8 = FUN_18057a310();
          uStack_2a8 = CONCAT44(uStack_2a8._4_4_,0xc5c);
          puStack_2a0 = puVar15;
          FUN_18057a4b0(uVar8,4,&UNK_1807c9a38,&UNK_1807c9928);
          lVar10 = lStack_280;
        }
        if (0xf < uStack_220) {
          __3_YAXPEAX_Z(CONCAT71(uStack_237,cStack_238));
        }
        uStack_220 = 0xf;
        uStack_228 = 0;
        cStack_238 = '\0';
        if (0xf < uStack_1e0) {
          __3_YAXPEAX_Z(CONCAT71(uStack_1f7,uStack_1f8));
        }
      }
      else {
        pcVar12 = (char *)FUN_1805815f0(&uStack_1f8,auStack_1c8,lVar11 + 1,0xffffffffffffffff);
        if (&cStack_238 != pcVar12) {
          if (0xf < uStack_220) {
            __3_YAXPEAX_Z(CONCAT71(uStack_237,cStack_238));
          }
          uStack_220 = 0xf;
          uStack_228 = 0;
          cStack_238 = '\0';
          FUN_180581c90(&cStack_238);
        }
        if (0xf < uStack_1b0) {
          __3_YAXPEAX_Z(auStack_1c8[0]);
        }
        while( true ) {
          lVar10 = 0;
          iVar18 = (int)uVar19;
          if (*param_4 <= iVar18) break;
          pcVar12 = &cStack_238;
          if (0xf < uStack_220) {
            pcVar12 = (char *)CONCAT71(uStack_237,cStack_238);
          }
          piVar16 = param_4 + (longlong)iVar18 * 0x41 + 1;
          lVar11 = (longlong)piVar16 - (longlong)pcVar12;
          do {
            cVar4 = *pcVar12;
            cVar2 = pcVar12[lVar11];
            if (cVar4 != cVar2) break;
            pcVar12 = pcVar12 + 1;
          } while (cVar2 != '\0');
          piVar22 = param_5;
          if (cVar4 == cVar2) {
            lVar11 = lStack_188 + 1;
            iVar5 = *param_5;
            *(longlong *)(param_5 + (longlong)iVar5 * 0x46 + 4) = lStack_188;
            lVar13 = func_0x000180745d3c(lVar11);
            *(longlong *)(param_5 + (longlong)iVar5 * 0x46 + 2) = lVar13;
            if (lVar13 == 0) {
              cVar4 = FUN_18057a5b0(4);
              if (cVar4 != '\0') {
                uVar8 = FUN_18057a310();
                uStack_2a8 = CONCAT44(uStack_2a8._4_4_,0xc6d);
                FUN_18057a4b0(uVar8,4,&UNK_1807c9a58,&UNK_1807c9928);
              }
              iVar5 = -0x1ffffffd;
              iStack_288 = -0x1ffffffd;
              param_4 = piStack_278;
              param_5 = piStack_270;
              break;
            }
            func_0x000180746610(lVar13,0,lVar11);
            iVar6 = FUN_180737390(lStack_280,lVar9,0x40000);
            param_4 = piStack_278;
            piVar22 = piStack_270;
            while (piStack_278 = param_4, piStack_270 = piVar22, -1 < iVar6) {
              if (iVar6 == 0) goto code_r0x00018057ebbb;
              uVar19 = (ulonglong)iVar6;
              if (uVar19 <= (ulonglong)(lVar11 - lVar10)) {
                func_0x000180746604(*(longlong *)(param_5 + (longlong)iVar5 * 0x46 + 2) + lVar10,
                                    lVar9,uVar19);
              }
              lVar10 = lVar10 + uVar19;
              iVar6 = FUN_180737390(lStack_280,lVar9,0x40000);
              param_4 = piStack_278;
              piVar22 = piStack_270;
            }
            iStack_288 = -0x1ffffdfc;
code_r0x00018057ebbb:
            lVar10 = 2;
            piVar14 = param_5 + (longlong)iVar5 * 0x46 + 6;
            do {
              uVar8 = *(undefined8 *)(piVar16 + 2);
              *(undefined8 *)piVar14 = *(undefined8 *)piVar16;
              *(undefined8 *)(piVar14 + 2) = uVar8;
              uVar8 = *(undefined8 *)(piVar16 + 6);
              *(undefined8 *)(piVar14 + 4) = *(undefined8 *)(piVar16 + 4);
              *(undefined8 *)(piVar14 + 6) = uVar8;
              uVar8 = *(undefined8 *)(piVar16 + 10);
              *(undefined8 *)(piVar14 + 8) = *(undefined8 *)(piVar16 + 8);
              *(undefined8 *)(piVar14 + 10) = uVar8;
              uVar8 = *(undefined8 *)(piVar16 + 0xe);
              *(undefined8 *)(piVar14 + 0xc) = *(undefined8 *)(piVar16 + 0xc);
              *(undefined8 *)(piVar14 + 0xe) = uVar8;
              uVar8 = *(undefined8 *)(piVar16 + 0x12);
              *(undefined8 *)(piVar14 + 0x10) = *(undefined8 *)(piVar16 + 0x10);
              *(undefined8 *)(piVar14 + 0x12) = uVar8;
              uVar8 = *(undefined8 *)(piVar16 + 0x16);
              *(undefined8 *)(piVar14 + 0x14) = *(undefined8 *)(piVar16 + 0x14);
              *(undefined8 *)(piVar14 + 0x16) = uVar8;
              iVar5 = piVar16[0x19];
              iVar6 = piVar16[0x1a];
              iVar3 = piVar16[0x1b];
              piVar14[0x18] = piVar16[0x18];
              piVar14[0x19] = iVar5;
              piVar14[0x1a] = iVar6;
              piVar14[0x1b] = iVar3;
              piVar1 = piVar14 + 0x20;
              uVar8 = *(undefined8 *)(piVar16 + 0x1e);
              *(undefined8 *)(piVar14 + 0x1c) = *(undefined8 *)(piVar16 + 0x1c);
              *(undefined8 *)(piVar14 + 0x1e) = uVar8;
              piVar16 = piVar16 + 0x20;
              lVar10 = lVar10 + -1;
              piVar14 = piVar1;
            } while (lVar10 != 0);
            *piVar1 = *piVar16;
            *piVar22 = *piVar22 + 1;
            iVar5 = iStack_288;
          }
          uVar19 = (ulonglong)(iVar18 + 1);
          param_5 = piVar22;
        }
        lVar10 = lStack_280;
        FUN_180736960(lStack_280);
        FUN_180736b10(lVar10);
        if (iVar5 != 0) {
          if (0xf < uStack_220) {
            __3_YAXPEAX_Z(CONCAT71(uStack_237,cStack_238));
          }
          uStack_220 = 0xf;
          uStack_228 = 0;
          cStack_238 = '\0';
          if (0xf < uStack_1e0) {
            __3_YAXPEAX_Z(CONCAT71(uStack_1f7,uStack_1f8));
          }
          goto code_r0x00018057ed12;
        }
        if (0xf < uStack_220) {
          __3_YAXPEAX_Z(CONCAT71(uStack_237,cStack_238));
        }
        uStack_220 = 0xf;
        uStack_228 = 0;
        cStack_238 = '\0';
        param_3 = lStack_268;
        if (0xf < uStack_1e0) {
          __3_YAXPEAX_Z(CONCAT71(uStack_1f7,uStack_1f8));
          param_3 = lStack_268;
        }
      }
      iVar18 = iStack_284 + 1;
    }
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar23 = GetLastError();
      uVar8 = FUN_18057a310();
      puStack_2a0 = (undefined1 *)CONCAT44(puStack_2a0._4_4_,uVar23);
      uStack_2a8 = CONCAT44(uStack_2a8._4_4_,0xc3d);
      FUN_18057a4b0(uVar8,4,&UNK_1807c9a00,&UNK_1807c9928);
      lVar10 = lStack_280;
    }
    iVar5 = -0x1ffffdff;
    iStack_288 = iVar5;
  }
code_r0x00018057ed12:
  iVar18 = 0;
  FUN_180736910(lVar10);
  if (lVar9 != 0) {
    ___V_YAXPEAX_Z(lVar9);
  }
  if ((iVar5 != 0) && (0 < *param_5)) {
    plVar17 = (longlong *)(param_5 + 2);
    do {
      if (*plVar17 != 0) {
        ___V_YAXPEAX_Z();
        *plVar17 = 0;
      }
      iVar18 = iVar18 + 1;
      plVar17 = plVar17 + 0x23;
    } while (iVar18 < *param_5);
  }
  if (7 < uStack_200) {
    __3_YAXPEAX_Z(CONCAT62(uStack_216,uStack_218));
  }
code_r0x00018057ed97:
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_2c8);
  return;
}

