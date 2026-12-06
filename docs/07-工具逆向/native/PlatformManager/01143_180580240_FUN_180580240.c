
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180580240(undefined8 param_1,longlong param_2,longlong param_3,undefined8 param_4,
                  code *param_5,undefined8 param_6)

{
  char *pcVar1;
  char cVar2;
  int iVar3;
  int iVar4;
  undefined2 *puVar5;
  longlong lVar6;
  longlong lVar7;
  longlong lVar8;
  undefined8 uVar9;
  undefined1 *puVar10;
  ulonglong uVar11;
  undefined1 *puVar12;
  ulonglong uVar13;
  ulonglong uVar14;
  ulonglong uVar15;
  undefined1 auStack_2e8 [32];
  undefined8 uStack_2c8;
  undefined1 *puStack_2c0;
  ulonglong uStack_2b8;
  undefined4 uStack_2b0;
  uint uStack_2a8;
  longlong lStack_2a0;
  longlong lStack_298;
  undefined4 auStack_290 [2];
  longlong lStack_288;
  undefined8 uStack_280;
  code *pcStack_278;
  ulonglong uStack_270;
  undefined8 uStack_268;
  undefined1 uStack_260;
  undefined7 uStack_25f;
  undefined8 uStack_250;
  ulonglong uStack_248;
  undefined2 uStack_240;
  undefined6 uStack_23e;
  undefined8 uStack_230;
  ulonglong uStack_228;
  undefined1 uStack_220;
  undefined7 uStack_21f;
  undefined8 uStack_210;
  ulonglong uStack_208;
  undefined1 uStack_200;
  undefined7 uStack_1ff;
  ulonglong uStack_1f0;
  ulonglong uStack_1e8;
  int aiStack_1e0 [4];
  undefined8 auStack_1d0 [3];
  ulonglong uStack_1b8;
  undefined1 auStack_1a8 [32];
  ulonglong uStack_188;
  char acStack_148 [272];
  ulonglong uStack_38;
  
  uStack_268 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_2e8;
  pcStack_278 = param_5;
  uStack_280 = param_6;
  lStack_288 = param_3;
  if (param_2 != 0) {
    uVar15 = 0;
    uStack_228 = 7;
    uStack_230 = 0;
    uStack_240 = 0;
    FUN_180582c10(&uStack_240,&UNK_1807c92c0,0);
    puVar5 = (undefined2 *)FUN_18057b460();
    if (&uStack_240 != puVar5) {
      if (7 < uStack_228) {
        __3_YAXPEAX_Z(CONCAT62(uStack_23e,uStack_240));
      }
      uStack_228 = 7;
      uStack_230 = 0;
      uStack_240 = 0;
      FUN_180582320(&uStack_240,puVar5);
    }
    if (7 < uStack_208) {
      __3_YAXPEAX_Z(CONCAT71(uStack_21f,uStack_220));
    }
    puVar5 = &uStack_240;
    if (7 < uStack_228) {
      puVar5 = (undefined2 *)CONCAT62(uStack_23e,uStack_240);
    }
    iVar3 = _waccess(puVar5,0);
    if (iVar3 == -1) {
      if (7 < uStack_228) {
        __3_YAXPEAX_Z(CONCAT62(uStack_23e,uStack_240));
      }
    }
    else {
      lVar6 = func_0x000180745d3c(0x40000,0x180878bb9);
      lStack_2a0 = lVar6;
      if (lVar6 == 0) {
        if (7 < uStack_228) {
          __3_YAXPEAX_Z(CONCAT62(uStack_23e,uStack_240));
        }
      }
      else {
        func_0x000180746610(lVar6,0,0x40000);
        puVar5 = &uStack_240;
        if (7 < uStack_228) {
          puVar5 = (undefined2 *)CONCAT62(uStack_23e,uStack_240);
        }
        lVar7 = func_0x000180736bd0(puVar5);
        lVar8 = lVar7;
        lStack_298 = lVar7;
        if (lVar7 == 0) {
          auStack_290[0] = 0xe0000204;
          lVar8 = func_0x0001807464e2(auStack_290,&UNK_18084e2c8);
        }
        uStack_1e8 = 0xf;
        uStack_1f0 = 0;
        uStack_200 = 0;
        iVar3 = func_0x000180736a70(lVar8,aiStack_1e0);
        if (iVar3 == 0) {
          uStack_2a8 = 0;
          uVar11 = uVar15;
          while ((int)uVar11 < aiStack_1e0[0]) {
            acStack_148[0] = '\0';
            func_0x000180746610(acStack_148 + 1,0,0x103);
            uStack_2b0 = 0;
            uStack_2b8 = 0;
            puStack_2c0 = (undefined1 *)((ulonglong)puStack_2c0 & 0xffffffff00000000);
            uStack_2c8 = 0;
            iVar3 = FUN_180736a20(lVar7,auStack_1a8);
            if (iVar3 != 0) break;
            uStack_208 = 0xf;
            uStack_210 = 0;
            uStack_220 = 0;
            uVar11 = uVar15;
            if (acStack_148[0] != '\0') {
              uVar14 = 0xffffffffffffffff;
              do {
                lVar6 = uVar14 + 1;
                uVar11 = uVar14 + 1;
                uVar14 = uVar14 + 1;
              } while (acStack_148[lVar6] != '\0');
            }
            FUN_180577de0(&uStack_220,acStack_148,uVar11);
            uVar11 = uVar15;
            if (UNK_1807cd1f0 != '\0') {
              uVar14 = 0xffffffffffffffff;
              do {
                pcVar1 = &UNK_1807cd1f1 + uVar14;
                uVar11 = uVar14 + 1;
                uVar14 = uVar14 + 1;
              } while (*pcVar1 != '\0');
            }
            lVar6 = FUN_1805820d0(&uStack_220,&UNK_1807cd1f0,0,uVar11);
            if (lVar6 == -1) {
              FUN_180736960(lVar7);
              FUN_180736b10(lVar7);
code_r0x000180580596:
              if (0xf < uStack_208) {
                __3_YAXPEAX_Z(CONCAT71(uStack_21f,uStack_220));
              }
            }
            else {
              uStack_248 = 0xf;
              uStack_250 = 0;
              uStack_260 = 0;
              FUN_180577de0(&uStack_260,&UNK_1807c90ad,0);
              lVar6 = FUN_180581560(&uStack_220,0x5c,0xffffffffffffffff);
              if (lVar6 == -1) {
                cVar2 = FUN_18057a5b0(4);
                if (cVar2 != '\0') {
                  puVar10 = &uStack_220;
                  if (0xf < uStack_208) {
                    puVar10 = (undefined1 *)CONCAT71(uStack_21f,uStack_220);
                  }
                  uVar9 = FUN_18057a310();
                  uStack_2c8 = CONCAT44(uStack_2c8._4_4_,0xe04);
                  puStack_2c0 = puVar10;
                  FUN_18057a4b0(uVar9,4,&UNK_1807c9a38,&UNK_1807c9d70);
                }
                FUN_180736960(lVar7);
                FUN_180736b10(lVar7);
                if (0xf < uStack_248) {
                  __3_YAXPEAX_Z(CONCAT71(uStack_25f,uStack_260));
                }
                uStack_248 = 0xf;
                uStack_250 = 0;
                uStack_260 = 0;
                goto code_r0x000180580596;
              }
              puVar10 = (undefined1 *)
                        FUN_1805815f0(&uStack_220,auStack_1d0,lVar6 + 1,0xffffffffffffffff);
              if (&uStack_260 != puVar10) {
                if (0xf < uStack_248) {
                  __3_YAXPEAX_Z(CONCAT71(uStack_25f,uStack_260));
                }
                uStack_248 = 0xf;
                uStack_250 = 0;
                uStack_260 = 0;
                FUN_180581c90(&uStack_260,puVar10);
              }
              if (0xf < uStack_1b8) {
                __3_YAXPEAX_Z(auStack_1d0[0]);
              }
              if (param_3 == 0) {
                param_3 = 0;
              }
              else {
                lVar6 = -1;
                do {
                  lVar6 = lVar6 + 1;
                } while (*(char *)(param_3 + lVar6) != '\0');
                if (lVar6 == 0) {
                  param_3 = 0;
                }
              }
              iVar3 = FUN_180736f40(lVar7,param_3);
              uVar11 = uStack_188;
              uStack_270 = uStack_188;
              if (uStack_1f0 < uStack_188) {
                FUN_180581f70(&uStack_200,uStack_188 - uStack_1f0,0);
              }
              else {
                uStack_1f0 = uStack_188;
                puVar10 = &uStack_200;
                if (0xf < uStack_1e8) {
                  puVar10 = (undefined1 *)CONCAT71(uStack_1ff,uStack_200);
                }
                puVar10[uStack_188] = 0;
              }
              uVar14 = uVar15;
              puVar10 = &uStack_200;
              if (0xf < uStack_1e8) {
                puVar10 = (undefined1 *)CONCAT71(uStack_1ff,uStack_200);
              }
              while( true ) {
                lVar6 = lStack_2a0;
                iVar4 = FUN_180737390(lVar7,lStack_2a0,0x40000);
                if (iVar4 < 0) break;
                if (iVar4 == 0) goto code_r0x00018058083d;
                uVar13 = (ulonglong)iVar4;
                if (uVar13 <= uVar11 - uVar14) {
                  func_0x000180746604(puVar10 + uVar14,lStack_2a0,uVar13);
                }
                uVar14 = uVar14 + uVar13;
              }
              cVar2 = FUN_18057a5b0(4);
              if (cVar2 != '\0') {
                uVar9 = FUN_18057a310();
                uStack_2c8 = CONCAT44(uStack_2c8._4_4_,0xe3a);
                FUN_18057a4b0(uVar9,4,&UNK_1807c9dc0,&UNK_1807c9d70);
              }
              iVar3 = -0x1ffffdfc;
code_r0x00018058083d:
              puVar10 = &uStack_200;
              if (0xf < uStack_1e8) {
                puVar10 = (undefined1 *)CONCAT71(uStack_1ff,uStack_200);
              }
              puVar12 = &uStack_260;
              if (0xf < uStack_248) {
                puVar12 = (undefined1 *)CONCAT71(uStack_25f,uStack_260);
              }
              iVar4 = (*pcStack_278)(uStack_280,puVar12,puVar10,uVar11);
              if (iVar4 != 0) {
                cVar2 = FUN_18057a5b0(4);
                if (cVar2 != '\0') {
                  puVar10 = &uStack_260;
                  if (0xf < uStack_248) {
                    puVar10 = (undefined1 *)CONCAT71(uStack_25f,uStack_260);
                  }
                  uVar9 = FUN_18057a310();
                  uStack_2b8 = uVar11;
                  uStack_2c8 = CONCAT44(uStack_2c8._4_4_,0xe4f);
                  puStack_2c0 = puVar10;
                  FUN_18057a4b0(uVar9,4,&UNK_1807c9de8,&UNK_1807c9d70);
                  lVar6 = lStack_2a0;
                }
                if (iVar4 == -0x1ffffcfe) {
                  iVar3 = -0x1ffffcfe;
                }
              }
              FUN_180736960(lVar7);
              if (iVar3 != 0) {
                if (0xf < uStack_248) {
                  __3_YAXPEAX_Z(CONCAT71(uStack_25f,uStack_260));
                }
                uStack_248 = 0xf;
                uStack_250 = 0;
                uStack_260 = 0;
                if (0xf < uStack_208) {
                  __3_YAXPEAX_Z(CONCAT71(uStack_21f,uStack_220));
                }
                break;
              }
              FUN_180736b10(lVar7);
              if (0xf < uStack_248) {
                __3_YAXPEAX_Z(CONCAT71(uStack_25f,uStack_260));
              }
              uStack_248 = 0xf;
              uStack_250 = 0;
              uStack_260 = 0;
              param_3 = lStack_288;
              if (0xf < uStack_208) {
                __3_YAXPEAX_Z(CONCAT71(uStack_21f,uStack_220));
                param_3 = lStack_288;
              }
            }
            uStack_2a8 = uStack_2a8 + 1;
            lVar6 = lStack_2a0;
            uVar11 = (ulonglong)uStack_2a8;
          }
        }
        if (0xf < uStack_1e8) {
          __3_YAXPEAX_Z(CONCAT71(uStack_1ff,uStack_200));
        }
        FUN_180736910(lVar7);
        if (lVar6 != 0) {
          ___V_YAXPEAX_Z(lVar6);
        }
        if (7 < uStack_228) {
          __3_YAXPEAX_Z(CONCAT62(uStack_23e,uStack_240));
        }
      }
    }
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_2e8);
  return;
}

