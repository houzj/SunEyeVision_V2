
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180636790(undefined8 param_1,longlong param_2,int param_3,longlong param_4,longlong param_5
                  ,longlong *param_6)

{
  char *pcVar1;
  longlong *plVar2;
  longlong lVar3;
  undefined8 *puVar4;
  char cVar5;
  undefined4 uVar6;
  int iVar7;
  int iVar8;
  undefined8 uVar9;
  undefined8 *puVar10;
  undefined8 *puVar11;
  undefined *puVar12;
  longlong *plVar13;
  longlong lVar14;
  longlong lVar15;
  longlong lVar16;
  undefined4 extraout_XMM0_Da;
  undefined1 auStack_218 [32];
  undefined4 uStack_1f8;
  undefined *puStack_1f0;
  undefined8 *puStack_1e8;
  int iStack_1e0;
  undefined1 uStack_1d8;
  longlong *plStack_1d0;
  longlong lStack_1c8;
  longlong lStack_1c0;
  undefined8 *puStack_1b8;
  undefined8 *puStack_1b0;
  undefined8 uStack_1a8;
  longlong *plStack_1a0;
  undefined8 uStack_198;
  undefined1 uStack_190;
  undefined7 uStack_18f;
  undefined8 uStack_180;
  ulonglong uStack_178;
  undefined1 uStack_170;
  undefined7 uStack_16f;
  undefined8 uStack_160;
  ulonglong uStack_158;
  char acStack_148 [256];
  ulonglong uStack_48;
  
  uStack_198 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_218;
  plStack_1a0 = param_6;
  lStack_1c0 = param_4;
  if ((param_2 == 0) || (param_3 < 4)) {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar9 = FUN_18057a310();
      puStack_1f0 = &UNK_1807e3248;
      uStack_1f8 = 0x1df0;
      FUN_18057a4b0(uVar9,4,&UNK_1807cc748,&UNK_1807e3340);
    }
    goto code_r0x000180636e30;
  }
  cVar5 = FUN_18057a5b0(2);
  if (cVar5 != '\0') {
    uVar9 = FUN_18057a310();
    uStack_1f8 = 0x1df1;
    puStack_1f0 = (undefined *)(param_2 + 5);
    FUN_18057a4b0(uVar9,2,&UNK_1807e3060,&UNK_1807e3340);
  }
  iVar8 = 0;
  puStack_1b8 = (undefined8 *)0x0;
  puStack_1b0 = (undefined8 *)0x0;
  uStack_1a8 = 0;
  pcVar1 = (char *)(param_2 + 5);
  uStack_158 = 0xf;
  lVar14 = 0;
  uStack_160 = 0;
  uStack_170 = 0;
  lVar16 = -1;
  if (*pcVar1 != '\0') {
    lVar14 = -1;
    do {
      lVar14 = lVar14 + 1;
    } while (pcVar1[lVar14] != '\0');
  }
  FUN_180577de0(&uStack_170,pcVar1,lVar14);
  FUN_18058cf50(&uStack_170,&UNK_1807cc60c,&puStack_1b8);
  if (0xf < uStack_158) {
    __3_YAXPEAX_Z(CONCAT71(uStack_16f,uStack_170));
  }
  puVar10 = puStack_1b0;
  puVar4 = puStack_1b8;
  if ((ulonglong)((longlong)puStack_1b0 - (longlong)puStack_1b8 >> 5) < 4) {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar9 = FUN_18057a310();
      puStack_1f0 = &UNK_1807e2f58;
      uStack_1f8 = 0x1df8;
      FUN_18057a4b0(uVar9,4,&UNK_1807cc748,&UNK_1807e3340);
    }
    iVar8 = -0x1fffffff;
    puVar11 = puVar4;
    if (puVar4 != (undefined8 *)0x0) {
      for (; puVar11 != puVar10; puVar11 = puVar11 + 4) {
        if (0xf < (ulonglong)puVar11[3]) {
          __3_YAXPEAX_Z(*puVar11);
        }
        puVar11[3] = 0xf;
        puVar11[2] = 0;
        *(undefined1 *)puVar11 = 0;
      }
code_r0x000180636da7:
      __3_YAXPEAX_Z(puVar4);
    }
code_r0x000180636db0:
    lVar14 = lStack_1c0;
    _snprintf(lStack_1c0,param_5 + -1,&UNK_1807d7c04,iVar8);
  }
  else {
    puVar11 = puStack_1b8;
    if (0xf < (ulonglong)puStack_1b8[3]) {
      puVar11 = (undefined8 *)*puStack_1b8;
    }
    uVar6 = atoi(puVar11);
    plStack_1d0 = (longlong *)0x0;
    lStack_1c8 = 0;
    plStack_1d0 = (longlong *)FUN_180596c10(extraout_XMM0_Da,0,0);
    FUN_180636e60(param_1,uVar6,puVar4 + 4,&plStack_1d0);
    if (lStack_1c8 == 0) {
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        uVar9 = FUN_18057a310();
        puStack_1f0 = &UNK_1807e3040;
        uStack_1f8 = 0x1e00;
        FUN_18057a4b0(uVar9,4,&UNK_1807cc748,&UNK_1807e3340);
      }
      iVar8 = -0x1ffffce5;
      plVar13 = (longlong *)*plStack_1d0;
      *plStack_1d0 = (longlong)plStack_1d0;
      plStack_1d0[1] = (longlong)plStack_1d0;
      lStack_1c8 = 0;
      if (plVar13 != plStack_1d0) {
        do {
          plVar2 = (longlong *)*plVar13;
          if (0xf < (ulonglong)plVar13[6]) {
            __3_YAXPEAX_Z(plVar13[3]);
          }
          plVar13[6] = 0xf;
          plVar13[5] = 0;
          *(undefined1 *)(plVar13 + 3) = 0;
          __3_YAXPEAX_Z(plVar13);
          plVar13 = plVar2;
        } while (plVar2 != plStack_1d0);
      }
      __3_YAXPEAX_Z();
      for (puVar11 = puVar4; puVar11 != puVar10; puVar11 = puVar11 + 4) {
        if (0xf < (ulonglong)puVar11[3]) {
          __3_YAXPEAX_Z(*puVar11);
        }
        puVar11[3] = 0xf;
        puVar11[2] = 0;
        *(undefined1 *)puVar11 = 0;
      }
      goto code_r0x000180636da7;
    }
    puVar11 = puVar4 + 0xc;
    if (0xf < (ulonglong)puVar4[0xf]) {
      puVar11 = (undefined8 *)*puVar11;
    }
    iVar7 = atoi(puVar11);
    uStack_1d8 = iVar7 != 0;
    uStack_178 = 0xf;
    uStack_180 = 0;
    uStack_190 = 0;
    FUN_180577de0(&uStack_190,&UNK_1807e3320,0x19);
    acStack_148[0] = '\0';
    func_0x000180746610(acStack_148 + 1,0,0xff);
    plVar2 = plStack_1d0;
    for (plVar13 = (longlong *)*plStack_1d0; plVar13 != plVar2; plVar13 = (longlong *)*plVar13) {
      _snprintf(acStack_148,0xff,&UNK_1807e3318,(int)plVar13[2]);
      if (acStack_148[0] == '\0') {
        lVar15 = 0;
      }
      else {
        lVar14 = -1;
        do {
          lVar15 = lVar14 + 1;
          lVar3 = lVar14 + 1;
          lVar14 = lVar15;
        } while (acStack_148[lVar3] != '\0');
      }
      uVar6 = FUN_180581e20(&uStack_190,acStack_148,lVar15);
      if ((uRam0000000180976944 & 1) == 0) {
        uRam0000000180976944 = uRam0000000180976944 | 1;
        puRam0000000180976948 = &UNK_1807ecd40;
        uRam0000000180976950 = 0;
        uRam0000000180976958 = 0;
        uVar6 = FUN_180745c88(FUN_18075fac0);
      }
      iVar8 = FUN_1806b1b80(uVar6,(int)plVar13[2],puVar4 + 8,uStack_1d8);
      if ((iVar8 != 0) && (cVar5 = FUN_18057a5b0(4), cVar5 != '\0')) {
        puVar10 = (undefined8 *)func_0x000180577f10(puVar4 + 8);
        uVar9 = FUN_18057a310();
        puStack_1f0 = (undefined *)CONCAT44(puStack_1f0._4_4_,(int)plVar13[2]);
        uStack_1f8 = 0x1e0d;
        puStack_1e8 = puVar10;
        iStack_1e0 = iVar8;
        FUN_18057a4b0(uVar9,4,&UNK_1807e32e8,&UNK_1807e3340);
      }
      puVar10 = puStack_1b0;
    }
    puVar11 = puVar4 + 8;
    cVar5 = FUN_18057a5b0(2);
    if (cVar5 != '\0') {
      if (0xf < (ulonglong)puVar4[0xb]) {
        puVar11 = (undefined8 *)*puVar11;
      }
      puVar12 = &uStack_190;
      if (0xf < uStack_178) {
        puVar12 = (undefined *)CONCAT71(uStack_18f,uStack_190);
      }
      if ((uRam00000001808793b0 & 1) == 0) {
        uRam00000001808793b0 = uRam00000001808793b0 | 1;
        uRam0000000180879360 = 1;
        uRam0000000180879368 = 0;
        uRam0000000180879370 = 0;
        uRam0000000180879378 = 0;
        uRam0000000180879380 = 0;
        uRam0000000180879388 = 0;
        uRam0000000180879390 = 0;
        uRam0000000180879398 = 0;
        uRam00000001808793a0 = 0;
        FUN_180745c88(&UNK_18075e4e0);
      }
      uStack_1f8 = 0x1e11;
      puStack_1f0 = puVar12;
      puStack_1e8 = puVar11;
      FUN_18057a4b0(0x180879360,2,&UNK_1807e33c0,&UNK_1807e3340);
    }
    if (0xf < uStack_178) {
      __3_YAXPEAX_Z(CONCAT71(uStack_18f,uStack_190));
    }
    uStack_178 = 0xf;
    uStack_180 = 0;
    uStack_190 = 0;
    plVar13 = (longlong *)*plStack_1d0;
    *plStack_1d0 = (longlong)plStack_1d0;
    plStack_1d0[1] = (longlong)plStack_1d0;
    lStack_1c8 = 0;
    if (plVar13 != plStack_1d0) {
      do {
        plVar2 = (longlong *)*plVar13;
        if (0xf < (ulonglong)plVar13[6]) {
          __3_YAXPEAX_Z(plVar13[3]);
        }
        plVar13[6] = 0xf;
        plVar13[5] = 0;
        *(undefined1 *)(plVar13 + 3) = 0;
        __3_YAXPEAX_Z(plVar13);
        plVar13 = plVar2;
      } while (plVar2 != plStack_1d0);
    }
    __3_YAXPEAX_Z();
    for (puVar11 = puVar4; puVar11 != puVar10; puVar11 = puVar11 + 4) {
      if (0xf < (ulonglong)puVar11[3]) {
        __3_YAXPEAX_Z(*puVar11);
      }
      puVar11[3] = 0xf;
      puVar11[2] = 0;
      *(undefined1 *)puVar11 = 0;
    }
    __3_YAXPEAX_Z(puVar4);
    lVar14 = lStack_1c0;
    if (iVar8 != 0) goto code_r0x000180636db0;
    _snprintf(lStack_1c0,param_5 + -1,&UNK_1807d7774);
  }
  do {
    lVar16 = lVar16 + 1;
  } while (*(char *)(lVar14 + lVar16) != '\0');
  *plStack_1a0 = lVar16;
code_r0x000180636e30:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_218);
  return;
}

