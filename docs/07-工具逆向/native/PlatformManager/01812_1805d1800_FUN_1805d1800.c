
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805d1800(undefined8 param_1,longlong param_2,longlong *param_3)

{
  longlong lVar1;
  code *pcVar2;
  char cVar3;
  undefined4 uVar4;
  int iVar5;
  undefined8 uVar6;
  longlong lVar7;
  longlong lVar8;
  longlong lVar9;
  longlong lVar10;
  char *pcVar11;
  longlong *plVar12;
  longlong lVar13;
  undefined8 extraout_XMM0_Qa;
  undefined1 auStack_f8 [32];
  undefined4 uStack_d8;
  undefined *puStack_d0;
  undefined8 uStack_c8;
  undefined8 uStack_b8;
  undefined8 uStack_b0;
  undefined1 uStack_a8;
  undefined7 uStack_a7;
  undefined8 uStack_98;
  ulonglong uStack_90;
  undefined1 uStack_88;
  undefined7 uStack_87;
  undefined8 uStack_78;
  ulonglong uStack_70;
  undefined1 uStack_68;
  undefined7 uStack_67;
  undefined8 uStack_58;
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  uStack_c8 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_f8;
  if (param_2 == 0) {
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar6 = FUN_18057a310();
      uStack_d8 = 0x122f;
      FUN_18057a4b0(uVar6,4,&UNK_1807d1cf0,&UNK_1807d4208);
    }
  }
  else {
    lVar7 = FUN_1806ac6c0(param_2,&UNK_1807d4188);
    if (lVar7 != 0) {
      for (plVar12 = *(longlong **)(lVar7 + 0x28); plVar12 != (longlong *)0x0;
          plVar12 = (longlong *)plVar12[9]) {
        lVar7 = (**(code **)(*plVar12 + 0x30))(plVar12);
        if (lVar7 != 0) {
          lVar7 = (**(code **)(*plVar12 + 0x30))(plVar12);
          if (lVar7 != 0) {
            plVar12 = *(longlong **)(lVar7 + 0x28);
            if (plVar12 == (longlong *)0x0) goto code_r0x0001805d1e44;
            goto code_r0x0001805d18e0;
          }
          break;
        }
      }
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 != '\0') {
        uVar6 = FUN_18057a310();
        uStack_d8 = 0x123d;
        FUN_18057a4b0(uVar6,4,&UNK_1807d1c80,&UNK_1807d4208);
      }
    }
  }
  goto code_r0x0001805d1e44;
code_r0x0001805d191b:
  uStack_90 = 0xf;
  uStack_98 = 0;
  uStack_a8 = 0;
  uStack_70 = 0xf;
  uStack_78 = 0;
  uStack_88 = 0;
  uStack_50 = 0xf;
  uStack_58 = 0;
  uStack_68 = 0;
  uStack_b8 = _UNK_1807ee880;
  uStack_b0 = _UNK_1807ee888;
  lVar1 = lVar7 + 0x50;
  for (lVar9 = *(longlong *)(lVar7 + 0x88); lVar9 != lVar1; lVar9 = *(longlong *)(lVar9 + 0x38)) {
    lVar8 = lVar13;
    while (lVar10 = lVar8 + 1,
          *(char *)(*(longlong *)(lVar9 + 0x20) + 0x10 + lVar8) == (&UNK_1807d1d64)[lVar8]) {
      lVar8 = lVar10;
      if (lVar10 == 6) {
        if (*(longlong *)(lVar9 + 0x28) == -0x10) goto code_r0x0001805d1db6;
        uVar4 = atoi();
        uStack_b8 = CONCAT44(uStack_b8._4_4_,uVar4);
        lVar9 = *(longlong *)(lVar7 + 0x88);
        goto code_r0x0001805d19b8;
      }
    }
  }
code_r0x0001805d1db6:
  cVar3 = FUN_18057a5b0(4);
  if (cVar3 != '\0') {
    uVar6 = FUN_18057a310();
    puStack_d0 = &UNK_1807d1d64;
    uStack_d8 = 0x124c;
    goto code_r0x0001805d1de0;
  }
  goto code_r0x0001805d1df9;
code_r0x0001805d19b8:
  if (lVar9 == lVar1) goto code_r0x0001805d1d91;
  lVar8 = lVar13;
  while (lVar10 = lVar8 + 1,
        *(char *)(*(longlong *)(lVar9 + 0x20) + 0x10 + lVar8) == (&UNK_1807d1d14)[lVar8]) {
    lVar8 = lVar10;
    if (lVar10 == 5) {
      if (*(longlong *)(lVar9 + 0x28) == -0x10) goto code_r0x0001805d1d91;
      uVar4 = atoi();
      uStack_b8 = CONCAT44(uVar4,(undefined4)uStack_b8);
      lVar9 = *(longlong *)(lVar7 + 0x88);
      goto code_r0x0001805d1a07;
    }
  }
  lVar9 = *(longlong *)(lVar9 + 0x38);
  goto code_r0x0001805d19b8;
code_r0x0001805d1d91:
  cVar3 = FUN_18057a5b0(4);
  if (cVar3 == '\0') goto code_r0x0001805d1df9;
  uVar6 = FUN_18057a310();
  puStack_d0 = &UNK_1807d1d14;
  uStack_d8 = 0x1254;
  goto code_r0x0001805d1de0;
code_r0x0001805d1a07:
  if (lVar9 == lVar1) goto code_r0x0001805d1d6c;
  lVar8 = lVar13;
  do {
    lVar10 = lVar8 + 1;
    if (*(char *)(*(longlong *)(lVar9 + 0x20) + 0x10 + lVar8) != (&UNK_1807d1d1c)[lVar8])
    goto code_r0x0001805d1a37;
    lVar8 = lVar10;
  } while (lVar10 != 5);
  pcVar11 = (char *)(*(longlong *)(lVar9 + 0x28) + 0x10);
  if (pcVar11 == (char *)0x0) goto code_r0x0001805d1d6c;
  if (*pcVar11 != '\0') {
    lVar9 = -1;
    do {
      lVar9 = lVar9 + 1;
    } while (pcVar11[lVar9] != '\0');
  }
  FUN_180577de0(&uStack_a8);
  lVar9 = *(longlong *)(lVar7 + 0x88);
  do {
    if (lVar9 == lVar1) {
code_r0x0001805d1d3c:
      cVar3 = FUN_18057a5b0(4);
      if (cVar3 == '\0') goto code_r0x0001805d1df9;
      uVar6 = FUN_18057a310();
      puStack_d0 = &UNK_1807d1d70;
      uStack_d8 = 0x1264;
      goto code_r0x0001805d1de0;
    }
    iVar5 = func_0x0001807466d6(*(longlong *)(lVar9 + 0x20) + 0x10,&UNK_1807d1d70);
    if (iVar5 == 0) goto code_r0x0001805d1a9e;
    lVar9 = *(longlong *)(lVar9 + 0x38);
  } while( true );
code_r0x0001805d1a37:
  lVar9 = *(longlong *)(lVar9 + 0x38);
  goto code_r0x0001805d1a07;
code_r0x0001805d1d6c:
  cVar3 = FUN_18057a5b0(4);
  if (cVar3 == '\0') goto code_r0x0001805d1df9;
  uVar6 = FUN_18057a310();
  puStack_d0 = &UNK_1807d1d1c;
  uStack_d8 = 0x125c;
code_r0x0001805d1de0:
  FUN_18057a4b0(uVar6,4,&UNK_1807d1d28,&UNK_1807d4208);
code_r0x0001805d1df9:
  FUN_18059dd70(&uStack_b8);
  goto code_r0x0001805d1e44;
code_r0x0001805d1a9e:
  pcVar11 = (char *)(*(longlong *)(lVar9 + 0x28) + 0x10);
  if (pcVar11 == (char *)0x0) goto code_r0x0001805d1d3c;
  lVar9 = lVar13;
  if (*pcVar11 != '\0') {
    lVar9 = -1;
    do {
      lVar9 = lVar9 + 1;
    } while (pcVar11[lVar9] != '\0');
  }
  FUN_180577de0(&uStack_88,pcVar11,lVar9);
  lVar9 = *(longlong *)(lVar7 + 0x88);
code_r0x0001805d1ad7:
  if (lVar9 == lVar1) {
code_r0x0001805d1d10:
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar6 = FUN_18057a310();
      puStack_d0 = &UNK_1807d1de8;
      uStack_d8 = 0x126c;
      goto code_r0x0001805d1de0;
    }
    goto code_r0x0001805d1df9;
  }
  lVar8 = lVar13;
  do {
    lVar10 = lVar8 + 1;
    if (*(char *)(*(longlong *)(lVar9 + 0x20) + 0x10 + lVar8) != (&UNK_1807d1de8)[lVar8])
    goto code_r0x0001805d1b07;
    lVar8 = lVar10;
  } while (lVar10 != 5);
  pcVar11 = (char *)(*(longlong *)(lVar9 + 0x28) + 0x10);
  if (pcVar11 == (char *)0x0) goto code_r0x0001805d1d10;
  lVar9 = lVar13;
  if (*pcVar11 != '\0') {
    lVar9 = -1;
    do {
      lVar9 = lVar9 + 1;
    } while (pcVar11[lVar9] != '\0');
  }
  FUN_180577de0(&uStack_68,pcVar11,lVar9);
  lVar9 = *(longlong *)(lVar7 + 0x88);
  while( true ) {
    if (lVar9 == lVar1) goto code_r0x0001805d1cdd;
    iVar5 = func_0x0001807466d6(*(longlong *)(lVar9 + 0x20) + 0x10,&UNK_1807d4240);
    if (iVar5 == 0) break;
    lVar9 = *(longlong *)(lVar9 + 0x38);
  }
  if (*(longlong *)(lVar9 + 0x28) == -0x10) {
code_r0x0001805d1cdd:
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 == '\0') goto code_r0x0001805d1df9;
    uVar6 = FUN_18057a310();
    puStack_d0 = &UNK_1807d4240;
    uStack_d8 = 0x1274;
    goto code_r0x0001805d1de0;
  }
  uVar4 = atoi();
  uStack_b0 = CONCAT44(uStack_b0._4_4_,uVar4);
  lVar9 = *(longlong *)(lVar7 + 0x88);
  while( true ) {
    if (lVar9 == lVar1) goto code_r0x0001805d1caa;
    iVar5 = func_0x0001807466d6(*(longlong *)(lVar9 + 0x20) + 0x10,&UNK_1807d4230);
    if (iVar5 == 0) break;
    lVar9 = *(longlong *)(lVar9 + 0x38);
  }
  if (*(longlong *)(lVar9 + 0x28) == -0x10) {
code_r0x0001805d1caa:
    cVar3 = FUN_18057a5b0(4);
    if (cVar3 != '\0') {
      uVar6 = FUN_18057a310();
      puStack_d0 = &UNK_1807d4230;
      uStack_d8 = 0x127d;
      goto code_r0x0001805d1de0;
    }
    goto code_r0x0001805d1df9;
  }
  uVar4 = atoi();
  uStack_b0 = CONCAT44(uVar4,(undefined4)uStack_b0);
  lVar1 = *param_3;
  lVar9 = FUN_1805a3940(extraout_XMM0_Qa,lVar1,*(undefined8 *)(lVar1 + 8),&uStack_b8);
  if (param_3[1] == 0x1fffffffffffffe) {
    __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
    pcVar2 = (code *)swi(3);
    (*pcVar2)();
    return;
  }
  param_3[1] = param_3[1] + 1;
  *(longlong *)(lVar1 + 8) = lVar9;
  **(longlong **)(lVar9 + 8) = lVar9;
  for (plVar12 = *(longlong **)(lVar7 + 0x48); lVar7 = lVar13, plVar12 != (longlong *)0x0;
      plVar12 = (longlong *)plVar12[9]) {
    lVar7 = (**(code **)(*plVar12 + 0x30))(plVar12);
    if (lVar7 != 0) {
      lVar7 = (**(code **)(*plVar12 + 0x30))(plVar12);
      break;
    }
  }
  if (0xf < uStack_50) {
    __3_YAXPEAX_Z(CONCAT71(uStack_67,uStack_68));
  }
  uStack_50 = 0xf;
  uStack_58 = 0;
  uStack_68 = 0;
  if (0xf < uStack_70) {
    __3_YAXPEAX_Z(CONCAT71(uStack_87,uStack_88));
  }
  uStack_70 = 0xf;
  uStack_78 = 0;
  uStack_88 = 0;
  if (0xf < uStack_90) {
    __3_YAXPEAX_Z(CONCAT71(uStack_a7,uStack_a8));
  }
  if (lVar7 == 0) goto code_r0x0001805d1e44;
  goto code_r0x0001805d191b;
code_r0x0001805d1b07:
  lVar9 = *(longlong *)(lVar9 + 0x38);
  goto code_r0x0001805d1ad7;
  while (plVar12 = (longlong *)plVar12[9], plVar12 != (longlong *)0x0) {
code_r0x0001805d18e0:
    lVar7 = (**(code **)(*plVar12 + 0x30))(plVar12);
    if (lVar7 != 0) {
      lVar7 = (**(code **)(*plVar12 + 0x30))(plVar12);
      if (lVar7 != 0) {
        lVar13 = 0;
        goto code_r0x0001805d191b;
      }
      break;
    }
  }
code_r0x0001805d1e44:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_f8);
  return;
}

