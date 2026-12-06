
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180631ca0(undefined8 param_1,longlong param_2,undefined8 param_3,longlong param_4,
                  longlong param_5,longlong *param_6)

{
  char *pcVar1;
  longlong *plVar2;
  int *piVar3;
  longlong *plVar4;
  char cVar5;
  undefined4 uVar6;
  int iVar7;
  int iVar8;
  undefined8 uVar9;
  undefined8 *puVar10;
  undefined8 *puVar11;
  undefined8 *puVar12;
  longlong lVar13;
  longlong lVar14;
  undefined1 auStack_108 [32];
  undefined4 uStack_e8;
  undefined *puStack_e0;
  int iStack_d8;
  undefined8 *puStack_c8;
  undefined8 *puStack_c0;
  undefined8 uStack_b8;
  int iStack_b0;
  longlong *plStack_a8;
  longlong *plStack_a0;
  longlong lStack_98;
  longlong *plStack_90;
  longlong *plStack_88;
  undefined8 *puStack_80;
  longlong lStack_78;
  undefined8 uStack_70;
  undefined1 uStack_68;
  undefined7 uStack_67;
  undefined8 uStack_58;
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  uStack_70 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_108;
  plStack_88 = param_6;
  lStack_78 = param_4;
  cVar5 = FUN_18057a5b0(2);
  if (cVar5 != '\0') {
    uVar9 = FUN_18057a310();
    uStack_e8 = 0x1c20;
    FUN_18057a4b0(uVar9,2,&UNK_1807e2da0,&UNK_1807e2cd0);
  }
  puStack_c8 = (undefined8 *)0x0;
  puStack_c0 = (undefined8 *)0x0;
  lVar13 = 0;
  uStack_b8 = 0;
  pcVar1 = (char *)(param_2 + 5);
  uStack_50 = 0xf;
  uStack_58 = 0;
  uStack_68 = 0;
  lVar14 = -1;
  if (*pcVar1 != '\0') {
    lVar13 = -1;
    do {
      lVar13 = lVar13 + 1;
    } while (pcVar1[lVar13] != '\0');
  }
  FUN_180577de0(&uStack_68,pcVar1,lVar13);
  FUN_18058cf50(&uStack_68,&UNK_1807cc60c,&puStack_c8);
  if (0xf < uStack_50) {
    __3_YAXPEAX_Z(CONCAT71(uStack_67,uStack_68));
  }
  puVar12 = puStack_c0;
  puVar11 = puStack_c8;
  if ((ulonglong)((longlong)puStack_c0 - (longlong)puStack_c8 >> 5) < 3) {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar9 = FUN_18057a310();
      puStack_e0 = &UNK_1807e2d88;
      uStack_e8 = 0x1c27;
      FUN_18057a4b0(uVar9,4,&UNK_1807cc748,&UNK_1807e2cd0);
    }
    iVar8 = -0x1fffffff;
    puVar10 = puVar11;
    if (puVar11 != (undefined8 *)0x0) {
      for (; puVar10 != puVar12; puVar10 = puVar10 + 4) {
        if (0xf < (ulonglong)puVar10[3]) {
          __3_YAXPEAX_Z(*puVar10);
        }
        puVar10[3] = 0xf;
        puVar10[2] = 0;
        *(undefined1 *)puVar10 = 0;
      }
      __3_YAXPEAX_Z(puVar11);
    }
  }
  else {
    puVar10 = puStack_c8;
    if (0xf < (ulonglong)puStack_c8[3]) {
      puVar10 = (undefined8 *)*puStack_c8;
    }
    uVar6 = atoi(puVar10);
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    FUN_1805d6520(0x180879580,&plStack_a8,uVar6);
    if (plStack_a8 == (longlong *)0x0) {
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        uVar9 = FUN_18057a310();
        puStack_e0 = &UNK_1807e1128;
        uStack_e8 = 0x1c2b;
        FUN_18057a4b0(uVar9,4,&UNK_1807cc748,&UNK_1807e2cd0);
      }
      plVar4 = plStack_a0;
      puVar10 = puVar11;
      if (plStack_a0 != (longlong *)0x0) {
        LOCK();
        plVar2 = plStack_a0 + 1;
        *(int *)plVar2 = (int)*plVar2 + -1;
        UNLOCK();
        puVar11 = puStack_c8;
        puVar12 = puStack_c0;
        puVar10 = puStack_c8;
        if ((int)*plVar2 == 0) {
          (**(code **)*plStack_a0)(plStack_a0);
          LOCK();
          piVar3 = (int *)((longlong)plVar4 + 0xc);
          *piVar3 = *piVar3 + -1;
          UNLOCK();
          puVar11 = puStack_c8;
          puVar12 = puStack_c0;
          puVar10 = puStack_c8;
          if (*piVar3 == 0) {
            (**(code **)(*plStack_a0 + 8))();
            puVar11 = puStack_c8;
            puVar12 = puStack_c0;
            puVar10 = puStack_c8;
          }
        }
      }
      for (; puVar11 != puVar12; puVar11 = puVar11 + 4) {
        if (0xf < (ulonglong)puVar11[3]) {
          __3_YAXPEAX_Z(*puVar11);
        }
        puVar11[3] = 0xf;
        puVar11[2] = 0;
        *(undefined1 *)puVar11 = 0;
      }
      __3_YAXPEAX_Z(puVar10);
      iVar8 = -0x1ffffcfe;
    }
    else {
      puStack_80 = puVar11 + 4;
      iStack_b0 = FUN_180656940(plStack_a8,puStack_80,puVar11 + 8);
      if (iStack_b0 == 0) {
        iVar8 = *(int *)((longlong)plStack_a8 + 0x1ac);
        if ((iVar8 == -1) && (iVar7 = (**(code **)(*plStack_a8 + 0x68))(plStack_a8), iVar7 != 1)) {
          iVar8 = (**(code **)(*plStack_a8 + 0xf0))(plStack_a8);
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
        plVar4 = plRam0000000180879370;
        lVar13 = lRam0000000180879368;
        puVar10 = puVar11;
        if (plRam0000000180879370 != (longlong *)0x0) {
          LOCK();
          *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
          UNLOCK();
          puVar10 = puStack_c8;
          puVar12 = puStack_c0;
        }
        if (lVar13 == 0) {
          if (plVar4 != (longlong *)0x0) {
            LOCK();
            plVar2 = plVar4 + 1;
            *(int *)plVar2 = (int)*plVar2 + -1;
            UNLOCK();
            puVar10 = puStack_c8;
            puVar12 = puStack_c0;
            if ((int)*plVar2 == 0) {
              (**(code **)*plVar4)(plVar4);
              LOCK();
              piVar3 = (int *)((longlong)plVar4 + 0xc);
              *piVar3 = *piVar3 + -1;
              UNLOCK();
              puVar10 = puStack_c8;
              puVar12 = puStack_c0;
              if (*piVar3 == 0) {
                (**(code **)(*plVar4 + 8))(plVar4);
                puVar10 = puStack_c8;
                puVar12 = puStack_c0;
              }
            }
          }
        }
        else {
          iVar7 = *(int *)(lVar13 + 0x40);
          if (plVar4 != (longlong *)0x0) {
            LOCK();
            plVar2 = plVar4 + 1;
            *(int *)plVar2 = (int)*plVar2 + -1;
            UNLOCK();
            if ((int)*plVar2 == 0) {
              (**(code **)*plVar4)(plVar4);
              LOCK();
              piVar3 = (int *)((longlong)plVar4 + 0xc);
              *piVar3 = *piVar3 + -1;
              UNLOCK();
              if (*piVar3 == 0) {
                (**(code **)(*plVar4 + 8))(plVar4);
              }
            }
          }
          puVar10 = puStack_c8;
          puVar12 = puStack_c0;
          if (iVar7 < 3) {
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
            puStack_e0 = (undefined *)CONCAT44(puStack_e0._4_4_,uVar6);
            uStack_e8 = 0x1c37;
            iStack_d8 = iVar8;
            FUN_18057a4b0(0x180879360,2,&UNK_1807e2d48,&UNK_1807e2cd0);
            puVar10 = puStack_c8;
            puVar12 = puStack_c0;
          }
        }
        if ((uRam000000018087957c & 1) == 0) {
          uRam000000018087957c = uRam000000018087957c | 1;
          FUN_1805d2e40();
          FUN_180745c88(&UNK_18075ec30);
        }
        FUN_1805d6520(0x180879580,&lStack_98,iVar8);
        if (lStack_98 != 0) {
          FUN_180657810(lStack_98,uVar6,puStack_80,puVar11 + 8);
        }
        plVar4 = plStack_90;
        if (plStack_90 != (longlong *)0x0) {
          LOCK();
          plVar2 = plStack_90 + 1;
          *(int *)plVar2 = (int)*plVar2 + -1;
          UNLOCK();
          puVar10 = puStack_c8;
          puVar12 = puStack_c0;
          if ((int)*plVar2 == 0) {
            (**(code **)*plStack_90)(plStack_90);
            LOCK();
            piVar3 = (int *)((longlong)plVar4 + 0xc);
            *piVar3 = *piVar3 + -1;
            UNLOCK();
            puVar10 = puStack_c8;
            puVar12 = puStack_c0;
            if (*piVar3 == 0) {
              (**(code **)(*plStack_90 + 8))();
              puVar10 = puStack_c8;
              puVar12 = puStack_c0;
            }
          }
        }
        plVar4 = plStack_a0;
        puVar11 = puVar10;
        if (plStack_a0 != (longlong *)0x0) {
          LOCK();
          plVar2 = plStack_a0 + 1;
          *(int *)plVar2 = (int)*plVar2 + -1;
          UNLOCK();
          puVar10 = puStack_c8;
          puVar12 = puStack_c0;
          puVar11 = puStack_c8;
          if ((int)*plVar2 == 0) {
            (**(code **)*plStack_a0)(plStack_a0);
            LOCK();
            piVar3 = (int *)((longlong)plVar4 + 0xc);
            *piVar3 = *piVar3 + -1;
            UNLOCK();
            puVar10 = puStack_c8;
            puVar12 = puStack_c0;
            puVar11 = puStack_c8;
            if (*piVar3 == 0) {
              (**(code **)(*plStack_a0 + 8))();
              puVar10 = puStack_c8;
              puVar12 = puStack_c0;
              puVar11 = puStack_c8;
            }
          }
        }
        for (; puVar10 != puVar12; puVar10 = puVar10 + 4) {
          if (0xf < (ulonglong)puVar10[3]) {
            __3_YAXPEAX_Z(*puVar10);
          }
          puVar10[3] = 0xf;
          puVar10[2] = 0;
          *(undefined1 *)puVar10 = 0;
        }
        __3_YAXPEAX_Z(puVar11);
        param_4 = lStack_78;
        _snprintf(lStack_78,param_5 + -1,&UNK_1807d7774);
        goto code_r0x0001806322f4;
      }
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        uVar9 = FUN_18057a310();
        puStack_e0 = &UNK_1807e2d70;
        uStack_e8 = 0x1c2e;
        FUN_18057a4b0(uVar9,4,&UNK_1807cc748,&UNK_1807e2cd0);
      }
      plVar4 = plStack_a0;
      puVar10 = puVar11;
      if (plStack_a0 != (longlong *)0x0) {
        LOCK();
        plVar2 = plStack_a0 + 1;
        *(int *)plVar2 = (int)*plVar2 + -1;
        UNLOCK();
        puVar11 = puStack_c8;
        puVar12 = puStack_c0;
        puVar10 = puStack_c8;
        if ((int)*plVar2 == 0) {
          (**(code **)*plStack_a0)(plStack_a0);
          LOCK();
          piVar3 = (int *)((longlong)plVar4 + 0xc);
          *piVar3 = *piVar3 + -1;
          UNLOCK();
          puVar11 = puStack_c8;
          puVar12 = puStack_c0;
          puVar10 = puStack_c8;
          if (*piVar3 == 0) {
            (**(code **)(*plStack_a0 + 8))();
            puVar11 = puStack_c8;
            puVar12 = puStack_c0;
            puVar10 = puStack_c8;
          }
        }
      }
      for (; puVar11 != puVar12; puVar11 = puVar11 + 4) {
        if (0xf < (ulonglong)puVar11[3]) {
          __3_YAXPEAX_Z(*puVar11);
        }
        puVar11[3] = 0xf;
        puVar11[2] = 0;
        *(undefined1 *)puVar11 = 0;
      }
      __3_YAXPEAX_Z(puVar10);
      iVar8 = iStack_b0;
    }
  }
  _snprintf(param_4,param_5 + -1,&UNK_1807d7c04,iVar8);
code_r0x0001806322f4:
  do {
    lVar14 = lVar14 + 1;
  } while (*(char *)(param_4 + lVar14) != '\0');
  *plStack_88 = lVar14;
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_108);
  return;
}

