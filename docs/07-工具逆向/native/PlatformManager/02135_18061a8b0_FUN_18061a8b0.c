
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18061a8b0(undefined8 param_1,longlong *param_2,longlong param_3,longlong param_4,
                  longlong *param_5)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  longlong lVar4;
  longlong *plVar5;
  ulonglong uVar6;
  char cVar7;
  undefined4 uVar8;
  int iVar9;
  int iVar10;
  uint uVar11;
  undefined8 uVar12;
  undefined8 *puVar13;
  undefined1 *puVar14;
  ulonglong uVar15;
  longlong lVar16;
  undefined1 auStack_c8 [32];
  undefined4 uStack_a8;
  undefined4 uStack_a0;
  longlong lStack_98;
  longlong lStack_88;
  longlong *plStack_80;
  longlong *plStack_78;
  undefined8 uStack_70;
  undefined1 uStack_68;
  undefined7 uStack_67;
  ulonglong uStack_58;
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  uStack_70 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_c8;
  plStack_78 = param_5;
  cVar7 = FUN_18057a5b0(1);
  if (cVar7 != '\0') {
    uVar12 = FUN_18057a310();
    uStack_a8 = 0xae7;
    FUN_18057a4b0(uVar12,1,&UNK_1807df170,&UNK_1807df1a0);
  }
  lVar3 = *param_2;
  lVar16 = -1;
  if ((param_2[1] - lVar3 & 0xffffffffffffffe0U) == 0x60) {
    puVar13 = (undefined8 *)(lVar3 + 0x20);
    if (0xf < *(ulonglong *)(lVar3 + 0x38)) {
      puVar13 = (undefined8 *)*puVar13;
    }
    uVar8 = atoi(puVar13);
    puVar13 = (undefined8 *)(*param_2 + 0x40);
    if (0xf < *(ulonglong *)(*param_2 + 0x58)) {
      puVar13 = (undefined8 *)*puVar13;
    }
    iVar9 = atoi(puVar13);
    uStack_50 = 0xf;
    uStack_58 = 0;
    uStack_68 = 0;
    FUN_180577de0(&uStack_68,&UNK_1807c90ad,0);
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    iVar10 = FUN_1805e5de0(0x180879580,uVar8,iVar9,&uStack_68);
    if (iVar10 == 0) {
      if ((uRam000000018087957c & 1) == 0) {
        uRam000000018087957c = uRam000000018087957c | 1;
        FUN_1805d2e40();
        FUN_180745c88(&UNK_18075ec30);
      }
      FUN_1805dd580(0x180879580,&lStack_88,uVar8);
      uVar6 = uStack_58;
      if (lStack_88 != 0) {
        uVar8 = 0;
        if (iVar9 == 4) {
          puVar14 = &uStack_68;
          if (0xf < uStack_50) {
            puVar14 = (undefined1 *)CONCAT71(uStack_67,uStack_68);
          }
          uVar15 = 4;
          if (uStack_58 < 4) {
            uVar15 = uStack_58;
          }
          if (uVar15 == 0) {
            uVar11 = 0;
          }
          else {
            uVar11 = func_0x00018074660a(puVar14,&UNK_1807c90a8,uVar15);
          }
          if (uVar11 == 0) {
            if (3 < uVar6) {
              uVar11 = (uint)(uVar6 != 4);
              goto code_r0x00018061ab55;
            }
          }
          else {
code_r0x00018061ab55:
            uVar8 = 0;
            if (uVar11 == 0) {
              uVar8 = 1;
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
          plVar5 = plRam0000000180879370;
          lVar3 = lRam0000000180879368;
          if (plRam0000000180879370 != (longlong *)0x0) {
            LOCK();
            *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
            UNLOCK();
          }
          if (lVar3 == 0) {
            if (plVar5 != (longlong *)0x0) {
              LOCK();
              plVar1 = plVar5 + 1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)*plVar1 == 0) {
                (**(code **)*plVar5)(plVar5);
                LOCK();
                piVar2 = (int *)((longlong)plVar5 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (*piVar2 == 0) {
                  (**(code **)(*plVar5 + 8))(plVar5);
                }
              }
            }
          }
          else {
            iVar9 = *(int *)(lVar3 + 0x40);
            if (plVar5 != (longlong *)0x0) {
              LOCK();
              plVar1 = plVar5 + 1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)*plVar1 == 0) {
                (**(code **)*plVar5)(plVar5);
                LOCK();
                piVar2 = (int *)((longlong)plVar5 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (*piVar2 == 0) {
                  (**(code **)(*plVar5 + 8))(plVar5);
                }
              }
            }
            if (iVar9 < 3) {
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
              lStack_98 = CONCAT44(lStack_98._4_4_,uVar8);
              uStack_a0 = *(undefined4 *)(lStack_88 + 0x1a0);
              uStack_a8 = 0x129;
              FUN_18057a4b0(0x180879360,2,&UNK_1807eb640,&UNK_1807eb6d8);
            }
          }
          *(undefined4 *)(lStack_88 + 0x2a4) = uVar8;
        }
        else {
          if (iVar9 != 8) {
            cVar7 = FUN_18057a5b0(4);
            if (cVar7 != '\0') {
              uVar12 = FUN_18057a310();
              uStack_a8 = 0xb0f;
              FUN_18057a4b0(uVar12,4,&UNK_1807df2c0,&UNK_1807df1a0);
            }
            iVar10 = -0x1ffffff9;
            goto code_r0x00018061af20;
          }
          puVar14 = &uStack_68;
          if (0xf < uStack_50) {
            puVar14 = (undefined1 *)CONCAT71(uStack_67,uStack_68);
          }
          uVar8 = atoi(puVar14);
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
          plVar5 = plRam0000000180879370;
          lVar3 = lRam0000000180879368;
          if (plRam0000000180879370 != (longlong *)0x0) {
            LOCK();
            *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
            UNLOCK();
          }
          if (lVar3 == 0) {
            if (plVar5 != (longlong *)0x0) {
              LOCK();
              plVar1 = plVar5 + 1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)*plVar1 == 0) {
                (**(code **)*plVar5)(plVar5);
                LOCK();
                piVar2 = (int *)((longlong)plVar5 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (*piVar2 == 0) {
                  (**(code **)(*plVar5 + 8))(plVar5);
                }
              }
            }
          }
          else {
            iVar9 = *(int *)(lVar3 + 0x40);
            if (plVar5 != (longlong *)0x0) {
              LOCK();
              plVar1 = plVar5 + 1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)*plVar1 == 0) {
                (**(code **)*plVar5)(plVar5);
                LOCK();
                piVar2 = (int *)((longlong)plVar5 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (*piVar2 == 0) {
                  (**(code **)(*plVar5 + 8))(plVar5);
                }
              }
            }
            if (iVar9 < 3) {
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
              lStack_98 = CONCAT44(lStack_98._4_4_,uVar8);
              uStack_a0 = *(undefined4 *)(lStack_88 + 0x1a0);
              uStack_a8 = 0x202;
              FUN_18057a4b0(0x180879360,2,&UNK_1807eb928,&UNK_1807eb900);
            }
          }
          *(undefined4 *)(lStack_88 + 0x2a8) = uVar8;
        }
        lVar16 = -1;
        _snprintf(param_3,param_4 + -1,&UNK_1807d7d24,uVar8);
        plVar5 = plStack_80;
        if (plStack_80 != (longlong *)0x0) {
          LOCK();
          plVar1 = plStack_80 + 1;
          lVar3 = *plVar1;
          *(int *)plVar1 = (int)*plVar1 + -1;
          UNLOCK();
          if ((int)lVar3 == 1) {
            (**(code **)*plStack_80)(plStack_80);
            LOCK();
            piVar2 = (int *)((longlong)plVar5 + 0xc);
            iVar9 = *piVar2;
            *piVar2 = *piVar2 + -1;
            UNLOCK();
            if (iVar9 == 1) {
              (**(code **)(*plStack_80 + 8))();
            }
          }
        }
        if (0xf < uStack_50) {
          __3_YAXPEAX_Z(CONCAT71(uStack_67,uStack_68));
        }
        goto code_r0x00018061af74;
      }
      cVar7 = FUN_18057a5b0(4);
      if (cVar7 != '\0') {
        uVar12 = FUN_18057a310();
        uStack_a8 = 0xafb;
        uStack_a0 = uVar8;
        FUN_18057a4b0(uVar12,4,&UNK_1807ce940,&UNK_1807df1a0);
      }
      iVar10 = -0x1ffffcea;
code_r0x00018061af20:
      plVar5 = plStack_80;
      if (plStack_80 != (longlong *)0x0) {
        LOCK();
        plVar1 = plStack_80 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plStack_80)(plStack_80);
          LOCK();
          piVar2 = (int *)((longlong)plVar5 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plStack_80 + 8))();
          }
        }
      }
    }
    else {
      cVar7 = FUN_18057a5b0(4);
      if (cVar7 != '\0') {
        uVar12 = FUN_18057a310();
        uStack_a8 = 0xaf4;
        uStack_a0 = uVar8;
        FUN_18057a4b0(uVar12,4,&UNK_1807df148,&UNK_1807df1a0);
      }
    }
    if (0xf < uStack_50) {
      __3_YAXPEAX_Z(CONCAT71(uStack_67,uStack_68));
    }
  }
  else {
    iVar10 = -0x1ffffef7;
    cVar7 = FUN_18057a5b0(4);
    if (cVar7 != '\0') {
      lVar3 = param_2[1];
      lVar4 = *param_2;
      uVar12 = FUN_18057a310();
      uStack_a0 = 3;
      uStack_a8 = 0xaed;
      lStack_98 = lVar3 - lVar4 >> 5;
      FUN_18057a4b0(uVar12,4,&UNK_1807deda0,&UNK_1807df1a0);
    }
  }
  _snprintf(param_3,param_4 + -1,&UNK_1807d7c04,iVar10);
code_r0x00018061af74:
  do {
    lVar16 = lVar16 + 1;
  } while (*(char *)(param_3 + lVar16) != '\0');
  *plStack_78 = lVar16;
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_c8);
  return;
}

