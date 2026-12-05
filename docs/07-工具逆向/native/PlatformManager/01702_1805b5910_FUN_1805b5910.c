
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805b5910(longlong param_1,longlong param_2,int param_3)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  ulonglong uVar4;
  longlong *plVar5;
  char cVar6;
  int iVar7;
  undefined8 uVar8;
  undefined8 *puVar9;
  longlong lVar10;
  undefined8 *puVar11;
  ulonglong uVar12;
  undefined8 *puVar13;
  undefined8 *puVar14;
  undefined4 extraout_XMM0_Da;
  undefined4 uVar15;
  undefined1 auStack_d8 [32];
  undefined4 uStack_b8;
  undefined8 *puStack_b0;
  undefined8 *puStack_a8;
  undefined8 *puStack_98;
  undefined8 *puStack_90;
  undefined8 uStack_88;
  int iStack_80;
  longlong lStack_78;
  undefined8 uStack_70;
  undefined1 uStack_68;
  undefined7 uStack_67;
  undefined8 uStack_58;
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  uStack_70 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_d8;
  iStack_80 = param_3;
  lStack_78 = param_2;
  cVar6 = FUN_18057a5b0(2);
  if (cVar6 != '\0') {
    uVar8 = FUN_18057a310();
    uStack_b8 = 0x189;
    FUN_18057a4b0(uVar8,2,&UNK_1807cf910,&UNK_1807cf8e0);
  }
  if (param_1 + 0x208 != param_1 + 0x10) {
    FUN_180577f30(param_1 + 0x208,param_1 + 0x10,0,0xffffffffffffffff);
  }
  puVar14 = (undefined8 *)(param_1 + 0x30);
  if ((undefined8 *)(param_1 + 0x228) != puVar14) {
    FUN_180577f30((undefined8 *)(param_1 + 0x228),puVar14,0,0xffffffffffffffff);
  }
  puStack_98 = (undefined8 *)0x0;
  puStack_90 = (undefined8 *)0x0;
  uStack_88 = 0;
  iVar7 = FUN_18058ce70(param_2,param_3,&UNK_1807cc60c,&puStack_98);
  puVar13 = puStack_90;
  puVar11 = puStack_98;
  if ((iVar7 == 0) && (uVar12 = (longlong)puStack_90 - (longlong)puStack_98 >> 5, 3 < uVar12)) {
    puVar9 = puStack_98;
    if (0xf < (ulonglong)puStack_98[3]) {
      puVar9 = (undefined8 *)*puStack_98;
    }
    iVar7 = atoi(puVar9);
    *(int *)(param_1 + 0x78) = iVar7;
    uVar15 = extraout_XMM0_Da;
    if (iVar7 != 0) {
      uStack_50 = 0xf;
      uStack_58 = 0;
      uStack_68 = 0;
      if ((undefined1 *)(param_1 + 0x180) != &uStack_68) {
        uVar15 = FUN_18059f840((undefined1 *)(param_1 + 0x180),&uStack_68);
        uVar8 = *(undefined8 *)(param_1 + 400);
        *(undefined8 *)(param_1 + 400) = uStack_58;
        uVar4 = *(ulonglong *)(param_1 + 0x198);
        *(ulonglong *)(param_1 + 0x198) = uStack_50;
        uStack_58 = uVar8;
        uStack_50 = uVar4;
      }
      if (0xf < uStack_50) {
        uVar15 = __3_YAXPEAX_Z(CONCAT71(uStack_67,uStack_68));
      }
      if (4 < uVar12) {
        lVar10 = puVar11[0xe] + puVar11[10] + puVar11[2] + puVar11[6] + 4;
        uVar15 = FUN_180577de0(param_1 + 0x180,lStack_78 + lVar10,iStack_80 - lVar10);
      }
    }
    if (puVar14 != puVar11 + 0xc) {
      uVar15 = FUN_180577f30(puVar14,puVar11 + 0xc,0,0xffffffffffffffff);
    }
    iVar7 = FUN_180591770(uVar15,param_1 + 0x1c8);
    if (iVar7 == 0) {
      cVar6 = FUN_18057a5b0(2);
      if (cVar6 != '\0') {
        puVar14 = puVar11 + 8;
        if (0xf < (ulonglong)puVar11[0xb]) {
          puVar14 = (undefined8 *)*puVar14;
        }
        puVar9 = puVar11;
        if (0xf < (ulonglong)puVar11[3]) {
          puVar9 = (undefined8 *)*puVar11;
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
        uStack_b8 = 0x1c9;
        puStack_b0 = puVar9;
        puStack_a8 = puVar14;
        FUN_18057a4b0(0x180879360,2,&UNK_1807cf988,&UNK_1807cf8e0);
      }
      *(undefined1 *)(param_1 + 0xec) = 0;
      iVar7 = FUN_1805b64a0(param_1,puVar11 + 8,puVar11 + 4);
      puVar14 = puVar11;
      if (iVar7 == 0) {
        for (; puVar14 != puVar13; puVar14 = puVar14 + 4) {
          if (0xf < (ulonglong)puVar14[3]) {
            __3_YAXPEAX_Z(*puVar14);
          }
          puVar14[3] = 0xf;
          puVar14[2] = 0;
          *(undefined1 *)puVar14 = 0;
        }
      }
      else {
        for (; puVar14 != puVar13; puVar14 = puVar14 + 4) {
          if (0xf < (ulonglong)puVar14[3]) {
            __3_YAXPEAX_Z(*puVar14);
          }
          puVar14[3] = 0xf;
          puVar14[2] = 0;
          *(undefined1 *)puVar14 = 0;
        }
      }
    }
    else {
      cVar6 = FUN_18057a5b0(4);
      puVar14 = puVar11;
      if (cVar6 != '\0') {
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
        uStack_b8 = 0x1c5;
        FUN_18057a4b0(0x180879360,4,&UNK_1807cfa28,&UNK_1807cf8e0);
      }
      for (; puVar14 != puVar13; puVar14 = puVar14 + 4) {
        if (0xf < (ulonglong)puVar14[3]) {
          __3_YAXPEAX_Z(*puVar14);
        }
        puVar14[3] = 0xf;
        puVar14[2] = 0;
        *(undefined1 *)puVar14 = 0;
      }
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
    plVar5 = plRam0000000180879370;
    lVar10 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
      puVar11 = puStack_98;
      puVar13 = puStack_90;
    }
    if (lVar10 == 0) {
      if (plVar5 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar5 + 1;
        lVar10 = *plVar1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        puVar11 = puStack_98;
        puVar13 = puStack_90;
        if ((int)lVar10 == 1) {
          (**(code **)*plVar5)(plVar5);
          LOCK();
          piVar2 = (int *)((longlong)plVar5 + 0xc);
          iVar7 = *piVar2;
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          puVar11 = puStack_98;
          puVar13 = puStack_90;
          if (iVar7 == 1) {
            (**(code **)(*plVar5 + 8))(plVar5);
            puVar11 = puStack_98;
            puVar13 = puStack_90;
          }
        }
      }
    }
    else {
      iVar7 = *(int *)(lVar10 + 0x40);
      if (plVar5 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar5 + 1;
        lVar10 = *plVar1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)lVar10 == 1) {
          (**(code **)*plVar5)(plVar5);
          LOCK();
          piVar2 = (int *)((longlong)plVar5 + 0xc);
          iVar3 = *piVar2;
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (iVar3 == 1) {
            (**(code **)(*plVar5 + 8))(plVar5);
          }
        }
      }
      puVar13 = puStack_90;
      puVar11 = puStack_98;
      if (iVar7 < 5) {
        lVar10 = (longlong)puStack_90 - (longlong)puStack_98;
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
        puStack_a8 = (undefined8 *)CONCAT44(puStack_a8._4_4_,4);
        uStack_b8 = 0x198;
        puStack_b0 = (undefined8 *)(lVar10 >> 5);
        FUN_18057a4b0(0x180879360,4,&UNK_1807ce8b0,&UNK_1807cf8e0);
      }
    }
    puVar14 = puVar11;
    if (puVar11 == (undefined8 *)0x0) goto code_r0x0001805b5f66;
    for (; puVar14 != puVar13; puVar14 = puVar14 + 4) {
      if (0xf < (ulonglong)puVar14[3]) {
        __3_YAXPEAX_Z(*puVar14);
      }
      puVar14[3] = 0xf;
      puVar14[2] = 0;
      *(undefined1 *)puVar14 = 0;
    }
  }
  __3_YAXPEAX_Z(puVar11);
code_r0x0001805b5f66:
  cVar6 = FUN_18057a5b0(2);
  if (cVar6 != '\0') {
    uVar8 = FUN_18057a310();
    uStack_b8 = 0x1d5;
    FUN_18057a4b0(uVar8,2,&UNK_1807cf9c0,&UNK_1807cf8e0);
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_d8);
  return;
}

