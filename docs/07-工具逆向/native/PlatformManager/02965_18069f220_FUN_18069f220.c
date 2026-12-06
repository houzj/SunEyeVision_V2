
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18069f220(longlong *param_1,char *param_2,undefined4 *param_3)

{
  int *piVar1;
  longlong *plVar2;
  ulonglong uVar3;
  longlong *plVar4;
  longlong *plVar5;
  char cVar6;
  int iVar7;
  uint uVar8;
  longlong lVar9;
  undefined8 uVar10;
  undefined8 *puVar11;
  longlong *plVar12;
  ulonglong uVar13;
  ulonglong uVar14;
  longlong *plVar15;
  undefined4 uVar16;
  undefined4 extraout_XMM0_Da;
  undefined1 auStack_e8 [32];
  ulonglong uStack_c8;
  char *pcStack_c0;
  undefined4 uStack_b8;
  longlong *plStack_a8;
  undefined8 uStack_a0;
  longlong *plStack_98;
  undefined8 uStack_90;
  undefined8 uStack_88;
  undefined8 auStack_80 [3];
  ulonglong uStack_68;
  undefined8 auStack_60 [3];
  ulonglong uStack_48;
  ulonglong uStack_40;
  
  uStack_88 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_e8;
  if (param_2 != (char *)0x0) {
    uStack_a0 = 0;
    plStack_a8 = (longlong *)FUN_18058c5d0(param_1,0,0);
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    uVar16 = FUN_1805dd720(0x180879580,&plStack_a8);
    plVar15 = plStack_a8;
    for (plVar12 = (longlong *)*plStack_a8; plVar12 != plVar15; plVar12 = (longlong *)*plVar12) {
      lVar9 = (**(code **)(*(longlong *)plVar12[2] + 0x100))((longlong *)plVar12[2],auStack_80);
      uStack_c8 = 0;
      if (*param_2 != '\0') {
        uStack_c8 = 0xffffffffffffffff;
        do {
          uStack_c8 = uStack_c8 + 1;
        } while (param_2[uStack_c8] != '\0');
      }
      iVar7 = FUN_180596610(lVar9,0,*(undefined8 *)(lVar9 + 0x10),param_2);
      uVar16 = extraout_XMM0_Da;
      if (0xf < uStack_68) {
        uVar16 = __3_YAXPEAX_Z(auStack_80[0]);
      }
      if (iVar7 == 0) {
        uVar16 = (**(code **)(*(longlong *)plVar12[2] + 0xf0))();
        *param_3 = uVar16;
        cVar6 = FUN_18057a5b0(2);
        if (cVar6 != '\0') {
          uVar16 = (**(code **)(*(longlong *)plVar12[2] + 0xf0))();
          uVar10 = FUN_18057a310();
          uStack_c8 = CONCAT44(uStack_c8._4_4_,0x11c);
          pcStack_c0 = param_2;
          uStack_b8 = uVar16;
          FUN_18057a4b0(uVar10,2,&UNK_1807ea680,&UNK_1807ea6a8);
        }
        goto code_r0x00018069f669;
      }
    }
    plStack_98 = (longlong *)0x0;
    uStack_90 = 0;
    plStack_98 = (longlong *)FUN_18058c5d0(uVar16,0,0);
    (**(code **)(*param_1 + 0x30))(param_1,&plStack_98);
    plVar12 = (longlong *)*plStack_98;
    if (plVar12 != plStack_98) {
      do {
        puVar11 = (undefined8 *)
                  (**(code **)(*(longlong *)plVar12[2] + 0x100))((longlong *)plVar12[2],auStack_60);
        uVar13 = 0;
        if (*param_2 != '\0') {
          uVar13 = 0xffffffffffffffff;
          do {
            uVar13 = uVar13 + 1;
          } while (param_2[uVar13] != '\0');
        }
        uVar3 = puVar11[2];
        if (0xf < (ulonglong)puVar11[3]) {
          puVar11 = (undefined8 *)*puVar11;
        }
        uVar14 = uVar13;
        if (uVar3 < uVar13) {
          uVar14 = uVar3;
        }
        if (uVar14 == 0) {
          uVar8 = 0;
        }
        else {
          uVar8 = func_0x00018074660a(puVar11,param_2);
        }
        if (uVar8 == 0) {
          if (uVar3 < uVar13) {
            uVar8 = 0xffffffff;
          }
          else {
            uVar8 = (uint)(uVar3 != uVar13);
          }
        }
        if (0xf < uStack_48) {
          __3_YAXPEAX_Z(auStack_60[0]);
        }
        if (uVar8 == 0) {
          uVar16 = (**(code **)(*(longlong *)plVar12[2] + 0x58))();
          *param_3 = uVar16;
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
          plVar4 = plRam0000000180879370;
          lVar9 = lRam0000000180879368;
          if (plRam0000000180879370 != (longlong *)0x0) {
            LOCK();
            *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
            UNLOCK();
            plVar15 = plStack_a8;
          }
          if (lVar9 == 0) {
            if (plVar4 != (longlong *)0x0) {
              LOCK();
              plVar12 = plVar4 + 1;
              *(int *)plVar12 = (int)*plVar12 + -1;
              UNLOCK();
              plVar15 = plStack_a8;
              if ((int)*plVar12 == 0) {
                (**(code **)*plVar4)(plVar4);
                LOCK();
                piVar1 = (int *)((longlong)plVar4 + 0xc);
                *piVar1 = *piVar1 + -1;
                UNLOCK();
                plVar15 = plStack_a8;
                if (*piVar1 == 0) {
                  (**(code **)(*plVar4 + 8))(plVar4);
                  plVar15 = plStack_a8;
                }
              }
            }
          }
          else {
            iVar7 = *(int *)(lVar9 + 0x40);
            if (plVar4 != (longlong *)0x0) {
              LOCK();
              plVar15 = plVar4 + 1;
              *(int *)plVar15 = (int)*plVar15 + -1;
              UNLOCK();
              if ((int)*plVar15 == 0) {
                (**(code **)*plVar4)(plVar4);
                LOCK();
                piVar1 = (int *)((longlong)plVar4 + 0xc);
                *piVar1 = *piVar1 + -1;
                UNLOCK();
                if (*piVar1 == 0) {
                  (**(code **)(*plVar4 + 8))(plVar4);
                }
              }
            }
            plVar15 = plStack_a8;
            if (iVar7 < 3) {
              plVar12 = (longlong *)plVar12[2];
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
              uStack_b8 = (**(code **)(*plVar12 + 0x58))(plVar12);
              uStack_c8 = CONCAT44(uStack_c8._4_4_,299);
              pcStack_c0 = param_2;
              FUN_18057a4b0(0x180879360,2,&UNK_1807ea700,&UNK_1807ea6a8);
              plVar15 = plStack_a8;
            }
          }
          break;
        }
        plVar12 = (longlong *)*plVar12;
      } while (plVar12 != plStack_98);
    }
    plVar12 = (longlong *)*plStack_98;
    *plStack_98 = (longlong)plStack_98;
    plStack_98[1] = (longlong)plStack_98;
    uStack_90 = 0;
    if (plVar12 != plStack_98) {
      do {
        plVar4 = (longlong *)*plVar12;
        plVar15 = (longlong *)plVar12[3];
        if (plVar15 != (longlong *)0x0) {
          LOCK();
          plVar5 = plVar15 + 1;
          *(int *)plVar5 = (int)*plVar5 + -1;
          UNLOCK();
          if ((int)*plVar5 == 0) {
            (**(code **)*plVar15)(plVar15);
            LOCK();
            piVar1 = (int *)((longlong)plVar15 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*plVar15 + 8))(plVar15);
            }
          }
        }
        __3_YAXPEAX_Z(plVar12);
        plVar12 = plVar4;
        plVar15 = plStack_a8;
      } while (plVar4 != plStack_98);
    }
    __3_YAXPEAX_Z();
code_r0x00018069f669:
    plVar12 = (longlong *)*plVar15;
    *plVar15 = (longlong)plVar15;
    plVar15[1] = (longlong)plVar15;
    if (plVar12 != plVar15) {
      do {
        plVar4 = (longlong *)*plVar12;
        plVar5 = (longlong *)plVar12[3];
        if (plVar5 != (longlong *)0x0) {
          LOCK();
          plVar2 = plVar5 + 1;
          *(int *)plVar2 = (int)*plVar2 + -1;
          UNLOCK();
          plVar15 = plStack_a8;
          if ((int)*plVar2 == 0) {
            (**(code **)*plVar5)(plVar5);
            LOCK();
            piVar1 = (int *)((longlong)plVar5 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            plVar15 = plStack_a8;
            if (*piVar1 == 0) {
              (**(code **)(*plVar5 + 8))(plVar5);
              plVar15 = plStack_a8;
            }
          }
        }
        __3_YAXPEAX_Z(plVar12);
        plVar12 = plVar4;
      } while (plVar4 != plVar15);
    }
    __3_YAXPEAX_Z(plVar15);
  }
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_e8);
  return;
}

