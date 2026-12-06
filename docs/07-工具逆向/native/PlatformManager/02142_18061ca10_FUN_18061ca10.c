
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18061ca10(longlong param_1,longlong *param_2,longlong param_3,longlong param_4,
                  longlong *param_5)

{
  int *piVar1;
  longlong *plVar2;
  int iVar3;
  longlong lVar4;
  longlong lVar5;
  longlong *plVar6;
  longlong *plVar7;
  bool bVar8;
  char cVar9;
  int iVar10;
  int iVar11;
  undefined8 uVar12;
  undefined8 *puVar13;
  longlong *plVar14;
  longlong lVar15;
  longlong *plVar16;
  undefined4 extraout_XMM0_Da;
  undefined4 uVar17;
  undefined1 auStack_f8 [32];
  undefined4 uStack_d8;
  undefined8 *puStack_d0;
  undefined8 *puStack_c8;
  int iStack_c0;
  int aiStack_b8 [2];
  longlong *plStack_b0;
  longlong lStack_a8;
  longlong lStack_a0;
  longlong *plStack_98;
  undefined8 uStack_90;
  undefined1 auStack_88 [8];
  longlong *plStack_80;
  undefined8 auStack_78 [3];
  ulonglong uStack_60;
  ulonglong uStack_58;
  
  uStack_90 = 0xfffffffffffffffe;
  uStack_58 = _DAT_1808559e0 ^ (ulonglong)auStack_f8;
  plStack_98 = param_5;
  iVar11 = 0;
  lVar4 = *param_2;
  lVar15 = -1;
  lStack_a0 = param_4;
  if ((param_2[1] - lVar4 & 0xffffffffffffffe0U) == 0x60) {
    aiStack_b8[0] = 1;
    puVar13 = (undefined8 *)(lVar4 + 0x20);
    if (0xf < *(ulonglong *)(lVar4 + 0x38)) {
      puVar13 = (undefined8 *)*puVar13;
    }
    FUN_18061d830(param_1,puVar13,aiStack_b8);
    FUN_18061dad0(param_1);
    puVar13 = (undefined8 *)(*param_2 + 0x40);
    if (0xf < *(ulonglong *)(*param_2 + 0x58)) {
      puVar13 = (undefined8 *)*puVar13;
    }
    iVar10 = atoi(puVar13);
    uVar17 = extraout_XMM0_Da;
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
      uVar17 = FUN_180745c88(&UNK_18075e4e0);
    }
    plVar14 = plRam0000000180879370;
    lVar4 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
    }
    if (lVar4 == 0) {
      if (plVar14 != (longlong *)0x0) {
        LOCK();
        plVar16 = plVar14 + 1;
        *(int *)plVar16 = (int)*plVar16 + -1;
        UNLOCK();
        if ((int)*plVar16 == 0) {
          uVar17 = (**(code **)*plVar14)(plVar14);
          LOCK();
          piVar1 = (int *)((longlong)plVar14 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            uVar17 = (**(code **)(*plVar14 + 8))(plVar14);
          }
        }
      }
    }
    else {
      iVar3 = *(int *)(lVar4 + 0x40);
      if (plVar14 != (longlong *)0x0) {
        LOCK();
        plVar16 = plVar14 + 1;
        *(int *)plVar16 = (int)*plVar16 + -1;
        UNLOCK();
        if ((int)*plVar16 == 0) {
          uVar17 = (**(code **)*plVar14)(plVar14);
          LOCK();
          piVar1 = (int *)((longlong)plVar14 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            uVar17 = (**(code **)(*plVar14 + 8))(plVar14);
          }
        }
      }
      if (iVar3 < 3) {
        puVar13 = (undefined8 *)(*param_2 + 0x20);
        if (0xf < *(ulonglong *)(*param_2 + 0x38)) {
          puVar13 = (undefined8 *)*puVar13;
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
        puStack_c8 = (undefined8 *)CONCAT44(puStack_c8._4_4_,aiStack_b8[0]);
        uStack_d8 = 0xca2;
        puStack_d0 = puVar13;
        iStack_c0 = iVar10;
        uVar17 = FUN_18057a4b0(0x180879360,2,&UNK_1807df8d0,&UNK_1807df750);
      }
    }
    *(int *)(param_1 + 0x7fc1c) = iVar10;
    if (iVar10 == 0) {
      lStack_a8 = 0;
      plStack_b0 = (longlong *)FUN_18058c5d0(uVar17,0,0);
      if ((uRam000000018087957c & 1) == 0) {
        uRam000000018087957c = uRam000000018087957c | 1;
        FUN_1805d2e40();
        FUN_180745c88(&UNK_18075ec30);
      }
      FUN_1805dd720(0x180879580,&plStack_b0);
      bVar8 = false;
      if ((uRam000000018087957c & 1) == 0) {
        uRam000000018087957c = uRam000000018087957c | 1;
        FUN_1805d2e40();
        FUN_180745c88(&UNK_18075ec30);
      }
      plVar14 = plStack_b0;
      if ((cRam00000001808f6938 != '\0') && (iVar11 = 0, lStack_a8 != 0)) {
        for (plVar16 = (longlong *)*plStack_b0; plVar16 != plVar14; plVar16 = (longlong *)*plVar16)
        {
          iVar11 = (**(code **)(*(longlong *)(plVar16[2] + 0x218) + 0x10))();
          if (iVar11 != 0) {
            cVar9 = FUN_18057a5b0(4);
            if (cVar9 != '\0') {
              plVar16 = (longlong *)plVar16[2];
              puVar13 = (undefined8 *)(**(code **)(*plVar16 + 0x100))(plVar16,auStack_78);
              if (0xf < (ulonglong)puVar13[3]) {
                puVar13 = (undefined8 *)*puVar13;
              }
              uVar17 = (**(code **)(*plVar16 + 0xf0))(plVar16);
              uVar12 = FUN_18057a310();
              puStack_d0 = (undefined8 *)CONCAT44(puStack_d0._4_4_,uVar17);
              uStack_d8 = 0xcb2;
              puStack_c8 = puVar13;
              FUN_18057a4b0(uVar12,4,&UNK_1807df898,&UNK_1807df750);
              if (0xf < uStack_60) {
                __3_YAXPEAX_Z(auStack_78[0]);
              }
            }
            bVar8 = true;
            if ((uRam000000018087957c & 1) == 0) {
              uRam000000018087957c = uRam000000018087957c | 1;
              FUN_1805d2e40();
              FUN_180745c88(&UNK_18075ec30);
            }
            uRam00000001808795b0 = 1;
            if (lRam00000001808795a8 != 0) {
              WaitForSingleObject(lRam00000001808795a8,0xffffffff);
              CloseHandle(lRam00000001808795a8);
              lRam00000001808795a8 = 0;
            }
            cRam00000001808f6938 = '\0';
            if (lRam0000000180879590 != 0) {
              HKR_COMM_DestroyHandle();
              lRam0000000180879590 = 0;
            }
            if (lRam00000001808795a0 != 0) {
              HKR_COMM_DestroyHandle();
              lRam00000001808795a0 = 0;
            }
            if ((uRam000000018087957c & 1) == 0) {
              uRam000000018087957c = uRam000000018087957c | 1;
              FUN_1805d2e40();
              FUN_180745c88(&UNK_18075ec30);
            }
            FUN_1805e3c60(0x180879580);
            break;
          }
        }
      }
      if ((uRam0000000180879578 & 1) == 0) {
        uRam0000000180879578 = uRam0000000180879578 | 1;
        FUN_1805a6e80();
        FUN_180745c88(&UNK_18075e9f0);
      }
      puVar13 = (undefined8 *)FUN_1805a8000(0x180879460,auStack_88);
      FUN_1805b7200(*puVar13,!bVar8);
      if (plStack_80 != (longlong *)0x0) {
        LOCK();
        plVar16 = plStack_80 + 1;
        *(int *)plVar16 = (int)*plVar16 + -1;
        UNLOCK();
        plVar14 = plStack_b0;
        if ((int)*plVar16 == 0) {
          (**(code **)*plStack_80)(plStack_80);
          LOCK();
          piVar1 = (int *)((longlong)plStack_80 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          plVar14 = plStack_b0;
          if (*piVar1 == 0) {
            (**(code **)(*plStack_80 + 8))(plStack_80);
            plVar14 = plStack_b0;
          }
        }
      }
      plVar16 = (longlong *)*plVar14;
      *plVar14 = (longlong)plVar14;
      plVar14[1] = (longlong)plVar14;
      if (plVar16 != plVar14) {
        do {
          plVar6 = (longlong *)*plVar16;
          plVar7 = (longlong *)plVar16[3];
          if (plVar7 != (longlong *)0x0) {
            LOCK();
            plVar2 = plVar7 + 1;
            *(int *)plVar2 = (int)*plVar2 + -1;
            UNLOCK();
            plVar14 = plStack_b0;
            if ((int)*plVar2 == 0) {
              (**(code **)*plVar7)(plVar7);
              LOCK();
              piVar1 = (int *)((longlong)plVar7 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              plVar14 = plStack_b0;
              if (*piVar1 == 0) {
                (**(code **)(*plVar7 + 8))(plVar7);
                plVar14 = plStack_b0;
              }
            }
          }
          __3_YAXPEAX_Z(plVar16);
          plVar16 = plVar6;
        } while (plVar6 != plVar14);
      }
      __3_YAXPEAX_Z(plVar14);
    }
    if (aiStack_b8[0] == 0) {
      _snprintf(param_1 + 0x7fbc8,0x3f,&UNK_1807cb8b0);
      FUN_1805ff490(param_1 + 0x228,param_1 + 0x7fbc8);
    }
    if (iVar11 == 0) {
      _snprintf(param_3,lStack_a0 + -1,&UNK_1807d7774);
      goto code_r0x00018061d115;
    }
  }
  else {
    iVar11 = -0x1ffffef7;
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
    plVar14 = plRam0000000180879370;
    lVar4 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
    }
    if (lVar4 == 0) {
      if (plVar14 != (longlong *)0x0) {
        LOCK();
        plVar16 = plVar14 + 1;
        *(int *)plVar16 = (int)*plVar16 + -1;
        UNLOCK();
        if ((int)*plVar16 == 0) {
          (**(code **)*plVar14)(plVar14);
          LOCK();
          piVar1 = (int *)((longlong)plVar14 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar14 + 8))(plVar14);
          }
        }
      }
    }
    else {
      iVar10 = *(int *)(lVar4 + 0x40);
      if (plVar14 != (longlong *)0x0) {
        LOCK();
        plVar16 = plVar14 + 1;
        *(int *)plVar16 = (int)*plVar16 + -1;
        UNLOCK();
        if ((int)*plVar16 == 0) {
          (**(code **)*plVar14)(plVar14);
          LOCK();
          piVar1 = (int *)((longlong)plVar14 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar14 + 8))(plVar14);
          }
        }
      }
      if (iVar10 < 5) {
        lVar4 = param_2[1];
        lVar5 = *param_2;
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
        puStack_d0 = (undefined8 *)CONCAT44(puStack_d0._4_4_,3);
        uStack_d8 = 0xc9a;
        puStack_c8 = (undefined8 *)(lVar4 - lVar5 >> 5);
        FUN_18057a4b0(0x180879360,4,&UNK_1807deda0,&UNK_1807df750);
      }
    }
  }
  _snprintf(param_3,lStack_a0 + -1,&UNK_1807d7c04,iVar11);
code_r0x00018061d115:
  do {
    lVar15 = lVar15 + 1;
  } while (*(char *)(param_3 + lVar15) != '\0');
  *plStack_98 = lVar15;
  FUN_180745b60(uStack_58 ^ (ulonglong)auStack_f8);
  return;
}

