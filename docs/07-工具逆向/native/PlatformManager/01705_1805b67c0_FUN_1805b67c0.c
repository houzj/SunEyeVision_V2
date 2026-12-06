
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805b67c0(longlong param_1,longlong param_2,int param_3)

{
  longlong *plVar1;
  int *piVar2;
  undefined1 *puVar3;
  longlong lVar4;
  longlong lVar5;
  longlong lVar6;
  ulonglong uVar7;
  longlong *plVar8;
  char cVar9;
  int iVar10;
  undefined4 uVar11;
  undefined8 uVar12;
  undefined8 *puVar13;
  undefined8 *puVar14;
  undefined8 *puVar15;
  longlong lVar16;
  undefined1 auStack_d8 [32];
  undefined4 uStack_b8;
  undefined8 *puStack_b0;
  undefined4 uStack_a8;
  int iStack_98;
  undefined8 *puStack_90;
  undefined8 *puStack_88;
  undefined8 uStack_80;
  longlong lStack_78;
  undefined8 uStack_70;
  undefined1 uStack_68;
  undefined7 uStack_67;
  undefined8 uStack_58;
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  uStack_70 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_d8;
  iStack_98 = param_3;
  cVar9 = FUN_18057a5b0(2);
  if (cVar9 != '\0') {
    uVar12 = FUN_18057a310();
    uStack_b8 = 0x25b;
    FUN_18057a4b0(uVar12,2,&UNK_1807cfc48,&UNK_1807cfc18);
  }
  if (param_2 == 0) goto code_r0x0001805b6cba;
  puStack_90 = (undefined8 *)0x0;
  puStack_88 = (undefined8 *)0x0;
  uStack_80 = 0;
  iVar10 = FUN_18058ce70(param_2,0x400,&UNK_1807cc60c,&puStack_90);
  puVar14 = puStack_88;
  puVar15 = puStack_90;
  if ((iVar10 == 0) && (3 < (ulonglong)((longlong)puStack_88 - (longlong)puStack_90 >> 5))) {
    FUN_1805b73a0(param_1);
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
    plVar8 = plRam0000000180879370;
    lVar4 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
      puVar15 = puStack_90;
      puVar14 = puStack_88;
    }
    if (lVar4 == 0) {
      if (plVar8 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar8 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        puVar15 = puStack_90;
        puVar14 = puStack_88;
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar8)(plVar8);
          LOCK();
          piVar2 = (int *)((longlong)plVar8 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          puVar15 = puStack_90;
          puVar14 = puStack_88;
          if (*piVar2 == 0) {
            (**(code **)(*plVar8 + 8))(plVar8);
            puVar15 = puStack_90;
            puVar14 = puStack_88;
          }
        }
      }
    }
    else {
      iVar10 = *(int *)(lVar4 + 0x40);
      if (plVar8 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar8 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar8)(plVar8);
          LOCK();
          piVar2 = (int *)((longlong)plVar8 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar8 + 8))(plVar8);
          }
        }
      }
      puVar15 = puStack_90;
      puVar14 = puStack_88;
      if (iVar10 < 3) {
        puVar14 = puStack_90;
        if (0xf < (ulonglong)puStack_90[3]) {
          puVar14 = (undefined8 *)*puStack_90;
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
        uStack_b8 = 0x271;
        puStack_b0 = puVar14;
        FUN_18057a4b0(0x180879360,2,&UNK_1807cfd68,&UNK_1807cfc18);
        puVar14 = puStack_88;
      }
    }
    puVar13 = puVar15;
    if (0xf < (ulonglong)puVar15[3]) {
      puVar13 = (undefined8 *)*puVar15;
    }
    uVar11 = atoi(puVar13);
    *(undefined4 *)(param_1 + 0x78) = uVar11;
    lStack_78 = param_2 + 3 + puVar15[10] + puVar15[6] + puVar15[2];
    lVar16 = (longlong)iStack_98;
    lVar4 = puVar15[10];
    lVar5 = puVar15[6];
    lVar6 = puVar15[2];
    uStack_50 = 0xf;
    uStack_58 = 0;
    uStack_68 = 0;
    puVar3 = (undefined1 *)(param_1 + 0x1a0);
    if (puVar3 != &uStack_68) {
      FUN_18059f840(puVar3,&uStack_68);
      uVar12 = *(undefined8 *)(param_1 + 0x1b0);
      *(undefined8 *)(param_1 + 0x1b0) = uStack_58;
      uVar7 = *(ulonglong *)(param_1 + 0x1b8);
      *(ulonglong *)(param_1 + 0x1b8) = uStack_50;
      uStack_58 = uVar12;
      uStack_50 = uVar7;
    }
    if (0xf < uStack_50) {
      __3_YAXPEAX_Z(CONCAT71(uStack_67,uStack_68));
    }
    FUN_180577de0(puVar3,lStack_78,(((lVar16 - lVar4) - lVar5) - lVar6) + -3);
    if ((undefined8 *)(param_1 + 0x10) != puVar15 + 4) {
      FUN_180577f30((undefined8 *)(param_1 + 0x10),puVar15 + 4,0,0xffffffffffffffff);
    }
    if ((undefined8 *)(param_1 + 0x30) != puVar15 + 8) {
      FUN_180577f30((undefined8 *)(param_1 + 0x30),puVar15 + 8,0,0xffffffffffffffff);
    }
    *(undefined2 *)(param_1 + 0xec) = 0;
    *(undefined8 *)(param_1 + 0x174) = 0;
    *(undefined1 *)(param_1 + 0x7d) = 1;
    if ((uRam0000000180879578 & 1) == 0) {
      uRam0000000180879578 = uRam0000000180879578 | 1;
      FUN_1805a6e80();
      FUN_180745c88(&UNK_18075e9f0);
    }
    puVar13 = puVar15;
    if (lRam0000000180879478 != 0) {
      SetEvent();
    }
    for (; puVar13 != puVar14; puVar13 = puVar13 + 4) {
      if (0xf < (ulonglong)puVar13[3]) {
        __3_YAXPEAX_Z(*puVar13);
      }
      puVar13[3] = 0xf;
      puVar13[2] = 0;
      *(undefined1 *)puVar13 = 0;
    }
code_r0x0001805b6c78:
    __3_YAXPEAX_Z(puVar15);
  }
  else {
    cVar9 = FUN_18057a5b0(4);
    if (cVar9 != '\0') {
      uVar12 = FUN_18057a310();
      uStack_a8 = 4;
      uStack_b8 = 0x269;
      puStack_b0 = (undefined8 *)((longlong)puVar14 - (longlong)puVar15 >> 5);
      FUN_18057a4b0(uVar12,4,&UNK_1807cfd28,&UNK_1807cfc18);
    }
    puVar13 = puVar15;
    if (puVar15 != (undefined8 *)0x0) {
      for (; puVar13 != puVar14; puVar13 = puVar13 + 4) {
        if (0xf < (ulonglong)puVar13[3]) {
          __3_YAXPEAX_Z(*puVar13);
        }
        puVar13[3] = 0xf;
        puVar13[2] = 0;
        *(undefined1 *)puVar13 = 0;
      }
      goto code_r0x0001805b6c78;
    }
  }
  cVar9 = FUN_18057a5b0(2);
  if (cVar9 != '\0') {
    uVar12 = FUN_18057a310();
    uStack_b8 = 0x299;
    FUN_18057a4b0(uVar12,2,&UNK_1807cfcf0,&UNK_1807cfc18);
  }
code_r0x0001805b6cba:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_d8);
  return;
}

