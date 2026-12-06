
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18062fc80(undefined8 param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  char cVar4;
  undefined4 uVar5;
  int iVar6;
  undefined8 uVar7;
  undefined8 *puVar8;
  char *pcVar9;
  ulonglong uVar10;
  undefined8 *puVar11;
  undefined8 *puVar12;
  longlong lVar13;
  longlong lVar14;
  undefined1 auStack_118 [32];
  undefined4 uStack_f8;
  undefined4 uStack_f0;
  undefined1 *puStack_e8;
  undefined8 *puStack_d8;
  undefined8 *puStack_d0;
  undefined8 uStack_c8;
  undefined8 uStack_c0;
  undefined8 auStack_b8 [2];
  undefined8 uStack_a8;
  ulonglong uStack_a0;
  undefined1 uStack_98;
  undefined7 uStack_97;
  undefined8 uStack_88;
  ulonglong uStack_80;
  char cStack_78;
  undefined8 uStack_77;
  undefined8 uStack_6f;
  undefined8 uStack_67;
  undefined8 uStack_5f;
  undefined8 uStack_57;
  undefined8 uStack_4f;
  undefined8 uStack_47;
  undefined4 uStack_3f;
  undefined2 uStack_3b;
  undefined1 uStack_39;
  ulonglong uStack_38;
  
  uStack_c0 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_118;
  puStack_d8 = (undefined8 *)0x0;
  puStack_d0 = (undefined8 *)0x0;
  lVar13 = 0;
  uStack_c8 = 0;
  pcVar9 = (char *)(param_2 + 5);
  uStack_80 = 0xf;
  uStack_88 = 0;
  uStack_98 = 0;
  lVar14 = lVar13;
  if (*pcVar9 != '\0') {
    lVar14 = -1;
    do {
      lVar14 = lVar14 + 1;
    } while (pcVar9[lVar14] != '\0');
  }
  FUN_180577de0(&uStack_98,pcVar9,lVar14);
  FUN_18058cf50(&uStack_98,&UNK_1807cc60c,&puStack_d8);
  if (0xf < uStack_80) {
    __3_YAXPEAX_Z(CONCAT71(uStack_97,uStack_98));
  }
  puVar12 = puStack_d0;
  puVar11 = puStack_d8;
  uVar10 = (longlong)puStack_d0 - (longlong)puStack_d8 >> 5;
  if (uVar10 == 0) {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar7 = FUN_18057a310();
      uStack_f8 = 0x1af5;
      FUN_18057a4b0(uVar7,4,&UNK_1807e2468,&UNK_1807e2a38);
    }
    iVar6 = -0x1fffffe9;
    puVar8 = puVar11;
    if (puVar11 != (undefined8 *)0x0) {
      for (; puVar8 != puVar12; puVar8 = puVar8 + 4) {
        if (0xf < (ulonglong)puVar8[3]) {
          __3_YAXPEAX_Z(*puVar8);
        }
        puVar8[3] = 0xf;
        puVar8[2] = 0;
        *(undefined1 *)puVar8 = 0;
      }
      goto code_r0x000180630038;
    }
  }
  else {
    puVar8 = puStack_d8;
    if (0xf < (ulonglong)puStack_d8[3]) {
      puVar8 = (undefined8 *)*puStack_d8;
    }
    uVar5 = atoi(puVar8);
    uStack_a0 = 0xf;
    uStack_a8 = 0;
    auStack_b8[0]._0_1_ = 0;
    FUN_180577de0(auStack_b8,&UNK_1807c90ad,0);
    if ((1 < uVar10) && (auStack_b8 != puVar11 + 4)) {
      FUN_180577f30(auStack_b8,puVar11 + 4,0,0xffffffffffffffff);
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
    plVar3 = plRam0000000180879370;
    lVar14 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
      puVar12 = puStack_d0;
      puVar11 = puStack_d8;
    }
    if (lVar14 == 0) {
      if (plVar3 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar3 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        puVar12 = puStack_d0;
        puVar11 = puStack_d8;
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar3)(plVar3);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          puVar12 = puStack_d0;
          puVar11 = puStack_d8;
          if (*piVar2 == 0) {
            (**(code **)(*plVar3 + 8))(plVar3);
            puVar12 = puStack_d0;
            puVar11 = puStack_d8;
          }
        }
      }
    }
    else {
      iVar6 = *(int *)(lVar14 + 0x40);
      if (plVar3 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar3 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar3)(plVar3);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar3 + 8))(plVar3);
          }
        }
      }
      puVar12 = puStack_d0;
      puVar11 = puStack_d8;
      if (iVar6 < 3) {
        puVar11 = auStack_b8;
        if (0xf < uStack_a0) {
          puVar11 = (undefined8 *)CONCAT71(auStack_b8[0]._1_7_,(undefined1)auStack_b8[0]);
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
        uStack_f8 = 0x1b00;
        uStack_f0 = uVar5;
        puStack_e8 = (undefined1 *)puVar11;
        FUN_18057a4b0(0x180879360,2,&UNK_1807e2a10,&UNK_1807e2a38);
        puVar12 = puStack_d0;
        puVar11 = puStack_d8;
      }
    }
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    iVar6 = FUN_1805f2da0(0x180879580,uVar5,auStack_b8,param_4);
    if (iVar6 == 0) {
      if (0xf < uStack_a0) {
        __3_YAXPEAX_Z(CONCAT71(auStack_b8[0]._1_7_,(undefined1)auStack_b8[0]));
      }
      uStack_a0 = 0xf;
      uStack_a8 = 0;
      auStack_b8[0]._0_1_ = 0;
      for (puVar8 = puVar11; puVar8 != puVar12; puVar8 = puVar8 + 4) {
        if (0xf < (ulonglong)puVar8[3]) {
          __3_YAXPEAX_Z(*puVar8);
        }
        puVar8[3] = 0xf;
        puVar8[2] = 0;
        *(undefined1 *)puVar8 = 0;
      }
      __3_YAXPEAX_Z(puVar11);
      goto code_r0x000180630106;
    }
    if (0xf < uStack_a0) {
      __3_YAXPEAX_Z(CONCAT71(auStack_b8[0]._1_7_,(undefined1)auStack_b8[0]));
    }
    uStack_a0 = 0xf;
    uStack_a8 = 0;
    auStack_b8[0]._0_1_ = 0;
    for (puVar8 = puVar11; puVar8 != puVar12; puVar8 = puVar8 + 4) {
      if (0xf < (ulonglong)puVar8[3]) {
        __3_YAXPEAX_Z(*puVar8);
      }
      puVar8[3] = 0xf;
      puVar8[2] = 0;
      *(undefined1 *)puVar8 = 0;
    }
code_r0x000180630038:
    __3_YAXPEAX_Z(puVar11);
  }
  cStack_78 = '\0';
  uStack_77 = 0;
  uStack_6f = 0;
  uStack_67 = 0;
  uStack_5f = 0;
  uStack_57 = 0;
  uStack_4f = 0;
  uStack_47 = 0;
  uStack_3f = 0;
  uStack_3b = 0;
  uStack_39 = 0;
  _snprintf(&cStack_78,0x3f,&UNK_1807d7c04,iVar6);
  if (cStack_78 != '\0') {
    lVar14 = -1;
    do {
      lVar13 = lVar14 + 1;
      pcVar9 = (char *)((longlong)&uStack_77 + lVar14);
      lVar14 = lVar13;
    } while (*pcVar9 != '\0');
  }
  FUN_180577de0(param_4,&cStack_78,lVar13);
code_r0x000180630106:
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_118);
  return;
}

