
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805f49e0(undefined8 param_1,undefined4 param_2,longlong *param_3)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  undefined8 *puVar4;
  code *pcVar5;
  longlong lVar6;
  char cVar7;
  int iVar8;
  undefined8 uVar9;
  longlong lVar10;
  longlong *plVar11;
  undefined8 *puVar12;
  longlong *plVar13;
  undefined1 *puVar14;
  undefined8 *puVar15;
  longlong lVar16;
  undefined4 extraout_XMM0_Da;
  undefined4 uVar17;
  undefined4 extraout_XMM0_Da_00;
  undefined1 auStack_1d8 [32];
  undefined1 *puStack_1b8;
  undefined1 *puStack_1b0;
  int iStack_1a8;
  longlong *plStack_198;
  longlong lStack_190;
  undefined8 *puStack_188;
  longlong lStack_180;
  undefined8 *puStack_178;
  undefined8 uStack_170;
  undefined8 uStack_168;
  undefined1 uStack_160;
  undefined7 uStack_15f;
  undefined8 uStack_150;
  ulonglong uStack_148;
  undefined1 uStack_140;
  undefined7 uStack_13f;
  undefined8 uStack_130;
  ulonglong uStack_128;
  undefined8 uStack_118;
  undefined4 uStack_110;
  undefined4 uStack_10c;
  undefined4 uStack_108;
  undefined4 uStack_104;
  undefined1 auStack_100 [16];
  undefined8 uStack_f0;
  undefined8 uStack_e8;
  undefined1 auStack_e0 [16];
  undefined8 uStack_d0;
  undefined8 uStack_c8;
  undefined1 auStack_c0 [16];
  undefined8 uStack_b0;
  undefined8 uStack_a8;
  undefined1 auStack_a0 [16];
  undefined8 uStack_90;
  undefined8 uStack_88;
  undefined1 auStack_80 [16];
  undefined8 uStack_70;
  undefined8 uStack_68;
  undefined8 uStack_58;
  undefined8 uStack_50;
  ulonglong uStack_48;
  
  uStack_168 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_1d8;
  cVar7 = FUN_18057a5b0(2);
  uVar17 = extraout_XMM0_Da;
  if (cVar7 != '\0') {
    uVar9 = FUN_18057a310();
    puStack_1b8 = (undefined1 *)CONCAT44(puStack_1b8._4_4_,0x23f3);
    uVar17 = FUN_18057a4b0(uVar9,2,&UNK_1807db9f8,&UNK_1807db8f8);
  }
  lStack_190 = 0;
  plStack_198 = (longlong *)FUN_1805a1a20(uVar17,0,0);
  uVar17 = FUN_1805de320(param_1,5,&plStack_198);
  lStack_180 = 0;
  puStack_188 = (undefined8 *)FUN_1805a1a20(uVar17,0,0);
  uVar17 = FUN_1805de320(param_1,8,&puStack_188);
  puVar15 = puStack_188;
  if (lStack_180 != 0) {
    uVar17 = FUN_1805b3610(&plStack_198,plStack_198,*puStack_188,puStack_188);
  }
  puStack_178 = (undefined8 *)0x0;
  uStack_170 = 0;
  puStack_178 = (undefined8 *)FUN_18058c5d0(uVar17,0,0);
  puStack_1b8 = (undefined1 *)CONCAT44(puStack_1b8._4_4_,0x19);
  FUN_1805fb090(param_1,param_2,&puStack_178,1);
  uStack_e8 = 0xf;
  uStack_f0 = 0;
  auStack_100[0] = 0;
  uStack_c8 = 0xf;
  uStack_d0 = 0;
  auStack_e0[0] = 0;
  uStack_a8 = 0xf;
  uStack_b0 = 0;
  auStack_c0[0] = 0;
  uStack_88 = 0xf;
  uStack_90 = 0;
  auStack_a0[0] = 0;
  uStack_68 = 0xf;
  uStack_70 = 0;
  auStack_80[0] = 0;
  uStack_118 = 0;
  uStack_110 = 0;
  uStack_104 = 0xffffffff;
  FUN_180577de0(auStack_100,&UNK_1807c90ad,0);
  FUN_180577de0(auStack_e0,&UNK_1807c90ad,0);
  FUN_180577de0(auStack_c0,&UNK_1807c90ad,0);
  FUN_180577de0(auStack_a0,&UNK_1807c90ad,0);
  uStack_10c = 1;
  uStack_108 = 1;
  FUN_180577de0(auStack_80,&UNK_1807c90ad,0);
  puVar4 = puStack_178;
  puVar12 = (undefined8 *)*puStack_178;
  lVar16 = lStack_190;
  do {
    if (puVar12 == puVar4) {
      if (lVar16 != 0) {
        uStack_148 = 0xf;
        uStack_150 = 0;
        uStack_160 = 0;
        FUN_180577de0(&uStack_160,&UNK_1807c90ad,0);
        uStack_58 = 0;
        uStack_50 = 0;
        plVar11 = (longlong *)*param_3;
        plVar13 = (longlong *)*plVar11;
        if (plVar13 != plVar11) {
          do {
            if (plVar13 != (longlong *)*plVar11) {
              FUN_180581e20(&uStack_160,&UNK_1807db468,1);
            }
            _snprintf(&uStack_58,0xf,&UNK_1807c90b0,(int)plVar13[2]);
            lVar16 = 0;
            if ((char)uStack_58 != '\0') {
              lVar10 = -1;
              do {
                lVar6 = lVar10 + 1;
                lVar16 = lVar10 + 1;
                lVar10 = lVar10 + 1;
              } while (*(char *)((longlong)&uStack_58 + lVar6) != '\0');
            }
            FUN_180581e20(&uStack_160,&uStack_58,lVar16);
            plVar13 = (longlong *)*plVar13;
            plVar11 = (longlong *)*param_3;
          } while (plVar13 != plVar11);
        }
        plVar11 = (longlong *)*plStack_198;
        if (plVar11 != plStack_198) {
          do {
            uStack_128 = 0xf;
            uStack_130 = 0;
            uStack_140 = 0;
            puVar14 = &uStack_160;
            if (0xf < uStack_148) {
              puVar14 = (undefined1 *)CONCAT71(uStack_15f,uStack_160);
            }
            puStack_1b8 = &uStack_140;
            iVar8 = FUN_1805e1500(param_1,*(undefined4 *)((longlong)plVar11 + 0x24),&UNK_1807db9e8,
                                  puVar14);
            if (iVar8 != 0) {
              if ((uRam00000001808793b0 & 1) == 0) {
                uRam00000001808793b0 = uRam00000001808793b0 | 1;
                uRam0000000180879360 = 1;
                lRam0000000180879368 = 0;
                plRam0000000180879370 = (longlong *)0x0;
                uRam0000000180879378 = 0;
                uRam0000000180879380 = 0;
                uRam0000000180879388 = 0;
                uRam0000000180879390 = 0;
                uRam0000000180879398 = 0;
                uRam00000001808793a0 = 0;
                FUN_180745c88(&UNK_18075e4e0);
              }
              plVar13 = plRam0000000180879370;
              lVar16 = lRam0000000180879368;
              if (plRam0000000180879370 != (longlong *)0x0) {
                LOCK();
                *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
                UNLOCK();
              }
              if (lVar16 == 0) {
                if (plVar13 != (longlong *)0x0) {
                  LOCK();
                  plVar1 = plVar13 + 1;
                  *(int *)plVar1 = (int)*plVar1 + -1;
                  UNLOCK();
                  if ((int)*plVar1 == 0) {
                    (**(code **)*plVar13)(plVar13);
                    LOCK();
                    piVar2 = (int *)((longlong)plVar13 + 0xc);
                    *piVar2 = *piVar2 + -1;
                    UNLOCK();
                    if (*piVar2 == 0) {
                      (**(code **)(*plVar13 + 8))(plVar13);
                    }
                  }
                }
              }
              else {
                iVar3 = *(int *)(lVar16 + 0x40);
                if (plVar13 != (longlong *)0x0) {
                  LOCK();
                  plVar1 = plVar13 + 1;
                  *(int *)plVar1 = (int)*plVar1 + -1;
                  UNLOCK();
                  if ((int)*plVar1 == 0) {
                    (**(code **)*plVar13)(plVar13);
                    LOCK();
                    piVar2 = (int *)((longlong)plVar13 + 0xc);
                    *piVar2 = *piVar2 + -1;
                    UNLOCK();
                    if (*piVar2 == 0) {
                      (**(code **)(*plVar13 + 8))(plVar13);
                    }
                  }
                }
                if (iVar3 < 5) {
                  if ((uRam00000001808793b0 & 1) == 0) {
                    uRam00000001808793b0 = uRam00000001808793b0 | 1;
                    uRam0000000180879360 = 1;
                    lRam0000000180879368 = 0;
                    plRam0000000180879370 = (longlong *)0x0;
                    uRam0000000180879378 = 0;
                    uRam0000000180879380 = 0;
                    uRam0000000180879388 = 0;
                    uRam0000000180879390 = 0;
                    uRam0000000180879398 = 0;
                    uRam00000001808793a0 = 0;
                    FUN_180745c88(&UNK_18075e4e0);
                  }
                  puStack_1b0 = (undefined1 *)
                                CONCAT44(puStack_1b0._4_4_,*(undefined4 *)((longlong)plVar11 + 0x24)
                                        );
                  puStack_1b8 = (undefined1 *)CONCAT44(puStack_1b8._4_4_,0x242a);
                  iStack_1a8 = iVar8;
                  FUN_18057a4b0(0x180879360,4,&UNK_1807db9b0,&UNK_1807db8f8);
                }
              }
            }
            if ((uRam00000001808793b0 & 1) == 0) {
              uRam00000001808793b0 = uRam00000001808793b0 | 1;
              uRam0000000180879360 = 1;
              lRam0000000180879368 = 0;
              plRam0000000180879370 = (longlong *)0x0;
              uRam0000000180879378 = 0;
              uRam0000000180879380 = 0;
              uRam0000000180879388 = 0;
              uRam0000000180879390 = 0;
              uRam0000000180879398 = 0;
              uRam00000001808793a0 = 0;
              FUN_180745c88(&UNK_18075e4e0);
            }
            plVar13 = plRam0000000180879370;
            lVar16 = lRam0000000180879368;
            if (plRam0000000180879370 != (longlong *)0x0) {
              LOCK();
              *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
              UNLOCK();
            }
            if (lVar16 == 0) {
              if (plVar13 != (longlong *)0x0) {
                LOCK();
                plVar1 = plVar13 + 1;
                *(int *)plVar1 = (int)*plVar1 + -1;
                UNLOCK();
                if ((int)*plVar1 == 0) {
                  (**(code **)*plVar13)(plVar13);
                  LOCK();
                  piVar2 = (int *)((longlong)plVar13 + 0xc);
                  *piVar2 = *piVar2 + -1;
                  UNLOCK();
                  if (*piVar2 == 0) {
                    (**(code **)(*plVar13 + 8))(plVar13);
                  }
                }
              }
            }
            else {
              iVar8 = *(int *)(lVar16 + 0x40);
              if (plVar13 != (longlong *)0x0) {
                LOCK();
                plVar1 = plVar13 + 1;
                *(int *)plVar1 = (int)*plVar1 + -1;
                UNLOCK();
                if ((int)*plVar1 == 0) {
                  (**(code **)*plVar13)(plVar13);
                  LOCK();
                  piVar2 = (int *)((longlong)plVar13 + 0xc);
                  *piVar2 = *piVar2 + -1;
                  UNLOCK();
                  if (*piVar2 == 0) {
                    (**(code **)(*plVar13 + 8))(plVar13);
                  }
                }
              }
              if (iVar8 < 2) {
                if ((uRam00000001808793b0 & 1) == 0) {
                  uRam00000001808793b0 = uRam00000001808793b0 | 1;
                  uRam0000000180879360 = 1;
                  lRam0000000180879368 = 0;
                  plRam0000000180879370 = (longlong *)0x0;
                  uRam0000000180879378 = 0;
                  uRam0000000180879380 = 0;
                  uRam0000000180879388 = 0;
                  uRam0000000180879390 = 0;
                  uRam0000000180879398 = 0;
                  uRam00000001808793a0 = 0;
                  FUN_180745c88(&UNK_18075e4e0);
                }
                puStack_1b0 = (undefined1 *)
                              CONCAT44(puStack_1b0._4_4_,*(undefined4 *)((longlong)plVar11 + 0x24));
                puStack_1b8 = (undefined1 *)CONCAT44(puStack_1b8._4_4_,0x242c);
                FUN_18057a4b0(0x180879360,1,&UNK_1807db988,&UNK_1807db8f8);
              }
            }
            if (0xf < uStack_128) {
              __3_YAXPEAX_Z(CONCAT71(uStack_13f,uStack_140));
            }
            plVar11 = (longlong *)*plVar11;
            puVar15 = puStack_188;
          } while (plVar11 != plStack_198);
        }
        if ((uRam00000001808793b0 & 1) == 0) {
          uRam00000001808793b0 = uRam00000001808793b0 | 1;
          uRam0000000180879360 = 1;
          lRam0000000180879368 = 0;
          plRam0000000180879370 = (longlong *)0x0;
          uRam0000000180879378 = 0;
          uRam0000000180879380 = 0;
          uRam0000000180879388 = 0;
          uRam0000000180879390 = 0;
          uRam0000000180879398 = 0;
          uRam00000001808793a0 = 0;
          FUN_180745c88(&UNK_18075e4e0);
        }
        plVar11 = plRam0000000180879370;
        lVar16 = lRam0000000180879368;
        if (plRam0000000180879370 != (longlong *)0x0) {
          LOCK();
          *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
          UNLOCK();
          puVar15 = puStack_188;
        }
        if (lVar16 == 0) {
          if (plVar11 != (longlong *)0x0) {
            LOCK();
            plVar13 = plVar11 + 1;
            *(int *)plVar13 = (int)*plVar13 + -1;
            UNLOCK();
            puVar15 = puStack_188;
            if ((int)*plVar13 == 0) {
              (**(code **)*plVar11)(plVar11);
              LOCK();
              piVar2 = (int *)((longlong)plVar11 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              puVar15 = puStack_188;
              if (*piVar2 == 0) {
                (**(code **)(*plVar11 + 8))(plVar11);
                puVar15 = puStack_188;
              }
            }
          }
        }
        else {
          iVar8 = *(int *)(lVar16 + 0x40);
          if (plVar11 != (longlong *)0x0) {
            LOCK();
            plVar13 = plVar11 + 1;
            *(int *)plVar13 = (int)*plVar13 + -1;
            UNLOCK();
            if ((int)*plVar13 == 0) {
              (**(code **)*plVar11)(plVar11);
              LOCK();
              piVar2 = (int *)((longlong)plVar11 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar11 + 8))(plVar11);
              }
            }
          }
          puVar15 = puStack_188;
          if (iVar8 < 2) {
            puVar14 = &uStack_160;
            if (0xf < uStack_148) {
              puVar14 = (undefined1 *)CONCAT71(uStack_15f,uStack_160);
            }
            if ((uRam00000001808793b0 & 1) == 0) {
              uRam00000001808793b0 = uRam00000001808793b0 | 1;
              uRam0000000180879360 = 1;
              lRam0000000180879368 = 0;
              plRam0000000180879370 = (longlong *)0x0;
              uRam0000000180879378 = 0;
              uRam0000000180879380 = 0;
              uRam0000000180879388 = 0;
              uRam0000000180879390 = 0;
              uRam0000000180879398 = 0;
              uRam00000001808793a0 = 0;
              FUN_180745c88(&UNK_18075e4e0);
            }
            puStack_1b8 = (undefined1 *)CONCAT44(puStack_1b8._4_4_,0x242e);
            puStack_1b0 = puVar14;
            FUN_18057a4b0(0x180879360,1,&UNK_1807dba90,&UNK_1807db8f8);
            puVar15 = puStack_188;
          }
        }
        if (0xf < uStack_148) {
          __3_YAXPEAX_Z(CONCAT71(uStack_15f,uStack_160));
        }
        uStack_148 = 0xf;
        uStack_150 = 0;
        uStack_160 = 0;
      }
      FUN_18059dba0(&uStack_118);
      puVar12 = (undefined8 *)*puStack_178;
      *puStack_178 = puStack_178;
      puStack_178[1] = puStack_178;
      uStack_170 = 0;
      if (puVar12 != puStack_178) {
        do {
          puVar4 = (undefined8 *)*puVar12;
          plVar11 = (longlong *)puVar12[3];
          if (plVar11 != (longlong *)0x0) {
            LOCK();
            plVar13 = plVar11 + 1;
            *(int *)plVar13 = (int)*plVar13 + -1;
            UNLOCK();
            if ((int)*plVar13 == 0) {
              (**(code **)*plVar11)(plVar11);
              LOCK();
              piVar2 = (int *)((longlong)plVar11 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar11 + 8))(plVar11);
              }
            }
          }
          __3_YAXPEAX_Z(puVar12);
          puVar12 = puVar4;
          puVar15 = puStack_188;
        } while (puVar4 != puStack_178);
      }
      __3_YAXPEAX_Z();
      puVar12 = (undefined8 *)*puVar15;
      *puVar15 = puVar15;
      puVar15[1] = puVar15;
      while (puVar12 != puVar15) {
        puVar4 = (undefined8 *)*puVar12;
        FUN_18059dba0(puVar12 + 2);
        __3_YAXPEAX_Z(puVar12);
        puVar12 = puVar4;
      }
      __3_YAXPEAX_Z(puVar15);
      plVar11 = (longlong *)*plStack_198;
      *plStack_198 = (longlong)plStack_198;
      plStack_198[1] = (longlong)plStack_198;
      if (plVar11 != plStack_198) {
        do {
          plVar13 = (longlong *)*plVar11;
          FUN_18059dba0(plVar11 + 2);
          __3_YAXPEAX_Z(plVar11);
          plVar11 = plVar13;
        } while (plVar13 != plStack_198);
      }
      __3_YAXPEAX_Z(plStack_198);
      FUN_180745b60(uStack_48 ^ (ulonglong)auStack_1d8);
      return;
    }
    if ((longlong *)puVar12[2] != (longlong *)0x0) {
      uStack_104 = (**(code **)(*(longlong *)puVar12[2] + 0x58))();
      plVar11 = plStack_198;
      lVar10 = FUN_1805a3050(extraout_XMM0_Da_00,plStack_198,plStack_198[1],&uStack_118);
      if (lVar16 == 0x147ae147ae147ad) {
        __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
        pcVar5 = (code *)swi(3);
        (*pcVar5)();
        return;
      }
      lVar16 = lVar16 + 1;
      plVar11[1] = lVar10;
      **(longlong **)(lVar10 + 8) = lVar10;
      lStack_190 = lVar16;
    }
    puVar12 = (undefined8 *)*puVar12;
  } while( true );
}

