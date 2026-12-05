
/* WARNING: Removing unreachable block (ram,0x00018057c666) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18057c050(undefined8 param_1,longlong param_2,longlong param_3,undefined8 param_4,
                  longlong param_5)

{
  char *pcVar1;
  char cVar2;
  int iVar3;
  undefined4 uVar4;
  uint uVar5;
  undefined2 *puVar6;
  undefined8 uVar7;
  longlong lVar8;
  longlong lVar9;
  longlong lVar10;
  ulonglong uVar11;
  short *psVar12;
  undefined2 *puVar13;
  undefined8 *puVar14;
  undefined4 *puVar15;
  undefined8 uVar16;
  longlong lVar17;
  short *psVar18;
  ulonglong uVar19;
  ulonglong uVar20;
  undefined1 auStack_618 [32];
  undefined8 uStack_5f8;
  undefined8 *puStack_5f0;
  undefined8 uStack_5e8;
  undefined4 uStack_5e0;
  int iStack_5d8;
  undefined4 uStack_5d4;
  longlong lStack_5d0;
  longlong lStack_5c8;
  undefined8 uStack_5c0;
  undefined2 uStack_5b8;
  undefined6 uStack_5b6;
  undefined8 uStack_5a8;
  ulonglong uStack_5a0;
  undefined2 uStack_598;
  undefined6 uStack_596;
  undefined8 uStack_588;
  ulonglong uStack_580;
  undefined2 uStack_578;
  undefined6 uStack_576;
  longlong lStack_568;
  ulonglong uStack_560;
  undefined2 uStack_558;
  undefined6 uStack_556;
  undefined8 uStack_548;
  ulonglong uStack_540;
  undefined2 uStack_538;
  undefined6 uStack_536;
  undefined8 uStack_528;
  ulonglong uStack_520;
  undefined2 uStack_518;
  undefined6 uStack_516;
  undefined8 uStack_508;
  ulonglong uStack_500;
  undefined1 uStack_4f8;
  undefined7 uStack_4f7;
  undefined8 uStack_4e8;
  ulonglong uStack_4e0;
  undefined8 auStack_4d8 [3];
  ulonglong uStack_4c0;
  int aiStack_4b8 [4];
  undefined1 auStack_4a8 [96];
  char acStack_448 [1024];
  ulonglong uStack_48;
  
  uStack_5c0 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_618;
  lStack_5d0 = param_3;
  if ((param_2 != 0) && (param_5 != 0)) {
    uVar20 = 0;
    uStack_540 = 7;
    uStack_548 = 0;
    uStack_558 = 0;
    FUN_180582c10(&uStack_558,&UNK_1807c92c0,0);
    puVar6 = (undefined2 *)FUN_18057b460();
    if (&uStack_558 != puVar6) {
      if (7 < uStack_540) {
        __3_YAXPEAX_Z(CONCAT62(uStack_556,uStack_558));
      }
      uStack_540 = 7;
      uStack_548 = 0;
      uStack_558 = 0;
      FUN_180582320(&uStack_558,puVar6);
    }
    if (7 < uStack_520) {
      __3_YAXPEAX_Z(CONCAT62(uStack_536,uStack_538));
    }
    puVar6 = &uStack_558;
    if (7 < uStack_540) {
      puVar6 = (undefined2 *)CONCAT62(uStack_556,uStack_558);
    }
    iVar3 = _waccess(puVar6,0);
    if (iVar3 == -1) {
      if (7 < uStack_540) {
        __3_YAXPEAX_Z(CONCAT62(uStack_556,uStack_558));
      }
    }
    else {
      uStack_5a0 = 7;
      uStack_5a8 = 0;
      uStack_5b8 = 0;
      FUN_180582c10(&uStack_5b8,&UNK_1807c92c0,0);
      puVar6 = (undefined2 *)FUN_18057b460();
      if (&uStack_5b8 != puVar6) {
        if (7 < uStack_5a0) {
          __3_YAXPEAX_Z(CONCAT62(uStack_5b6,uStack_5b8));
        }
        uStack_5a0 = 7;
        uStack_5a8 = 0;
        uStack_5b8 = 0;
        FUN_180582320(&uStack_5b8,puVar6);
      }
      if (7 < uStack_520) {
        __3_YAXPEAX_Z(CONCAT62(uStack_536,uStack_538));
      }
      puVar6 = &uStack_5b8;
      if (7 < uStack_5a0) {
        puVar6 = (undefined2 *)CONCAT62(uStack_5b6,uStack_5b8);
      }
      iVar3 = _waccess(puVar6,0);
      if ((iVar3 == -1) && (cVar2 = FUN_18057cdb0(param_1,&uStack_5b8), cVar2 == '\0')) {
        cVar2 = FUN_18057a5b0(4);
        if (cVar2 != '\0') {
          uVar4 = GetLastError();
          uVar7 = FUN_18057a310();
          puStack_5f0 = (undefined8 *)CONCAT44(puStack_5f0._4_4_,uVar4);
          uStack_5f8 = CONCAT44(uStack_5f8._4_4_,0x664);
          FUN_18057a4b0(uVar7,4,&UNK_1807c9470,&UNK_1807c9450);
        }
        if (7 < uStack_5a0) {
          __3_YAXPEAX_Z(CONCAT62(uStack_5b6,uStack_5b8));
        }
        uStack_5a0 = 7;
        uStack_5a8 = 0;
        uStack_5b8 = 0;
        if (7 < uStack_540) {
          __3_YAXPEAX_Z(CONCAT62(uStack_556,uStack_558));
        }
      }
      else {
        lVar8 = func_0x000180745d3c(0x40000,0x180878bb9);
        lStack_5c8 = lVar8;
        if (lVar8 == 0) {
          if (7 < uStack_5a0) {
            __3_YAXPEAX_Z(CONCAT62(uStack_5b6,uStack_5b8));
          }
          uStack_5a0 = 7;
          uStack_5a8 = 0;
          uStack_5b8 = 0;
          if (7 < uStack_540) {
            __3_YAXPEAX_Z(CONCAT62(uStack_556,uStack_558));
          }
        }
        else {
          func_0x000180746610(lVar8,0,0x40000);
          puVar6 = &uStack_558;
          if (7 < uStack_540) {
            puVar6 = (undefined2 *)CONCAT62(uStack_556,uStack_558);
          }
          lVar9 = func_0x000180736bd0(puVar6);
          lVar10 = lVar9;
          if (lVar9 == 0) {
            cVar2 = FUN_18057a5b0(4);
            if (cVar2 != '\0') {
              uVar4 = GetLastError();
              uVar7 = FUN_18057a310();
              puStack_5f0 = (undefined8 *)CONCAT44(puStack_5f0._4_4_,uVar4);
              uStack_5f8 = CONCAT44(uStack_5f8._4_4_,0x677);
              FUN_18057a4b0(uVar7,4,&UNK_1807c94a0,&UNK_1807c9450);
            }
            uStack_5d4 = 0xe0000204;
            lVar10 = func_0x0001807464e2(&uStack_5d4,&UNK_18084e2c8);
          }
          iVar3 = func_0x000180736a70(lVar10,aiStack_4b8);
          uVar11 = uVar20;
          uVar19 = uVar20;
          if (iVar3 == 0) {
            do {
              iStack_5d8 = (int)uVar11;
              if ((aiStack_4b8[0] <= iStack_5d8) || ((int)uVar19 != 0)) break;
              acStack_448[0] = (char)uVar19;
              func_0x000180746610(acStack_448 + 1,0,0x3ff);
              uStack_5e0 = 0;
              uStack_5e8 = 0;
              puStack_5f0 = (undefined8 *)((ulonglong)puStack_5f0 & 0xffffffff00000000);
              uStack_5f8 = 0;
              iVar3 = FUN_180736a20(lVar9,auStack_4a8);
              if (iVar3 != 0) break;
              uStack_4e0 = 0xf;
              uStack_4e8 = 0;
              uStack_4f8 = 0;
              uVar19 = uVar20;
              if (acStack_448[0] != '\0') {
                uVar11 = 0xffffffffffffffff;
                do {
                  lVar10 = uVar11 + 1;
                  uVar19 = uVar11 + 1;
                  uVar11 = uVar11 + 1;
                } while (acStack_448[lVar10] != '\0');
              }
              FUN_180577de0(&uStack_4f8,acStack_448,uVar19);
              uVar19 = uVar20;
              if (UNK_1807cc190 != '\0') {
                uVar11 = 0xffffffffffffffff;
                do {
                  pcVar1 = &UNK_1807cc191 + uVar11;
                  uVar19 = uVar11 + 1;
                  uVar11 = uVar11 + 1;
                } while (*pcVar1 != '\0');
              }
              lVar10 = FUN_1805820d0(&uStack_4f8,&UNK_1807cc190,0,uVar19);
              uVar19 = 0;
              if (lVar10 == -1) {
code_r0x00018057cc86:
                FUN_180736960(lVar9);
                FUN_180736b10(lVar9);
                if ((int)uVar19 != 0) {
                  if (0xf < uStack_4e0) {
                    __3_YAXPEAX_Z(CONCAT71(uStack_4f7,uStack_4f8));
                  }
                  break;
                }
              }
              else {
                uStack_580 = 7;
                uStack_588 = 0;
                uStack_598 = 0;
                FUN_180582c10(&uStack_598,&UNK_1807c92c0,0);
                uStack_500 = 7;
                uStack_508 = 0;
                uStack_518 = 0;
                FUN_180582c10(&uStack_518,&UNK_1807c92c0,0);
                uStack_560 = 7;
                lStack_568 = 0;
                uStack_578 = 0;
                FUN_180582c10(&uStack_578,&UNK_1807c92c0,0);
                puVar6 = (undefined2 *)FUN_18057b460();
                if (&uStack_578 != puVar6) {
                  if (7 < uStack_560) {
                    __3_YAXPEAX_Z(CONCAT62(uStack_576,uStack_578));
                  }
                  uStack_560 = 7;
                  lStack_568 = 0;
                  uStack_578 = 0;
                  FUN_180582320(&uStack_578,puVar6);
                }
                if (7 < uStack_520) {
                  __3_YAXPEAX_Z();
                }
                uVar19 = uStack_560;
                if (lStack_568 != 0) {
                  puVar6 = (undefined2 *)CONCAT62(uStack_576,uStack_578);
                  puVar13 = &uStack_578;
                  if (7 < uStack_560) {
                    puVar13 = puVar6;
                  }
                  psVar18 = puVar13 + lStack_568 + -1;
                  while( true ) {
                    lVar10 = 1;
                    psVar12 = (short *)&UNK_1807c92bc;
                    do {
                      if (*psVar12 == *psVar18) {
                        puVar13 = &uStack_578;
                        if (7 < uVar19) {
                          puVar13 = puVar6;
                        }
                        lVar10 = (longlong)psVar18 - (longlong)puVar13 >> 1;
                        if (lVar10 == -1) goto code_r0x00018057c788;
                        puVar6 = (undefined2 *)
                                 FUN_1805818d0(&uStack_578,&uStack_538,lVar10 + 1,0xffffffffffffffff
                                              );
                        if (&uStack_518 != puVar6) {
                          if (7 < uStack_500) {
                            __3_YAXPEAX_Z(CONCAT62(uStack_516,uStack_518));
                          }
                          uStack_500 = 7;
                          uStack_508 = 0;
                          uStack_518 = 0;
                          FUN_180582320(&uStack_518,puVar6);
                        }
                        if (7 < uStack_520) {
                          __3_YAXPEAX_Z(CONCAT62(uStack_536,uStack_538));
                        }
                        goto code_r0x00018057c7a4;
                      }
                      psVar12 = psVar12 + 1;
                      lVar10 = lVar10 + -1;
                    } while (lVar10 != 0);
                    psVar12 = (short *)func_0x0001805818c0(&uStack_578);
                    if (psVar18 == psVar12) break;
                    psVar18 = psVar18 + -1;
                  }
                }
code_r0x00018057c788:
                FUN_180582500(&uStack_518,&uStack_578,0,0xffffffffffffffff);
code_r0x00018057c7a4:
                uVar7 = FUN_180583420(auStack_4d8,&uStack_5b8,&UNK_1807c92bc);
                puVar6 = (undefined2 *)FUN_180583610(&uStack_538,uVar7,&uStack_518);
                if (&uStack_598 != puVar6) {
                  if (7 < uStack_580) {
                    __3_YAXPEAX_Z(CONCAT62(uStack_596,uStack_598));
                  }
                  uStack_580 = 7;
                  uStack_588 = 0;
                  uStack_598 = 0;
                  FUN_180582320(&uStack_598,puVar6);
                }
                if (7 < uStack_520) {
                  __3_YAXPEAX_Z(CONCAT62(uStack_536,uStack_538));
                }
                uStack_520 = 7;
                uStack_528 = 0;
                uStack_538 = 0;
                if (7 < uStack_4c0) {
                  __3_YAXPEAX_Z(auStack_4d8[0]);
                }
                puVar6 = &uStack_598;
                if (7 < uStack_580) {
                  puVar6 = (undefined2 *)CONCAT62(uStack_596,uStack_598);
                }
                iVar3 = _waccess(puVar6,0);
                if (iVar3 != -1) {
                  FUN_18057a7e0();
                  puVar6 = &uStack_538;
                  if (7 < uStack_520) {
                    puVar6 = (undefined2 *)CONCAT62(uStack_536,uStack_538);
                  }
                  iVar3 = _wremove(puVar6);
                  if (iVar3 == -1) {
                    _errno();
                  }
                  if (7 < uStack_520) {
                    __3_YAXPEAX_Z(CONCAT62(uStack_536,uStack_538));
                  }
                }
                if (lStack_5d0 == 0) {
                  lVar17 = 0;
                }
                else {
                  lVar10 = -1;
                  do {
                    lVar10 = lVar10 + 1;
                  } while (*(char *)(lStack_5d0 + lVar10) != '\0');
                  lVar17 = lStack_5d0;
                  if (lVar10 == 0) {
                    lVar17 = 0;
                  }
                }
                uVar5 = FUN_180736f40(lVar9,lVar17);
                uVar19 = (ulonglong)uVar5;
                puVar6 = &uStack_598;
                if (7 < uStack_580) {
                  puVar6 = (undefined2 *)CONCAT62(uStack_596,uStack_598);
                }
                lVar10 = _wfopen(puVar6);
                if (lVar10 != 0) {
                  do {
                    iVar3 = FUN_180737390(lVar9,lVar8,0x40000);
                    if (iVar3 < 0) {
                      cVar2 = FUN_18057a5b0(4);
                      if (cVar2 != '\0') {
                        uVar4 = GetLastError();
                        uVar7 = FUN_18057a310();
                        puStack_5f0 = (undefined8 *)CONCAT44(puStack_5f0._4_4_,uVar4);
                        uStack_5f8 = CONCAT44(uStack_5f8._4_4_,0x6da);
                        FUN_18057a4b0(uVar7,4,&UNK_1807c94f8,&UNK_1807c9450);
                      }
                      uVar19 = 0xe0000204;
                      goto code_r0x00018057cbf7;
                    }
                    if (iVar3 == 0) goto code_r0x00018057cbf7;
                    fwrite(lVar8,1,(longlong)iVar3,lVar10);
                    iVar3 = ferror(lVar10);
                  } while (iVar3 == 0);
                  uVar5 = FUN_180581430();
                  uVar19 = (ulonglong)uVar5;
                  cVar2 = FUN_18057a5b0(4);
                  if (cVar2 != '\0') {
                    puVar14 = (undefined8 *)FUN_18057b6b0();
                    if (0xf < (ulonglong)puVar14[3]) {
                      puVar14 = (undefined8 *)*puVar14;
                    }
                    uVar7 = FUN_18057a310();
                    uStack_5e8 = CONCAT44(uStack_5e8._4_4_,uVar5);
                    uStack_5f8 = CONCAT44(uStack_5f8._4_4_,0x6e6);
                    puStack_5f0 = puVar14;
                    FUN_18057a4b0(uVar7,4,&UNK_1807c9358,&UNK_1807c9450);
                    if (0xf < uStack_4c0) {
                      __3_YAXPEAX_Z(auStack_4d8[0]);
                    }
                  }
code_r0x00018057cbf7:
                  fclose(lVar10);
                  if (7 < uStack_560) {
                    __3_YAXPEAX_Z(CONCAT62(uStack_576,uStack_578));
                  }
                  uStack_560 = 7;
                  lStack_568 = 0;
                  uStack_578 = 0;
                  if (7 < uStack_500) {
                    __3_YAXPEAX_Z(CONCAT62(uStack_516,uStack_518));
                  }
                  uStack_500 = 7;
                  uStack_508 = 0;
                  uStack_518 = 0;
                  if (7 < uStack_580) {
                    __3_YAXPEAX_Z(CONCAT62(uStack_596,uStack_598));
                  }
                  goto code_r0x00018057cc86;
                }
                cVar2 = FUN_18057a5b0(4);
                if (cVar2 != '\0') {
                  puVar14 = (undefined8 *)FUN_18057b6b0();
                  if (0xf < (ulonglong)puVar14[3]) {
                    puVar14 = (undefined8 *)*puVar14;
                  }
                  puVar15 = (undefined4 *)_errno();
                  uVar7 = strerror(*puVar15);
                  uVar16 = FUN_18057a310();
                  uStack_5f8 = CONCAT44(uStack_5f8._4_4_,0x6cc);
                  puStack_5f0 = puVar14;
                  uStack_5e8 = uVar7;
                  FUN_18057a4b0(uVar16,4,&UNK_1807c94c8,&UNK_1807c9450);
                  if (0xf < uStack_4c0) {
                    __3_YAXPEAX_Z(auStack_4d8[0]);
                  }
                }
                FUN_180736960(lVar9);
                FUN_180736b10(lVar9);
                if (7 < uStack_560) {
                  __3_YAXPEAX_Z(CONCAT62(uStack_576,uStack_578));
                }
                uStack_560 = 7;
                lStack_568 = 0;
                uStack_578 = 0;
                if (7 < uStack_500) {
                  __3_YAXPEAX_Z(CONCAT62(uStack_516,uStack_518));
                }
                uStack_500 = 7;
                uStack_508 = 0;
                uStack_518 = 0;
                if (7 < uStack_580) {
                  __3_YAXPEAX_Z(CONCAT62(uStack_596,uStack_598));
                }
                uStack_580 = 7;
                uStack_588 = 0;
                uStack_598 = 0;
              }
              if (0xf < uStack_4e0) {
                __3_YAXPEAX_Z(CONCAT71(uStack_4f7,uStack_4f8));
              }
              uVar11 = (ulonglong)(iStack_5d8 + 1);
            } while( true );
          }
          FUN_180736910(lVar9);
          if (lVar8 != 0) {
            ___V_YAXPEAX_Z(lVar8);
          }
          if (7 < uStack_5a0) {
            __3_YAXPEAX_Z(CONCAT62(uStack_5b6,uStack_5b8));
          }
          uStack_5a0 = 7;
          uStack_5a8 = 0;
          uStack_5b8 = 0;
          if (7 < uStack_540) {
            __3_YAXPEAX_Z(CONCAT62(uStack_556,uStack_558));
          }
        }
      }
    }
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_618);
  return;
}

