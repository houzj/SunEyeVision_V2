
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18058b990(undefined8 param_1,int param_2,undefined8 param_3,undefined8 param_4)

{
  int *piVar1;
  longlong *plVar2;
  int iVar3;
  longlong *plVar4;
  longlong *plVar5;
  longlong lVar6;
  undefined8 uVar7;
  char cVar8;
  undefined4 uVar9;
  int iVar10;
  undefined8 *puVar11;
  undefined8 *puVar12;
  longlong *plVar13;
  undefined1 *puVar14;
  longlong lVar15;
  longlong lVar16;
  undefined1 auStack_118 [32];
  undefined8 *puStack_f8;
  undefined8 uStack_f0;
  longlong *plStack_e8;
  longlong lStack_e0;
  longlong lStack_d8;
  longlong *plStack_d0;
  undefined8 uStack_c0;
  undefined1 uStack_b8;
  undefined7 uStack_b7;
  undefined8 uStack_a8;
  ulonglong uStack_a0;
  undefined1 uStack_98;
  undefined7 uStack_97;
  undefined8 uStack_88;
  ulonglong uStack_80;
  undefined8 auStack_78 [3];
  ulonglong uStack_60;
  char acStack_58 [32];
  ulonglong uStack_38;
  longlong lVar17;
  
  uStack_c0 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_118;
  lVar16 = 0;
  if (param_2 == 0) {
    lStack_e0 = 0;
    plStack_e8 = (longlong *)FUN_18058c5d0(param_1,0,0);
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    FUN_1805dd720(0x180879580,&plStack_e8);
    if (lStack_e0 != 0) {
      uStack_a0 = 0xf;
      uStack_a8 = 0;
      uStack_b8 = 0;
      acStack_58[0] = '\0';
      acStack_58[1] = '\0';
      acStack_58[2] = '\0';
      acStack_58[3] = '\0';
      acStack_58[4] = '\0';
      acStack_58[5] = '\0';
      acStack_58[6] = '\0';
      acStack_58[7] = '\0';
      acStack_58[8] = '\0';
      acStack_58[9] = '\0';
      acStack_58[10] = '\0';
      acStack_58[0xb] = '\0';
      acStack_58[0xc] = '\0';
      acStack_58[0xd] = '\0';
      acStack_58[0xe] = '\0';
      acStack_58[0xf] = '\0';
      acStack_58[0x10] = '\0';
      acStack_58[0x11] = '\0';
      acStack_58[0x12] = '\0';
      acStack_58[0x13] = '\0';
      acStack_58[0x14] = '\0';
      acStack_58[0x15] = '\0';
      acStack_58[0x16] = '\0';
      acStack_58[0x17] = '\0';
      acStack_58[0x18] = '\0';
      acStack_58[0x19] = '\0';
      acStack_58[0x1a] = '\0';
      acStack_58[0x1b] = '\0';
      acStack_58[0x1c] = '\0';
      acStack_58[0x1d] = '\0';
      acStack_58[0x1e] = '\0';
      acStack_58[0x1f] = 0;
      _snprintf(acStack_58,0x1f,&UNK_1807c90b0,0x7f3);
      lVar17 = lVar16;
      if (acStack_58[0] != '\0') {
        lVar15 = -1;
        do {
          lVar6 = lVar15 + 1;
          lVar17 = lVar15 + 1;
          lVar15 = lVar15 + 1;
        } while (acStack_58[lVar6] != '\0');
      }
      FUN_180581e20(&uStack_b8,acStack_58,lVar17);
      plVar13 = plStack_e8;
      while (plVar13 = (longlong *)*plVar13, plVar13 != plStack_e8) {
        cVar8 = (**(code **)(*(longlong *)(plVar13[2] + 0x218) + 0x18))();
        uVar9 = (**(code **)(*(longlong *)plVar13[2] + 0xf0))();
        puStack_f8 = (undefined8 *)CONCAT44(puStack_f8._4_4_,(uint)(cVar8 != '\0'));
        _snprintf(acStack_58,0x1f,&UNK_1807ca560,uVar9);
        lVar17 = lVar16;
        if (acStack_58[0] != '\0') {
          lVar15 = -1;
          do {
            lVar6 = lVar15 + 1;
            lVar17 = lVar15 + 1;
            lVar15 = lVar15 + 1;
          } while (acStack_58[lVar6] != '\0');
        }
        FUN_180581e20(&uStack_b8,acStack_58,lVar17);
      }
      if ((uRam00000001808f6ae8 & 1) == 0) {
        uRam00000001808f6ae8 = uRam00000001808f6ae8 | 1;
        FUN_180602280();
        FUN_180745c88(&UNK_18075ed20);
      }
      puStack_f8 = (undefined8 *)CONCAT44(puStack_f8._4_4_,(uint)bRam0000000180976668);
      _snprintf(acStack_58,0x1f,&UNK_1807ca560,10999);
      if (acStack_58[0] != '\0') {
        lVar17 = -1;
        do {
          lVar16 = lVar17 + 1;
          lVar15 = lVar17 + 1;
          lVar17 = lVar16;
        } while (acStack_58[lVar15] != '\0');
      }
      FUN_180581e20(&uStack_b8,acStack_58,lVar16);
      uVar7 = uStack_a8;
      puVar14 = &uStack_b8;
      if (0xf < uStack_a0) {
        puVar14 = (undefined1 *)CONCAT71(uStack_b7,uStack_b8);
      }
      if ((uRam00000001808f6ae8 & 1) == 0) {
        uRam00000001808f6ae8 = uRam00000001808f6ae8 | 1;
        FUN_180602280();
        FUN_180745c88(&UNK_18075ed20);
      }
      iVar10 = FUN_1806203a0(0x1808f6af0,puVar14,uVar7,1);
      if (iVar10 != 0) {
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
            plVar4 = plVar13 + 1;
            lVar16 = *plVar4;
            *(int *)plVar4 = (int)*plVar4 + -1;
            UNLOCK();
            if ((int)lVar16 == 1) {
              (**(code **)*plVar13)(plVar13);
              LOCK();
              piVar1 = (int *)((longlong)plVar13 + 0xc);
              iVar10 = *piVar1;
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (iVar10 == 1) {
                (**(code **)(*plVar13 + 8))(plVar13);
              }
            }
          }
        }
        else {
          iVar10 = *(int *)(lVar16 + 0x40);
          if (plVar13 != (longlong *)0x0) {
            LOCK();
            plVar4 = plVar13 + 1;
            lVar16 = *plVar4;
            *(int *)plVar4 = (int)*plVar4 + -1;
            UNLOCK();
            if ((int)lVar16 == 1) {
              (**(code **)*plVar13)(plVar13);
              LOCK();
              piVar1 = (int *)((longlong)plVar13 + 0xc);
              iVar3 = *piVar1;
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (iVar3 == 1) {
                (**(code **)(*plVar13 + 8))(plVar13);
              }
            }
          }
          if (iVar10 < 5) {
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
            puStack_f8 = (undefined8 *)CONCAT44(puStack_f8._4_4_,0x77);
            FUN_18057a4b0(0x180879360,4,&UNK_1807ca5a0,&UNK_1807ca518);
          }
        }
      }
      if (0xf < uStack_a0) {
        __3_YAXPEAX_Z(CONCAT71(uStack_b7,uStack_b8));
      }
    }
    if ((uRam0000000180879578 & 1) == 0) {
      uRam0000000180879578 = uRam0000000180879578 | 1;
      FUN_1805a6e80();
      FUN_180745c88(&UNK_18075e9f0);
    }
    FUN_1805a8000(0x180879460,&lStack_d8);
    if (lStack_d8 == 0) {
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
          plVar4 = plVar13 + 1;
          lVar16 = *plVar4;
          *(int *)plVar4 = (int)*plVar4 + -1;
          UNLOCK();
          if ((int)lVar16 == 1) {
            (**(code **)*plVar13)(plVar13);
            LOCK();
            piVar1 = (int *)((longlong)plVar13 + 0xc);
            iVar10 = *piVar1;
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (iVar10 == 1) {
              (**(code **)(*plVar13 + 8))(plVar13);
            }
          }
        }
      }
      else {
        iVar10 = *(int *)(lVar16 + 0x40);
        if (plVar13 != (longlong *)0x0) {
          LOCK();
          plVar4 = plVar13 + 1;
          lVar16 = *plVar4;
          *(int *)plVar4 = (int)*plVar4 + -1;
          UNLOCK();
          if ((int)lVar16 == 1) {
            (**(code **)*plVar13)(plVar13);
            LOCK();
            piVar1 = (int *)((longlong)plVar13 + 0xc);
            iVar3 = *piVar1;
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (iVar3 == 1) {
              (**(code **)(*plVar13 + 8))(plVar13);
            }
          }
        }
        if (iVar10 < 5) {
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
          puStack_f8 = (undefined8 *)CONCAT44(puStack_f8._4_4_,0x7e);
          FUN_18057a4b0(0x180879360,4,&UNK_1807ca5e0,&UNK_1807ca518);
        }
      }
      plVar13 = plStack_d0;
      if (plStack_d0 != (longlong *)0x0) {
        LOCK();
        plVar4 = plStack_d0 + 1;
        lVar16 = *plVar4;
        *(int *)plVar4 = (int)*plVar4 + -1;
        UNLOCK();
        if ((int)lVar16 == 1) {
          (**(code **)*plStack_d0)(plStack_d0);
          LOCK();
          piVar1 = (int *)((longlong)plVar13 + 0xc);
          iVar10 = *piVar1;
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (iVar10 == 1) {
            (**(code **)(*plStack_d0 + 8))();
          }
        }
      }
      plVar13 = (longlong *)*plStack_e8;
      *plStack_e8 = (longlong)plStack_e8;
      plStack_e8[1] = (longlong)plStack_e8;
      if (plVar13 != plStack_e8) {
        do {
          plVar4 = (longlong *)*plVar13;
          plVar5 = (longlong *)plVar13[3];
          if (plVar5 != (longlong *)0x0) {
            LOCK();
            plVar2 = plVar5 + 1;
            lVar16 = *plVar2;
            *(int *)plVar2 = (int)*plVar2 + -1;
            UNLOCK();
            if ((int)lVar16 == 1) {
              (**(code **)*plVar5)(plVar5);
              LOCK();
              piVar1 = (int *)((longlong)plVar5 + 0xc);
              iVar10 = *piVar1;
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (iVar10 == 1) {
                (**(code **)(*plVar5 + 8))(plVar5);
              }
            }
          }
          __3_YAXPEAX_Z(plVar13);
          plVar13 = plVar4;
        } while (plVar4 != plStack_e8);
      }
      __3_YAXPEAX_Z(plStack_e8);
    }
    else {
      puVar11 = (undefined8 *)FUN_1805b7730(lStack_d8,auStack_78);
      puVar12 = (undefined8 *)FUN_1805b76f0(lStack_d8,&uStack_98);
      if (0xf < (ulonglong)puVar11[3]) {
        puVar11 = (undefined8 *)*puVar11;
      }
      if (0xf < (ulonglong)puVar12[3]) {
        puVar12 = (undefined8 *)*puVar12;
      }
      puStack_f8 = puVar11;
      _snprintf(param_4,0x3ff,&UNK_1807ca5f8,puVar12);
      if (0xf < uStack_80) {
        __3_YAXPEAX_Z(CONCAT71(uStack_97,uStack_98));
      }
      uStack_80 = 0xf;
      uStack_88 = 0;
      uStack_98 = 0;
      if (0xf < uStack_60) {
        __3_YAXPEAX_Z(auStack_78[0]);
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
          plVar4 = plVar13 + 1;
          lVar16 = *plVar4;
          *(int *)plVar4 = (int)*plVar4 + -1;
          UNLOCK();
          if ((int)lVar16 == 1) {
            (**(code **)*plVar13)(plVar13);
            LOCK();
            piVar1 = (int *)((longlong)plVar13 + 0xc);
            iVar10 = *piVar1;
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (iVar10 == 1) {
              (**(code **)(*plVar13 + 8))(plVar13);
            }
          }
        }
      }
      else {
        iVar10 = *(int *)(lVar16 + 0x40);
        if (plVar13 != (longlong *)0x0) {
          LOCK();
          plVar4 = plVar13 + 1;
          lVar16 = *plVar4;
          *(int *)plVar4 = (int)*plVar4 + -1;
          UNLOCK();
          if ((int)lVar16 == 1) {
            (**(code **)*plVar13)(plVar13);
            LOCK();
            piVar1 = (int *)((longlong)plVar13 + 0xc);
            iVar3 = *piVar1;
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (iVar3 == 1) {
              (**(code **)(*plVar13 + 8))(plVar13);
            }
          }
        }
        if (iVar10 < 3) {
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
          puStack_f8 = (undefined8 *)CONCAT44(puStack_f8._4_4_,0x86);
          uStack_f0 = param_4;
          FUN_18057a4b0(0x180879360,2,&UNK_1807ca608,&UNK_1807ca518);
        }
      }
      plVar13 = plStack_d0;
      if (plStack_d0 != (longlong *)0x0) {
        LOCK();
        plVar4 = plStack_d0 + 1;
        lVar16 = *plVar4;
        *(int *)plVar4 = (int)*plVar4 + -1;
        UNLOCK();
        if ((int)lVar16 == 1) {
          (**(code **)*plStack_d0)(plStack_d0);
          LOCK();
          piVar1 = (int *)((longlong)plVar13 + 0xc);
          iVar10 = *piVar1;
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (iVar10 == 1) {
            (**(code **)(*plStack_d0 + 8))();
          }
        }
      }
      plVar13 = (longlong *)*plStack_e8;
      *plStack_e8 = (longlong)plStack_e8;
      plStack_e8[1] = (longlong)plStack_e8;
      if (plVar13 != plStack_e8) {
        do {
          plVar4 = (longlong *)*plVar13;
          plVar5 = (longlong *)plVar13[3];
          if (plVar5 != (longlong *)0x0) {
            LOCK();
            plVar2 = plVar5 + 1;
            lVar16 = *plVar2;
            *(int *)plVar2 = (int)*plVar2 + -1;
            UNLOCK();
            if ((int)lVar16 == 1) {
              (**(code **)*plVar5)(plVar5);
              LOCK();
              piVar1 = (int *)((longlong)plVar5 + 0xc);
              iVar10 = *piVar1;
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (iVar10 == 1) {
                (**(code **)(*plVar5 + 8))(plVar5);
              }
            }
          }
          __3_YAXPEAX_Z(plVar13);
          plVar13 = plVar4;
        } while (plVar4 != plStack_e8);
      }
      __3_YAXPEAX_Z(plStack_e8);
    }
  }
  else {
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
        plVar4 = plVar13 + 1;
        *(int *)plVar4 = (int)*plVar4 + -1;
        UNLOCK();
        if ((int)*plVar4 == 0) {
          (**(code **)*plVar13)(plVar13);
          LOCK();
          piVar1 = (int *)((longlong)plVar13 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar13 + 8))(plVar13);
          }
        }
      }
    }
    else {
      iVar10 = *(int *)(lVar16 + 0x40);
      if (plVar13 != (longlong *)0x0) {
        LOCK();
        plVar4 = plVar13 + 1;
        *(int *)plVar4 = (int)*plVar4 + -1;
        UNLOCK();
        if ((int)*plVar4 == 0) {
          (**(code **)*plVar13)(plVar13);
          LOCK();
          piVar1 = (int *)((longlong)plVar13 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar13 + 8))(plVar13);
          }
        }
      }
      if (iVar10 < 5) {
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
        uStack_f0 = CONCAT44(uStack_f0._4_4_,param_2);
        puStack_f8 = (undefined8 *)CONCAT44(puStack_f8._4_4_,0x4a);
        FUN_18057a4b0(0x180879360,4,&UNK_1807ca540,&UNK_1807ca518);
      }
    }
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_118);
  return;
}

