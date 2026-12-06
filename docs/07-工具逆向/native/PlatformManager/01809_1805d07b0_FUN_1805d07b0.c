
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805d07b0(undefined8 param_1,longlong param_2,longlong *param_3)

{
  int *piVar1;
  longlong *plVar2;
  undefined8 *puVar3;
  code *pcVar4;
  undefined8 *puVar5;
  char cVar6;
  int iVar7;
  undefined8 uVar8;
  longlong lVar9;
  undefined1 *puVar10;
  longlong lVar11;
  longlong lVar12;
  longlong lVar13;
  longlong lVar14;
  undefined8 *puVar15;
  char *pcVar16;
  longlong *plVar17;
  undefined8 *puVar18;
  undefined8 *puVar19;
  undefined *puVar20;
  longlong lVar21;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  undefined4 uVar22;
  undefined4 extraout_XMM0_Da_01;
  undefined4 extraout_XMM0_Da_02;
  undefined4 extraout_XMM0_Da_03;
  undefined4 extraout_XMM0_Da_04;
  undefined4 extraout_XMM0_Da_05;
  undefined1 auStack_108 [32];
  longlong lStack_e8;
  undefined *puStack_e0;
  int aiStack_d8 [2];
  longlong lStack_d0;
  undefined8 *puStack_c8;
  longlong lStack_c0;
  longlong *plStack_b8;
  undefined8 *puStack_b0;
  int *piStack_a8;
  undefined8 uStack_a0;
  undefined1 uStack_98;
  undefined7 uStack_97;
  undefined8 uStack_88;
  ulonglong uStack_80;
  longlong *plStack_78;
  longlong lStack_70;
  undefined4 auStack_68 [2];
  undefined1 uStack_60;
  undefined7 uStack_5f;
  undefined8 uStack_50;
  ulonglong uStack_48;
  ulonglong uStack_40;
  
  uStack_a0 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_108;
  plStack_b8 = param_3;
  if (param_2 == 0) {
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      uVar8 = FUN_18057a310();
      lStack_e8 = CONCAT44(lStack_e8._4_4_,0x1179);
      FUN_18057a4b0(uVar8,4,&UNK_1807d4098,&UNK_1807d40c8);
    }
  }
  else {
    lVar9 = FUN_1806ac6c0(param_2,&UNK_1807d3ee0);
    if (lVar9 != 0) {
      lStack_c0 = 0;
      puStack_c8 = (undefined8 *)FUN_1805a1900(extraout_XMM0_Da,0,0);
      uStack_80 = 0xf;
      uStack_88 = 0;
      uStack_98 = 0;
      plStack_78 = (longlong *)0x0;
      lStack_70 = 0;
      plStack_78 = (longlong *)FUN_180596c10(extraout_XMM0_Da_00,0,0);
      uStack_88 = 0;
      puVar10 = &uStack_98;
      if (0xf < uStack_80) {
        puVar10 = (undefined1 *)CONCAT71(uStack_97,uStack_98);
      }
      *puVar10 = 0;
      FUN_1805966b0(&plStack_78);
      uStack_48 = 0xf;
      uStack_50 = 0;
      uStack_60 = 0;
      auStack_68[0] = 0xffffffff;
      FUN_180577de0(&uStack_60,&UNK_1807c90ad,0);
      for (plVar17 = *(longlong **)(lVar9 + 0x28); plVar17 != (longlong *)0x0;
          plVar17 = (longlong *)plVar17[9]) {
        lVar9 = (**(code **)(*plVar17 + 0x30))(plVar17);
        if (lVar9 != 0) goto code_r0x0001805d08fd;
      }
code_r0x0001805d107f:
      if (0xf < uStack_48) {
        __3_YAXPEAX_Z(CONCAT71(uStack_5f,uStack_60));
      }
      uStack_48 = 0xf;
      uStack_50 = 0;
      uStack_60 = 0;
      FUN_1805966b0(&plStack_78);
      __3_YAXPEAX_Z(plStack_78);
      if (0xf < uStack_80) {
        __3_YAXPEAX_Z(CONCAT71(uStack_97,uStack_98));
      }
      uStack_80 = 0xf;
      uStack_88 = 0;
      uStack_98 = 0;
      FUN_18059f090(&puStack_c8);
      __3_YAXPEAX_Z(puStack_c8);
    }
  }
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_108);
  return;
code_r0x0001805d08fd:
  lVar9 = (**(code **)(*plVar17 + 0x30))(plVar17);
  lStack_d0 = lVar9;
  if (lVar9 != 0) {
    FUN_18059f090(&puStack_c8);
    aiStack_d8[0] = 0;
    for (lVar11 = *(longlong *)(lVar9 + 0x88); lVar11 != lVar9 + 0x50;
        lVar11 = *(longlong *)(lVar11 + 0x38)) {
      lVar21 = 0;
      while (lVar14 = lVar21 + 1,
            *(char *)(*(longlong *)(lVar11 + 0x20) + 0x10 + lVar21) == (&UNK_1807d1d64)[lVar21]) {
        lVar21 = lVar14;
        if (lVar14 == 6) {
          if (*(longlong *)(lVar11 + 0x28) == -0x10) goto code_r0x0001805d1034;
          aiStack_d8[0] = atoi();
          puVar5 = puStack_c8;
          plVar17 = *(longlong **)(lVar9 + 0x28);
          goto joined_r0x0001805d0982;
        }
      }
    }
code_r0x0001805d1034:
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      uVar8 = FUN_18057a310();
      puStack_e0 = &UNK_1807d3b58;
      lStack_e8 = CONCAT44(lStack_e8._4_4_,0x1196);
      puVar20 = &UNK_1807d4058;
code_r0x0001805d1065:
      FUN_18057a4b0(uVar8,4,puVar20,&UNK_1807d40c8);
    }
  }
  goto code_r0x0001805d107f;
joined_r0x0001805d0982:
  if (plVar17 == (longlong *)0x0) goto code_r0x0001805d0cb2;
  lVar11 = (**(code **)(*plVar17 + 0x30))(plVar17);
  if (lVar11 != 0) {
    lVar11 = (**(code **)(*plVar17 + 0x30))(plVar17);
    lVar21 = lStack_c0;
    goto joined_r0x0001805d09bb;
  }
  plVar17 = (longlong *)plVar17[9];
  goto joined_r0x0001805d0982;
joined_r0x0001805d09bb:
  if (lVar11 == 0) goto code_r0x0001805d0cb2;
  uStack_88 = 0;
  puVar10 = &uStack_98;
  if (0xf < uStack_80) {
    puVar10 = (undefined1 *)CONCAT71(uStack_97,uStack_98);
  }
  *puVar10 = 0;
  plVar17 = (longlong *)*plStack_78;
  *plStack_78 = (longlong)plStack_78;
  plStack_78[1] = (longlong)plStack_78;
  lStack_70 = 0;
  if (plVar17 != plStack_78) {
    do {
      plVar2 = (longlong *)*plVar17;
      if (0xf < (ulonglong)plVar17[6]) {
        __3_YAXPEAX_Z(plVar17[3]);
      }
      plVar17[6] = 0xf;
      plVar17[5] = 0;
      *(undefined1 *)(plVar17 + 3) = 0;
      __3_YAXPEAX_Z(plVar17);
      plVar17 = plVar2;
    } while (plVar2 != plStack_78);
  }
  lVar9 = *(longlong *)(lVar11 + 0x88);
  while( true ) {
    if (lVar9 == lVar11 + 0x50) goto code_r0x0001805d1001;
    iVar7 = func_0x0001807466d6(*(longlong *)(lVar9 + 0x20) + 0x10,&UNK_1807d3b58);
    if (iVar7 == 0) break;
    lVar9 = *(longlong *)(lVar9 + 0x38);
  }
  pcVar16 = (char *)(*(longlong *)(lVar9 + 0x28) + 0x10);
  if (pcVar16 == (char *)0x0) {
code_r0x0001805d1001:
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 == '\0') goto code_r0x0001805d107f;
    uVar8 = FUN_18057a310();
    puStack_e0 = &UNK_1807d1d14;
    lStack_e8 = CONCAT44(lStack_e8._4_4_,0x11a3);
    puVar20 = &UNK_1807d4018;
    goto code_r0x0001805d1065;
  }
  if (*pcVar16 == '\0') {
    lVar9 = 0;
  }
  else {
    lVar9 = -1;
    do {
      lVar9 = lVar9 + 1;
    } while (pcVar16[lVar9] != '\0');
  }
  uVar22 = FUN_180577de0(&uStack_98,pcVar16,lVar9);
  for (plVar17 = *(longlong **)(lVar11 + 0x28); plVar17 != (longlong *)0x0;
      plVar17 = (longlong *)plVar17[9]) {
    lVar9 = (**(code **)(*plVar17 + 0x30))(plVar17);
    if (lVar9 != 0) {
      lVar9 = (**(code **)(*plVar17 + 0x30))(plVar17);
      uVar22 = extraout_XMM0_Da_02;
      if (lVar9 != 0) goto code_r0x0001805d0af0;
      break;
    }
    uVar22 = extraout_XMM0_Da_01;
  }
code_r0x0001805d0c39:
  lVar9 = FUN_1805a3ce0(uVar22,puVar5,puVar5[1],&uStack_98);
  if (lVar21 == 0x3fffffffffffffe) {
    __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
    pcVar4 = (code *)swi(3);
    (*pcVar4)();
    return;
  }
  lVar21 = lVar21 + 1;
  puVar5[1] = lVar9;
  **(longlong **)(lVar9 + 8) = lVar9;
  plVar17 = *(longlong **)(lVar11 + 0x48);
  lStack_c0 = lVar21;
  while( true ) {
    param_3 = plStack_b8;
    lVar9 = lStack_d0;
    if (plVar17 == (longlong *)0x0) goto code_r0x0001805d0cb2;
    lVar9 = (**(code **)(*plVar17 + 0x30))(plVar17);
    if (lVar9 != 0) break;
    plVar17 = (longlong *)plVar17[9];
  }
  lVar11 = (**(code **)(*plVar17 + 0x30))(plVar17);
  lVar9 = lStack_d0;
  param_3 = plStack_b8;
  goto joined_r0x0001805d09bb;
code_r0x0001805d0af0:
  auStack_68[0] = 0xffffffff;
  FUN_180577de0(&uStack_60,&UNK_1807c90ad,0);
  for (lVar14 = *(longlong *)(lVar9 + 0x88); lVar14 != lVar9 + 0x50;
      lVar14 = *(longlong *)(lVar14 + 0x38)) {
    lVar12 = 0;
    while (lVar13 = lVar12 + 1,
          *(char *)(*(longlong *)(lVar14 + 0x20) + 0x10 + lVar12) == (&UNK_1807d1d64)[lVar12]) {
      lVar12 = lVar13;
      if (lVar13 == 6) {
        if (*(longlong *)(lVar14 + 0x28) == -0x10) goto code_r0x0001805d0ec2;
        auStack_68[0] = atoi();
        lVar14 = *(longlong *)(lVar9 + 0x88);
        goto code_r0x0001805d0b71;
      }
    }
  }
code_r0x0001805d0ec2:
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
  plVar17 = plRam0000000180879370;
  lVar9 = lRam0000000180879368;
  if (plRam0000000180879370 != (longlong *)0x0) {
    LOCK();
    *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
    UNLOCK();
  }
  if (lVar9 == 0) goto code_r0x0001805d0dd7;
  iVar7 = *(int *)(lVar9 + 0x40);
  if (plVar17 != (longlong *)0x0) {
    LOCK();
    plVar2 = plVar17 + 1;
    *(int *)plVar2 = (int)*plVar2 + -1;
    UNLOCK();
    if ((int)*plVar2 == 0) {
      (**(code **)*plVar17)(plVar17);
      LOCK();
      piVar1 = (int *)((longlong)plVar17 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*plVar17 + 8))(plVar17);
      }
    }
  }
  if (4 < iVar7) goto code_r0x0001805d107f;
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
  puStack_e0 = &UNK_1807d1d64;
  lStack_e8 = CONCAT44(lStack_e8._4_4_,0x11b0);
  puVar20 = &UNK_1807d4148;
  uVar8 = 0x180879360;
  goto code_r0x0001805d1065;
code_r0x0001805d0b71:
  if (lVar14 == lVar9 + 0x50) goto code_r0x0001805d0d5f;
  iVar7 = func_0x0001807466d6(*(longlong *)(lVar14 + 0x20) + 0x10,&UNK_1807d3b58);
  if (iVar7 == 0) goto code_r0x0001805d0b98;
  lVar14 = *(longlong *)(lVar14 + 0x38);
  goto code_r0x0001805d0b71;
code_r0x0001805d0b98:
  pcVar16 = (char *)(*(longlong *)(lVar14 + 0x28) + 0x10);
  if (pcVar16 == (char *)0x0) {
code_r0x0001805d0d5f:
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
    plVar17 = plRam0000000180879370;
    lVar9 = lRam0000000180879368;
    if (plRam0000000180879370 != (longlong *)0x0) {
      LOCK();
      *(int *)(plRam0000000180879370 + 1) = (int)plRam0000000180879370[1] + 1;
      UNLOCK();
    }
    if (lVar9 == 0) {
code_r0x0001805d0dd7:
      if (plVar17 != (longlong *)0x0) {
        LOCK();
        plVar2 = plVar17 + 1;
        *(int *)plVar2 = (int)*plVar2 + -1;
        UNLOCK();
        if ((int)*plVar2 == 0) {
          (**(code **)*plVar17)(plVar17);
          LOCK();
          piVar1 = (int *)((longlong)plVar17 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar17 + 8))(plVar17);
          }
        }
      }
      goto code_r0x0001805d107f;
    }
    iVar7 = *(int *)(lVar9 + 0x40);
    if (plVar17 != (longlong *)0x0) {
      LOCK();
      plVar2 = plVar17 + 1;
      *(int *)plVar2 = (int)*plVar2 + -1;
      UNLOCK();
      if ((int)*plVar2 == 0) {
        (**(code **)*plVar17)(plVar17);
        LOCK();
        piVar1 = (int *)((longlong)plVar17 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*plVar17 + 8))(plVar17);
        }
      }
    }
    if (4 < iVar7) goto code_r0x0001805d107f;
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
    puStack_e0 = &UNK_1807d3b58;
    lStack_e8 = CONCAT44(lStack_e8._4_4_,0x11b8);
    puVar20 = &UNK_1807d4148;
    uVar8 = 0x180879360;
    goto code_r0x0001805d1065;
  }
  if (*pcVar16 == '\0') {
    lVar14 = 0;
  }
  else {
    lVar14 = -1;
    do {
      lVar14 = lVar14 + 1;
    } while (pcVar16[lVar14] != '\0');
  }
  uVar22 = FUN_180577de0(&uStack_60,pcVar16,lVar14);
  plVar17 = plStack_78;
  lVar14 = FUN_1805a3c60(uVar22,plStack_78,plStack_78[1],auStack_68);
  if (lStack_70 == 0x492492492492491) {
    __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
    pcVar4 = (code *)swi(3);
    (*pcVar4)();
    return;
  }
  lStack_70 = lStack_70 + 1;
  plVar17[1] = lVar14;
  **(longlong **)(lVar14 + 8) = lVar14;
  plVar17 = *(longlong **)(lVar9 + 0x48);
  uVar22 = extraout_XMM0_Da_03;
  while( true ) {
    if (plVar17 == (longlong *)0x0) goto code_r0x0001805d0c39;
    lVar9 = (**(code **)(*plVar17 + 0x30))(plVar17);
    if (lVar9 != 0) break;
    plVar17 = (longlong *)plVar17[9];
    uVar22 = extraout_XMM0_Da_04;
  }
  lVar9 = (**(code **)(*plVar17 + 0x30))(plVar17);
  uVar22 = extraout_XMM0_Da_05;
  if (lVar9 == 0) goto code_r0x0001805d0c39;
  goto code_r0x0001805d0af0;
code_r0x0001805d0cb2:
  puVar3 = (undefined8 *)*param_3;
  cVar6 = *(char *)((longlong)puVar3[1] + 0x19);
  puVar19 = puVar3;
  puVar18 = (undefined8 *)puVar3[1];
  while (cVar6 == '\0') {
    if (*(int *)(puVar18 + 4) < aiStack_d8[0]) {
      puVar15 = (undefined8 *)puVar18[2];
      puVar18 = puVar19;
    }
    else {
      puVar15 = (undefined8 *)*puVar18;
    }
    puVar19 = puVar18;
    puVar18 = puVar15;
    cVar6 = *(char *)((longlong)puVar15 + 0x19);
  }
  if ((puVar19 == puVar3) || (aiStack_d8[0] < *(int *)(puVar19 + 4))) {
    piStack_a8 = aiStack_d8;
    lStack_e8 = FUN_1805a3670(param_3,aiStack_d8[0],&piStack_a8);
    FUN_1805a36f0(param_3,&puStack_b0,puVar19,lStack_e8 + 0x20);
    puVar19 = puStack_b0;
  }
  if ((undefined8 **)(puVar19 + 5) != &puStack_c8) {
    FUN_1805a2700(puVar19 + 5,*puVar5,puVar5);
  }
  plVar17 = *(longlong **)(lVar9 + 0x48);
  while( true ) {
    if (plVar17 == (longlong *)0x0) goto code_r0x0001805d107f;
    lVar9 = (**(code **)(*plVar17 + 0x30))(plVar17);
    if (lVar9 != 0) break;
    plVar17 = (longlong *)plVar17[9];
  }
  goto code_r0x0001805d08fd;
}

