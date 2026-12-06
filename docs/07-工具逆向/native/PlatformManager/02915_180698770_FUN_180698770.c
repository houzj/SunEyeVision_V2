
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180698770(undefined8 param_1,longlong *param_2)

{
  int *piVar1;
  undefined1 *puVar2;
  undefined4 uVar3;
  int iVar4;
  undefined8 *puVar5;
  longlong lVar6;
  longlong *plVar7;
  char cVar8;
  longlong *plVar9;
  undefined8 uVar10;
  longlong *plVar11;
  longlong *plVar12;
  longlong *plVar13;
  bool bVar14;
  undefined1 auStack_108 [32];
  undefined4 uStack_e8;
  undefined4 uStack_e0;
  undefined4 uStack_d8;
  longlong lStack_c8;
  longlong *plStack_c0;
  longlong *plStack_b8;
  longlong *plStack_b0;
  longlong lStack_a8;
  longlong *plStack_a0;
  longlong *plStack_98;
  undefined8 uStack_90;
  undefined8 uStack_88;
  undefined1 auStack_80 [8];
  longlong *plStack_78;
  undefined1 uStack_70;
  undefined7 uStack_6f;
  undefined8 uStack_60;
  ulonglong uStack_58;
  undefined8 auStack_50 [3];
  ulonglong uStack_38;
  ulonglong uStack_30;
  
  uStack_88 = 0xfffffffffffffffe;
  uStack_30 = _DAT_1808559e0 ^ (ulonglong)auStack_108;
  lStack_a8 = 0;
  plStack_a0 = (longlong *)0x0;
  plVar12 = *(longlong **)*param_2;
  bVar14 = plVar12 == (longlong *)*param_2;
  plStack_98 = param_2;
  uStack_90 = param_1;
  do {
    if (bVar14) {
code_r0x000180698d6b:
      plVar12 = plStack_a0;
      if (plStack_a0 != (longlong *)0x0) {
        LOCK();
        plVar13 = plStack_a0 + 1;
        *(int *)plVar13 = (int)*plVar13 + -1;
        UNLOCK();
        if ((int)*plVar13 == 0) {
          (**(code **)*plStack_a0)(plStack_a0);
          LOCK();
          piVar1 = (int *)((longlong)plVar12 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plStack_a0 + 8))();
          }
        }
      }
      FUN_180745b60(uStack_30 ^ (ulonglong)auStack_108);
      return;
    }
    uVar3 = (undefined4)plVar12[4];
    FUN_1806985d0(param_1,&plStack_b8,uVar3);
    if (plStack_b8 == (longlong *)0x0) {
      cVar8 = FUN_18057a5b0(4);
      if (cVar8 != '\0') {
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
        uStack_e8 = 0x157;
        uStack_e0 = uVar3;
        FUN_18057a4b0(0x180879360,4,&UNK_1807da6b8,&UNK_1807e9db0);
      }
code_r0x000180698d3a:
      plVar12 = plStack_b0;
      if (plStack_b0 != (longlong *)0x0) {
        LOCK();
        plVar13 = plStack_b0 + 1;
        *(int *)plVar13 = (int)*plVar13 + -1;
        UNLOCK();
        if ((int)*plVar13 == 0) {
          (**(code **)*plStack_b0)(plStack_b0);
          LOCK();
          piVar1 = (int *)((longlong)plVar12 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plStack_b0 + 8))();
          }
        }
      }
      goto code_r0x000180698d6b;
    }
    FUN_1806560b0(plStack_b8,&uStack_70);
    plVar13 = *(longlong **)plVar12[5];
    if (plVar13 != (longlong *)plVar12[5]) {
      do {
        plVar9 = (longlong *)FUN_1806985d0(param_1,auStack_80,(int)plVar13[2]);
        plVar7 = plStack_a0;
        lStack_c8 = 0;
        if (&lStack_c8 == plVar9) {
          plVar11 = (longlong *)0x0;
        }
        else {
          plVar11 = (longlong *)plVar9[1];
          plVar9[1] = 0;
          lStack_c8 = *plVar9;
          *plVar9 = 0;
        }
        plStack_c0 = plStack_a0;
        lStack_a8 = lStack_c8;
        if (plStack_a0 != (longlong *)0x0) {
          LOCK();
          plVar9 = plStack_a0 + 1;
          *(int *)plVar9 = (int)*plVar9 + -1;
          UNLOCK();
          if ((int)*plVar9 == 0) {
            puVar5 = (undefined8 *)*plStack_a0;
            plStack_a0 = plVar11;
            (*(code *)*puVar5)(plVar7);
            LOCK();
            piVar1 = (int *)((longlong)plVar7 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            plVar11 = plStack_a0;
            if (*piVar1 == 0) {
              (**(code **)(*plStack_c0 + 8))();
              plVar11 = plStack_a0;
            }
          }
        }
        plStack_a0 = plVar11;
        plVar7 = plStack_78;
        if (plStack_78 != (longlong *)0x0) {
          LOCK();
          plVar9 = plStack_78 + 1;
          *(int *)plVar9 = (int)*plVar9 + -1;
          UNLOCK();
          if ((int)*plVar9 == 0) {
            (**(code **)*plStack_78)(plStack_78);
            LOCK();
            piVar1 = (int *)((longlong)plVar7 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*plVar7 + 8))(plVar7);
            }
          }
        }
        lVar6 = lStack_c8;
        if (lStack_c8 == 0) {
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
          plVar12 = plRam0000000180879370;
          lVar6 = lRam0000000180879368;
          if (plRam0000000180879370 != (longlong *)0x0) {
            LOCK();
            *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
            UNLOCK();
          }
          if (lVar6 == 0) {
            if (plVar12 != (longlong *)0x0) {
              LOCK();
              plVar13 = plVar12 + 1;
              *(int *)plVar13 = (int)*plVar13 + -1;
              UNLOCK();
              if ((int)*plVar13 == 0) {
                (**(code **)*plVar12)(plVar12);
                LOCK();
                piVar1 = (int *)((longlong)plVar12 + 0xc);
                *piVar1 = *piVar1 + -1;
                UNLOCK();
                if (*piVar1 == 0) {
                  (**(code **)(*plVar12 + 8))(plVar12);
                }
              }
            }
          }
          else {
            iVar4 = *(int *)(lVar6 + 0x40);
            if (plVar12 != (longlong *)0x0) {
              LOCK();
              plVar7 = plVar12 + 1;
              *(int *)plVar7 = (int)*plVar7 + -1;
              UNLOCK();
              if ((int)*plVar7 == 0) {
                (**(code **)*plVar12)(plVar12);
                LOCK();
                piVar1 = (int *)((longlong)plVar12 + 0xc);
                *piVar1 = *piVar1 + -1;
                UNLOCK();
                if (*piVar1 == 0) {
                  (**(code **)(*plVar12 + 8))(plVar12);
                }
              }
            }
            if (iVar4 < 5) {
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
              uStack_e0 = (undefined4)plVar13[2];
              uStack_e8 = 0x163;
              FUN_18057a4b0(0x180879360,4,&UNK_1807da648,&UNK_1807e9db0);
            }
          }
          if (0xf < uStack_58) {
            __3_YAXPEAX_Z(CONCAT71(uStack_6f,uStack_70));
          }
          uStack_58 = 0xf;
          uStack_60 = 0;
          uStack_70 = 0;
          goto code_r0x000180698d3a;
        }
        uVar10 = FUN_1806560b0(lStack_c8,auStack_50);
        (**(code **)(*plStack_b8 + 0x118))(plStack_b8,(int)plVar13[2],uVar10);
        if (0xf < uStack_38) {
          __3_YAXPEAX_Z(auStack_50[0]);
        }
        *(undefined4 *)(lVar6 + 0x1ac) = uVar3;
        puVar2 = (undefined1 *)(lVar6 + 0x1b0);
        if (puVar2 != &uStack_70) {
          FUN_180577f30(puVar2,&uStack_70,0,0xffffffffffffffff);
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
        plVar7 = plRam0000000180879370;
        lVar6 = lRam0000000180879368;
        if (plRam0000000180879370 != (longlong *)0x0) {
          LOCK();
          *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
          UNLOCK();
        }
        if (lVar6 == 0) {
          if (plVar7 != (longlong *)0x0) {
            LOCK();
            plVar9 = plVar7 + 1;
            *(int *)plVar9 = (int)*plVar9 + -1;
            UNLOCK();
            if ((int)*plVar9 == 0) {
              (**(code **)*plVar7)(plVar7);
              LOCK();
              piVar1 = (int *)((longlong)plVar7 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plVar7 + 8))(plVar7);
              }
            }
          }
        }
        else {
          iVar4 = *(int *)(lVar6 + 0x40);
          if (plVar7 != (longlong *)0x0) {
            LOCK();
            plVar9 = plVar7 + 1;
            *(int *)plVar9 = (int)*plVar9 + -1;
            UNLOCK();
            if ((int)*plVar9 == 0) {
              (**(code **)*plVar7)(plVar7);
              LOCK();
              piVar1 = (int *)((longlong)plVar7 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plVar7 + 8))(plVar7);
              }
            }
          }
          if (iVar4 < 2) {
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
            uStack_d8 = (undefined4)plVar13[2];
            uStack_e8 = 0x16a;
            uStack_e0 = uVar3;
            FUN_18057a4b0(0x180879360,1,&UNK_1807e9e30,&UNK_1807e9db0);
          }
        }
        plVar13 = (longlong *)*plVar13;
        param_1 = uStack_90;
        param_2 = plStack_98;
      } while (plVar13 != (longlong *)plVar12[5]);
    }
    if (0xf < uStack_58) {
      __3_YAXPEAX_Z(CONCAT71(uStack_6f,uStack_70));
    }
    plVar13 = plStack_b0;
    uStack_58 = 0xf;
    uStack_60 = 0;
    uStack_70 = 0;
    if (plStack_b0 != (longlong *)0x0) {
      LOCK();
      plVar7 = plStack_b0 + 1;
      *(int *)plVar7 = (int)*plVar7 + -1;
      UNLOCK();
      if ((int)*plVar7 == 0) {
        (**(code **)*plStack_b0)(plStack_b0);
        LOCK();
        piVar1 = (int *)((longlong)plVar13 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*plStack_b0 + 8))();
        }
      }
    }
    if (*(char *)((longlong)plVar12 + 0x19) == '\0') {
      plVar13 = (longlong *)plVar12[2];
      if (*(char *)((longlong)plVar13 + 0x19) == '\0') {
        cVar8 = *(char *)(*plVar13 + 0x19);
        plVar12 = plVar13;
        plVar13 = (longlong *)*plVar13;
        while (cVar8 == '\0') {
          cVar8 = *(char *)(*plVar13 + 0x19);
          plVar12 = plVar13;
          plVar13 = (longlong *)*plVar13;
        }
      }
      else {
        cVar8 = *(char *)(plVar12[1] + 0x19);
        plVar7 = (longlong *)plVar12[1];
        plVar13 = plVar12;
        while ((plVar12 = plVar7, cVar8 == '\0' && (plVar13 == (longlong *)plVar12[2]))) {
          cVar8 = *(char *)(plVar12[1] + 0x19);
          plVar7 = (longlong *)plVar12[1];
          plVar13 = plVar12;
        }
      }
    }
    bVar14 = plVar12 == (longlong *)*param_2;
  } while( true );
}

