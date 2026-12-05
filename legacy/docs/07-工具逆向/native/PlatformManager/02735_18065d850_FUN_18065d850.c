
/* WARNING: Removing unreachable block (ram,0x00018065dbb4) */
/* WARNING: Removing unreachable block (ram,0x00018065dbc0) */
/* WARNING: Removing unreachable block (ram,0x00018065dbc9) */
/* WARNING: Removing unreachable block (ram,0x00018065dbee) */
/* WARNING: Removing unreachable block (ram,0x00018065dbf8) */
/* WARNING: Removing unreachable block (ram,0x00018065dbfe) */
/* WARNING: Removing unreachable block (ram,0x00018065dc0b) */
/* WARNING: Removing unreachable block (ram,0x00018065dbd3) */
/* WARNING: Removing unreachable block (ram,0x00018065dbe0) */
/* WARNING: Removing unreachable block (ram,0x00018065dbec) */
/* WARNING: Removing unreachable block (ram,0x00018065dc0e) */
/* WARNING: Removing unreachable block (ram,0x00018065dd94) */
/* WARNING: Removing unreachable block (ram,0x00018065dda0) */
/* WARNING: Removing unreachable block (ram,0x00018065dda9) */
/* WARNING: Removing unreachable block (ram,0x00018065ddce) */
/* WARNING: Removing unreachable block (ram,0x00018065ddd8) */
/* WARNING: Removing unreachable block (ram,0x00018065ddde) */
/* WARNING: Removing unreachable block (ram,0x00018065ddeb) */
/* WARNING: Removing unreachable block (ram,0x00018065ddb3) */
/* WARNING: Removing unreachable block (ram,0x00018065ddc0) */
/* WARNING: Removing unreachable block (ram,0x00018065ddcc) */
/* WARNING: Removing unreachable block (ram,0x00018065ddee) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18065d850(undefined8 param_1,char *param_2,undefined8 param_3,undefined *param_4)

{
  int *piVar1;
  undefined8 *puVar2;
  longlong *plVar3;
  char cVar4;
  int iVar5;
  undefined4 uVar6;
  int iVar7;
  undefined8 uVar8;
  undefined8 *puVar9;
  undefined8 uVar10;
  undefined8 **ppuVar11;
  longlong lVar12;
  undefined4 *puVar13;
  longlong *plVar14;
  longlong *plVar15;
  longlong lVar16;
  undefined4 extraout_XMM0_Da;
  undefined4 uVar17;
  undefined4 extraout_XMM0_Da_00;
  undefined4 extraout_XMM0_Da_01;
  undefined4 extraout_XMM0_Da_02;
  undefined4 extraout_XMM0_Da_03;
  undefined1 auStack_348 [32];
  longlong **pplStack_328;
  undefined *puStack_320;
  undefined8 *puStack_318;
  undefined8 *puStack_308;
  longlong lStack_300;
  longlong *plStack_2f8;
  longlong *plStack_2f0;
  longlong *plStack_2e8;
  undefined8 uStack_2e0;
  undefined8 *puStack_2d8;
  undefined8 *puStack_2d0;
  undefined8 uStack_2c8;
  undefined4 auStack_2c0 [2];
  undefined8 uStack_2b8;
  undefined8 uStack_2b0;
  undefined8 uStack_2a8;
  undefined8 uStack_2a0;
  int iStack_298;
  undefined4 uStack_294;
  undefined1 auStack_290 [8];
  undefined8 uStack_288;
  undefined8 uStack_280;
  int iStack_278;
  undefined8 *puStack_270;
  longlong lStack_268;
  undefined8 *puStack_260;
  undefined8 uStack_258;
  undefined8 uStack_250;
  longlong *plStack_248;
  longlong *plStack_240;
  undefined8 *puStack_238;
  undefined1 *puStack_230;
  undefined1 auStack_228 [16];
  undefined1 *puStack_218;
  undefined1 *puStack_210;
  undefined8 uStack_208;
  int iStack_200;
  undefined8 uStack_1fc;
  undefined2 uStack_1f4;
  int iStack_1f0;
  undefined4 uStack_1ec;
  undefined4 uStack_1e8;
  undefined4 uStack_1e4;
  undefined4 uStack_1e0;
  undefined4 uStack_1dc;
  undefined8 uStack_1d8;
  undefined8 uStack_1d0;
  undefined1 auStack_1c8 [8];
  undefined1 auStack_1c0 [16];
  undefined1 auStack_1b0 [8];
  undefined1 auStack_1a8 [24];
  undefined8 uStack_190;
  undefined1 auStack_180 [8];
  undefined1 uStack_178;
  undefined7 uStack_177;
  undefined8 uStack_168;
  ulonglong uStack_160;
  undefined1 uStack_158;
  undefined7 uStack_157;
  undefined8 uStack_148;
  ulonglong uStack_140;
  undefined1 uStack_138;
  undefined7 uStack_137;
  undefined8 uStack_128;
  ulonglong uStack_120;
  undefined8 auStack_118 [3];
  ulonglong uStack_100;
  undefined1 auStack_f8 [120];
  undefined8 *puStack_80;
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
  
  uStack_190 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_348;
  puStack_2d8 = (undefined8 *)0x0;
  puStack_2d0 = (undefined8 *)0x0;
  lVar12 = 0;
  uStack_2c8 = 0;
  uStack_140 = 0xf;
  uStack_148 = 0;
  uStack_158 = 0;
  lVar16 = lVar12;
  if (*param_2 != '\0') {
    lVar16 = -1;
    do {
      lVar16 = lVar16 + 1;
    } while (param_2[lVar16] != '\0');
  }
  FUN_180577de0(&uStack_158,param_2,lVar16);
  FUN_18058cf50(&uStack_158,&UNK_1807cc60c,&puStack_2d8);
  if (0xf < uStack_140) {
    __3_YAXPEAX_Z(CONCAT71(uStack_157,uStack_158));
  }
  if ((ulonglong)((longlong)puStack_2d0 - (longlong)puStack_2d8 >> 5) < 5) {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar8 = FUN_18057a310();
      pplStack_328 = (longlong **)CONCAT44(pplStack_328._4_4_,0x43a);
      FUN_18057a4b0(uVar8,4,&UNK_1807d6750,&UNK_1807e6a48);
    }
    puVar2 = puStack_2d0;
    puVar9 = puStack_2d8;
    if (puStack_2d8 == (undefined8 *)0x0) goto code_r0x00018065ec30;
    for (; puVar9 != puVar2; puVar9 = puVar9 + 4) {
      if (0xf < (ulonglong)puVar9[3]) {
        __3_YAXPEAX_Z(*puVar9);
      }
      puVar9[3] = 0xf;
      puVar9[2] = 0;
      *(undefined1 *)puVar9 = 0;
    }
code_r0x00018065d9ae:
    __3_YAXPEAX_Z(puStack_2d8);
    goto code_r0x00018065ec30;
  }
  puVar9 = puStack_2d8;
  if (0xf < (ulonglong)puStack_2d8[3]) {
    puVar9 = (undefined8 *)*puStack_2d8;
  }
  auStack_2c0[0] = atoi(puVar9);
  iStack_298 = 1;
  plStack_2f8 = (longlong *)0x0;
  plStack_2f0 = (longlong *)0x0;
  uStack_294 = 0;
  pplStack_328 = &plStack_2f8;
  iVar5 = FUN_1806599c0(pplStack_328,auStack_2c0[0],&iStack_298,&uStack_294);
  if (iVar5 != 0) {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar8 = FUN_18057a310();
      pplStack_328 = (longlong **)CONCAT44(pplStack_328._4_4_,0x445);
      FUN_18057a4b0(uVar8,4,&UNK_1807e65f0,&UNK_1807e6a48);
    }
    plVar15 = plStack_2f0;
    if (plStack_2f0 != (longlong *)0x0) {
      LOCK();
      plVar14 = plStack_2f0 + 1;
      lVar12 = *plVar14;
      *(int *)plVar14 = (int)*plVar14 + -1;
      UNLOCK();
      if ((int)lVar12 == 1) {
        (**(code **)*plStack_2f0)(plStack_2f0);
        LOCK();
        piVar1 = (int *)((longlong)plVar15 + 0xc);
        iVar5 = *piVar1;
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (iVar5 == 1) {
          (**(code **)(*plStack_2f0 + 8))();
        }
      }
    }
    puVar2 = puStack_2d0;
    puVar9 = puStack_2d8;
    if (puStack_2d8 != (undefined8 *)0x0) {
      for (; puVar9 != puVar2; puVar9 = puVar9 + 4) {
        if (0xf < (ulonglong)puVar9[3]) {
          __3_YAXPEAX_Z(*puVar9);
        }
        puVar9[3] = 0xf;
        puVar9[2] = 0;
        *(undefined1 *)puVar9 = 0;
      }
      __3_YAXPEAX_Z(puStack_2d8);
    }
    goto code_r0x00018065ec30;
  }
  puStack_308 = (undefined8 *)0x0;
  lStack_300 = 0;
  puStack_308 = (undefined8 *)FUN_180596d80(&puStack_308);
  FUN_18065cb90(extraout_XMM0_Da,puStack_2d8 + 4,&puStack_308);
  if (lStack_300 == 0) {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar8 = FUN_18057a310();
      pplStack_328 = (longlong **)CONCAT44(pplStack_328._4_4_,0x44e);
      FUN_18057a4b0(uVar8,4,&UNK_1807e6a78,&UNK_1807e6a48);
    }
    cVar4 = *(char *)((longlong)puStack_308[1] + 0x19);
    plVar15 = (longlong *)puStack_308[1];
    while (cVar4 == '\0') {
      FUN_180596c60(&puStack_308,plVar15[2]);
      plVar14 = (longlong *)*plVar15;
      __3_YAXPEAX_Z(plVar15);
      plVar15 = plVar14;
      cVar4 = *(char *)((longlong)plVar14 + 0x19);
    }
    puStack_308[1] = puStack_308;
    *puStack_308 = puStack_308;
    puStack_308[2] = puStack_308;
    lStack_300 = 0;
    __3_YAXPEAX_Z(puStack_308);
    plVar15 = plStack_2f0;
    if (plStack_2f0 != (longlong *)0x0) {
      LOCK();
      plVar14 = plStack_2f0 + 1;
      lVar12 = *plVar14;
      *(int *)plVar14 = (int)*plVar14 + -1;
      UNLOCK();
      if ((int)lVar12 == 1) {
        (**(code **)*plStack_2f0)(plStack_2f0);
        LOCK();
        piVar1 = (int *)((longlong)plVar15 + 0xc);
        iVar5 = *piVar1;
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (iVar5 == 1) {
          (**(code **)(*plStack_2f0 + 8))();
        }
      }
    }
    puVar2 = puStack_2d0;
    puVar9 = puStack_2d8;
    if (puStack_2d8 != (undefined8 *)0x0) {
      for (; puVar9 != puVar2; puVar9 = puVar9 + 4) {
        if (0xf < (ulonglong)puVar9[3]) {
          __3_YAXPEAX_Z(*puVar9);
        }
        puVar9[3] = 0xf;
        puVar9[2] = 0;
        *(undefined1 *)puVar9 = 0;
      }
      __3_YAXPEAX_Z(puStack_2d8);
    }
    goto code_r0x00018065ec30;
  }
  puVar9 = puStack_2d8 + 8;
  if (0xf < (ulonglong)puStack_2d8[0xb]) {
    puVar9 = (undefined8 *)*puVar9;
  }
  atoi(puVar9);
  puVar9 = puStack_2d8 + 0xc;
  if (0xf < (ulonglong)puStack_2d8[0xf]) {
    puVar9 = (undefined8 *)*puVar9;
  }
  iVar5 = atoi(puVar9);
  if (iVar5 != 2) {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar8 = FUN_18057a310();
      pplStack_328 = (longlong **)CONCAT44(pplStack_328._4_4_,0x458);
      FUN_18057a4b0(uVar8,4,&UNK_1807e6a98,&UNK_1807e6a48);
    }
    cVar4 = *(char *)((longlong)puStack_308[1] + 0x19);
    plVar15 = (longlong *)puStack_308[1];
    while (cVar4 == '\0') {
      FUN_180596c60(&puStack_308,plVar15[2]);
      plVar14 = (longlong *)*plVar15;
      __3_YAXPEAX_Z(plVar15);
      plVar15 = plVar14;
      cVar4 = *(char *)((longlong)plVar14 + 0x19);
    }
    puStack_308[1] = puStack_308;
    *puStack_308 = puStack_308;
    puStack_308[2] = puStack_308;
    lStack_300 = 0;
    __3_YAXPEAX_Z(puStack_308);
    plVar15 = plStack_2f0;
    if (plStack_2f0 != (longlong *)0x0) {
      LOCK();
      plVar14 = plStack_2f0 + 1;
      lVar12 = *plVar14;
      *(int *)plVar14 = (int)*plVar14 + -1;
      UNLOCK();
      if ((int)lVar12 == 1) {
        (**(code **)*plStack_2f0)(plStack_2f0);
        LOCK();
        piVar1 = (int *)((longlong)plVar15 + 0xc);
        iVar5 = *piVar1;
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (iVar5 == 1) {
          (**(code **)(*plStack_2f0 + 8))();
        }
      }
    }
    if (puStack_2d8 == (undefined8 *)0x0) goto code_r0x00018065ec30;
    __Orphan_all__Container_base0_std__QEAAXXZ(&puStack_2d8);
    puVar2 = puStack_2d0;
    for (puVar9 = puStack_2d8; puVar9 != puVar2; puVar9 = puVar9 + 4) {
      if (0xf < (ulonglong)puVar9[3]) {
        __3_YAXPEAX_Z(*puVar9);
      }
      puVar9[3] = 0xf;
      puVar9[2] = 0;
      *(undefined1 *)puVar9 = 0;
    }
    goto code_r0x00018065d9ae;
  }
  uStack_160 = 0xf;
  uStack_168 = 0;
  uStack_178 = 0;
  iVar5 = FUN_18058b450(puStack_2d8 + 0x10,&uStack_178);
  if (iVar5 != 0) {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar8 = FUN_18057a310();
      pplStack_328 = (longlong **)CONCAT44(pplStack_328._4_4_,0x460);
      FUN_18057a4b0(uVar8,4,&UNK_1807e6768,&UNK_1807e6a48);
    }
    if (0xf < uStack_160) {
      __3_YAXPEAX_Z(CONCAT71(uStack_177,uStack_178));
    }
    uStack_160 = 0xf;
    uStack_168 = 0;
    uStack_178 = 0;
    FUN_180596730(&puStack_308,auStack_1c0,*puStack_308,puStack_308);
    __3_YAXPEAX_Z(puStack_308);
    plVar15 = plStack_2f0;
    if (plStack_2f0 != (longlong *)0x0) {
      LOCK();
      plVar14 = plStack_2f0 + 1;
      lVar12 = *plVar14;
      *(int *)plVar14 = (int)*plVar14 + -1;
      UNLOCK();
      if ((int)lVar12 == 1) {
        (**(code **)*plStack_2f0)(plStack_2f0);
        LOCK();
        piVar1 = (int *)((longlong)plVar15 + 0xc);
        iVar5 = *piVar1;
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (iVar5 == 1) {
          (**(code **)(*plStack_2f0 + 8))();
        }
      }
    }
    FUN_18059f930(&puStack_2d8);
    goto code_r0x00018065ec30;
  }
  FUN_180576bf0(auStack_f8);
  iVar5 = (int)uStack_168;
  iStack_278 = (int)uStack_168;
  puStack_218 = &uStack_178;
  if (0xf < uStack_160) {
    puStack_218 = (undefined1 *)CONCAT71(uStack_177,uStack_178);
  }
  puStack_210 = puStack_218 + (int)uStack_168;
  uStack_208 = 0;
  iStack_200 = (int)uStack_168;
  uStack_1fc = 0;
  uStack_1f4 = 0;
  iStack_1f0 = (int)uStack_168;
  uStack_1ec = 0;
  uStack_1e8 = 0x4000000;
  uStack_1e4 = 0x2000000;
  uStack_1e0 = uRam0000000180852068;
  uStack_1dc = uRam0000000180852068;
  uStack_1d8 = 0;
  uStack_1d0 = 0;
  FUN_1806f8770(&puStack_218,(int)uStack_168 + 0x400,(int)uStack_168 + 0x400);
  cVar4 = FUN_1806f6080(auStack_f8,&puStack_218);
  if (cVar4 == '\0') {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar8 = FUN_18057a310();
      puStack_320 = (undefined *)CONCAT44(puStack_320._4_4_,iVar5);
      pplStack_328 = (longlong **)CONCAT44(pplStack_328._4_4_,0x46c);
      FUN_18057a4b0(uVar8,4,&UNK_1807e6ac0,&UNK_1807e6a48);
    }
    FUN_1806f7480(&puStack_218);
    FUN_180576d10(auStack_f8);
    if (0xf < uStack_160) {
      __3_YAXPEAX_Z(CONCAT71(uStack_177,uStack_178));
    }
    uStack_160 = 0xf;
    uStack_168 = 0;
    uStack_178 = 0;
    FUN_180596730(&puStack_308,auStack_1b0,*puStack_308,puStack_308);
    __3_YAXPEAX_Z(puStack_308);
    plVar15 = plStack_2f0;
    if (plStack_2f0 != (longlong *)0x0) {
      LOCK();
      plVar14 = plStack_2f0 + 1;
      lVar12 = *plVar14;
      *(int *)plVar14 = (int)*plVar14 + -1;
      UNLOCK();
      if ((int)lVar12 == 1) {
        (**(code **)*plStack_2f0)(plStack_2f0);
        LOCK();
        piVar1 = (int *)((longlong)plVar15 + 0xc);
        iVar5 = *piVar1;
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (iVar5 == 1) {
          (**(code **)(*plStack_2f0 + 8))();
        }
      }
    }
    FUN_18059f930(&puStack_2d8);
    goto code_r0x00018065ec30;
  }
  uVar17 = FUN_1806f7480(&puStack_218);
  uStack_280 = 0;
  uStack_288 = FUN_1805a1a20(uVar17,0,0);
  uVar17 = uStack_294;
  iVar5 = iStack_298;
  puStack_318 = &uStack_288;
  puStack_320 = (undefined *)CONCAT44(puStack_320._4_4_,uStack_294);
  pplStack_328 = (longlong **)CONCAT44(pplStack_328._4_4_,auStack_2c0[0]);
  cVar4 = FUN_18065cc90(extraout_XMM0_Da_00,&puStack_308,auStack_f8,iStack_298);
  if (cVar4 == '\0') {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar8 = FUN_18057a310();
      pplStack_328 = (longlong **)CONCAT44(pplStack_328._4_4_,0x479);
      FUN_18057a4b0(uVar8,4,&UNK_1807e6c60,&UNK_1807e6a48);
    }
    FUN_18059f380(&uStack_288);
    FUN_180576d10(auStack_f8);
    if (0xf < uStack_160) {
      __3_YAXPEAX_Z(CONCAT71(uStack_177,uStack_178));
    }
    uStack_160 = 0xf;
    uStack_168 = 0;
    uStack_178 = 0;
    FUN_180596730(&puStack_308,&puStack_230,*puStack_308,puStack_308);
    __3_YAXPEAX_Z(puStack_308);
    plVar15 = plStack_2f0;
    if (plStack_2f0 != (longlong *)0x0) {
      LOCK();
      plVar14 = plStack_2f0 + 1;
      lVar12 = *plVar14;
      *(int *)plVar14 = (int)*plVar14 + -1;
      UNLOCK();
      if ((int)lVar12 == 1) {
        (**(code **)*plStack_2f0)(plStack_2f0);
        LOCK();
        piVar1 = (int *)((longlong)plVar15 + 0xc);
        iVar5 = *piVar1;
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (iVar5 == 1) {
          (**(code **)(*plStack_2f0 + 8))();
        }
      }
    }
    FUN_18059f930(&puStack_2d8);
    goto code_r0x00018065ec30;
  }
  uStack_250 = 0;
  plStack_248 = (longlong *)0x0;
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
  GetCurrentProcessId();
  puVar9 = (undefined8 *)FUN_18058f9c0(auStack_118);
  uVar6 = GetCurrentProcessId();
  if (0xf < (ulonglong)puVar9[3]) {
    puVar9 = (undefined8 *)*puVar9;
  }
  puStack_320 = (undefined *)CONCAT44(puStack_320._4_4_,uVar6);
  pplStack_328 = (longlong **)&UNK_1807e6c80;
  _snprintf(&cStack_78,0x3f,&UNK_1807cbcd8,puVar9);
  if (0xf < uStack_100) {
    __3_YAXPEAX_Z(auStack_118[0]);
  }
  puVar9 = puStack_80 + 2;
  if (0xf < (ulonglong)puStack_80[3]) {
    puStack_80 = (undefined8 *)*puStack_80;
  }
  pplStack_328 = &plStack_248;
  iVar7 = FUN_18058b5b0(puStack_80,*puVar9,&cStack_78,&uStack_250);
  if (iVar7 == 0) {
    uVar8 = FUN_1805d32d0();
    iVar7 = FUN_1805ea050(uVar8,&uStack_288);
    if (iVar7 == 0) {
      puStack_230 = auStack_1a8;
      uStack_120 = 0xf;
      uStack_128 = 0;
      uStack_138 = 0;
      lVar16 = -1;
      cVar4 = cStack_78;
      while (cVar4 != '\0') {
        lVar12 = lVar16 + 1;
        cVar4 = *(char *)((longlong)&uStack_77 + lVar16);
        lVar16 = lVar12;
      }
      FUN_180577de0(&uStack_138,&cStack_78,lVar12);
      uVar8 = FUN_1805b2c10(auStack_1a8,&uStack_288);
      uVar10 = FUN_1805d32d0();
      iVar7 = FUN_1805f25d0(uVar10,&uStack_138,uVar8);
      if (0xf < uStack_120) {
        __3_YAXPEAX_Z(CONCAT71(uStack_137,uStack_138));
      }
      plVar15 = plStack_2f8;
      if (iVar7 == 0) {
        puStack_238 = (undefined8 *)*puStack_308;
        if (puStack_238 != puStack_308) {
          do {
            FUN_1806a3820(plVar15,*(undefined4 *)((longlong)puStack_238 + 0x1c));
            func_0x000180596580(&puStack_238);
          } while (puStack_238 != puStack_308);
        }
        uStack_2a8 = 0;
        uStack_2a0 = 0;
        uStack_2a8 = FUN_1805a1d90();
        uStack_2b0 = 0;
        uStack_2b8 = FUN_1805a1950(&uStack_2b8,0,0);
        plStack_2e8 = (longlong *)0x0;
        uStack_2e0 = 0;
        plStack_2e8 = (longlong *)FUN_1805a1d40();
        pplStack_328 = &plStack_2e8;
        FUN_18065d200(extraout_XMM0_Da_01,auStack_f8,&uStack_2a8,&uStack_2b8);
        if (iVar5 == 0x14) {
          uVar6 = FUN_1805b4380(&puStack_270,&puStack_308);
          plStack_240 = (longlong *)*plStack_2e8;
          plVar15 = plStack_2e8;
          if (plStack_240 != plStack_2e8) {
            do {
              plVar3 = plStack_240;
              plVar14 = *(longlong **)plStack_240[5];
              if (plVar14 != (longlong *)plStack_240[5]) {
                do {
                  FUN_18065f640(&puStack_270,plVar14 + 2);
                  plVar14 = (longlong *)*plVar14;
                  plVar15 = plStack_2e8;
                } while (plVar14 != (longlong *)plVar3[5]);
              }
              uVar6 = func_0x000180596580(&plStack_240);
            } while (plStack_240 != plVar15);
          }
          if (lStack_268 != 0) {
            uStack_258 = 0;
            puStack_260 = (undefined8 *)FUN_1805a18b0(uVar6,0,0);
            FUN_180660480(&puStack_260,*puStack_260,*puStack_270);
            ppuVar11 = (undefined8 **)FUN_18059f550(&plStack_2e8,auStack_2c0);
            if (ppuVar11 != &puStack_260) {
              FUN_1805a2030(ppuVar11,*puStack_260,puStack_260);
            }
            FUN_18059eef0(&puStack_260);
          }
          FUN_180596730(&puStack_270,auStack_180,*puStack_270,puStack_270);
          __3_YAXPEAX_Z(puStack_270);
        }
        lVar12 = FUN_1805d32d0();
        iVar7 = FUN_180698770(lVar12 + 0x7d490,&plStack_2e8);
        if (iVar7 == 0) {
          uVar8 = FUN_1805d32d0();
          uVar8 = func_0x0001805d55e0(uVar8);
          iVar7 = FUN_180698dd0(uVar8,&uStack_2a8);
          if (iVar7 == 0) {
            uVar8 = FUN_1805d32d0();
            uVar8 = func_0x0001805d55e0(uVar8);
            iVar7 = FUN_1806995b0(uVar8,&uStack_2b8);
            if (iVar7 == 0) {
              uVar8 = FUN_1805d32d0();
              iVar7 = FUN_1805ec1b0(uVar8,&plStack_2e8);
              if (iVar7 == 0) {
                uVar8 = FUN_1805d32d0();
                iVar7 = FUN_1805d8500(uVar8,&uStack_2a8);
                if (iVar7 == 0) {
                  uVar8 = FUN_1805d32d0();
                  iVar7 = FUN_1805d8700(uVar8,&uStack_2b8);
                  if (iVar7 == 0) {
                    iVar7 = FUN_18065d720(extraout_XMM0_Da_02,auStack_f8);
                    if (iVar7 == 0) {
                      pplStack_328 = (longlong **)CONCAT44(pplStack_328._4_4_,uVar17);
                      puStack_320 = param_4;
                      iVar7 = FUN_18065ec60(extraout_XMM0_Da_03,&uStack_288,iVar5,auStack_2c0[0]);
                      if ((iVar7 != 0) && (cVar4 = FUN_18057a5b0(4), cVar4 != '\0')) {
                        uVar8 = FUN_18057a310();
                        puStack_320 = &UNK_1807e6d90;
                        pplStack_328 = (longlong **)CONCAT44(pplStack_328._4_4_,0x4d6);
                        goto code_r0x00018065ea45;
                      }
                    }
                    else {
                      cVar4 = FUN_18057a5b0(4);
                      if (cVar4 != '\0') {
                        uVar8 = FUN_18057a310();
                        puStack_320 = &UNK_1807e6d70;
                        pplStack_328 = (longlong **)CONCAT44(pplStack_328._4_4_,0x4d2);
code_r0x00018065ea45:
                        FUN_18057a4b0(uVar8,4,&UNK_1807cc748,&UNK_1807e6a48);
                      }
                    }
                  }
                  else {
                    cVar4 = FUN_18057a5b0(4);
                    if (cVar4 != '\0') {
                      uVar8 = FUN_18057a310();
                      puStack_320 = &UNK_1807e6d50;
                      pplStack_328 = (longlong **)CONCAT44(pplStack_328._4_4_,0x4ce);
                      goto code_r0x00018065ea45;
                    }
                  }
                }
                else {
                  cVar4 = FUN_18057a5b0(4);
                  if (cVar4 != '\0') {
                    uVar8 = FUN_18057a310();
                    puStack_320 = &UNK_1807e6d30;
                    pplStack_328 = (longlong **)CONCAT44(pplStack_328._4_4_,0x4cc);
                    goto code_r0x00018065ea45;
                  }
                }
              }
              else {
                cVar4 = FUN_18057a5b0(4);
                if (cVar4 != '\0') {
                  uVar8 = FUN_18057a310();
                  puStack_320 = &UNK_1807e6c10;
                  pplStack_328 = (longlong **)CONCAT44(pplStack_328._4_4_,0x4ca);
                  goto code_r0x00018065ea45;
                }
              }
            }
            else {
              cVar4 = FUN_18057a5b0(4);
              if (cVar4 != '\0') {
                uVar8 = FUN_18057a310();
                puStack_320 = &UNK_1807e6be8;
                pplStack_328 = (longlong **)CONCAT44(pplStack_328._4_4_,0x4c6);
                goto code_r0x00018065ea45;
              }
            }
          }
          else {
            cVar4 = FUN_18057a5b0(4);
            if (cVar4 != '\0') {
              uVar8 = FUN_18057a310();
              puStack_320 = &UNK_1807e6bc8;
              pplStack_328 = (longlong **)CONCAT44(pplStack_328._4_4_,0x4c4);
              goto code_r0x00018065ea45;
            }
          }
          FUN_1805990f0(&plStack_2e8);
        }
        else {
          cVar4 = FUN_18057a5b0(4);
          if (cVar4 != '\0') {
            uVar8 = FUN_18057a310();
            puStack_320 = &UNK_1807e6ba8;
            pplStack_328 = (longlong **)CONCAT44(pplStack_328._4_4_,0x4c2);
            FUN_18057a4b0(uVar8,4,&UNK_1807cc748,&UNK_1807e6a48);
          }
          uVar17 = FUN_18059fce0(&plStack_2e8,auStack_1c8,*plStack_2e8,plStack_2e8);
          func_0x000180578350(uVar17,plStack_2e8);
        }
        FUN_18059f1b0(&uStack_2b8);
        FUN_1805990c0(&uStack_2a8);
      }
      else {
        cVar4 = FUN_18057a5b0(4);
        if (cVar4 != '\0') {
          uVar8 = FUN_18057a310();
          pplStack_328 = (longlong **)CONCAT44(pplStack_328._4_4_,0x49a);
          FUN_18057a4b0(uVar8,4,&UNK_1807e6c98,&UNK_1807e6a48);
        }
      }
    }
    else {
      cVar4 = FUN_18057a5b0(4);
      if (cVar4 != '\0') {
        uVar8 = FUN_18057a310();
        pplStack_328 = (longlong **)CONCAT44(pplStack_328._4_4_,0x492);
        FUN_18057a4b0(uVar8,4,&UNK_1807d68a8,&UNK_1807e6a48);
      }
    }
  }
  else {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar8 = FUN_18057a310();
      pplStack_328 = (longlong **)CONCAT44(pplStack_328._4_4_,0x48a);
      FUN_18057a4b0(uVar8,4,&UNK_1807e68b8,&UNK_1807e6a48);
    }
  }
  FUN_18058b400(&uStack_250,&plStack_248);
  if (iVar7 != 0) {
    func_0x000180596530(&puStack_308,auStack_290);
    uVar8 = func_0x000180596540(&puStack_308,auStack_228);
    cVar4 = func_0x000180596560(auStack_290,uVar8);
    while (cVar4 != '\0') {
      puVar13 = (undefined4 *)func_0x000180596570(auStack_290);
      uVar8 = FUN_1805d32d0();
      FUN_1805e53f0(uVar8,*puVar13);
      func_0x000180596580(auStack_290);
      uVar8 = func_0x000180596540(&puStack_308,auStack_228);
      cVar4 = func_0x000180596560(auStack_290,uVar8);
    }
  }
  FUN_18059f380(&uStack_288);
  FUN_180576d10(auStack_f8);
  FUN_180577d70(&uStack_178);
  FUN_1805955b0(&puStack_308);
  FUN_1805819f0(&plStack_2f8);
  func_0x00018059f040(&puStack_2d8);
code_r0x00018065ec30:
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_348);
  return;
}

