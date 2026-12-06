
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805cedc0(undefined8 param_1,longlong param_2,undefined8 param_3)

{
  undefined8 *puVar1;
  undefined8 *puVar2;
  code *pcVar3;
  char cVar4;
  int iVar5;
  undefined8 uVar6;
  longlong lVar7;
  undefined8 *puVar8;
  longlong lVar9;
  longlong lVar10;
  longlong lVar11;
  undefined8 **ppuVar12;
  longlong lVar13;
  char *pcVar14;
  longlong *plVar15;
  longlong lVar16;
  longlong lVar17;
  undefined1 auStack_d8 [32];
  undefined4 uStack_b8;
  undefined *puStack_b0;
  undefined8 *puStack_a8;
  longlong lStack_a0;
  undefined8 uStack_98;
  undefined4 uStack_90;
  undefined4 uStack_8c;
  undefined1 uStack_88;
  undefined7 uStack_87;
  undefined8 uStack_78;
  ulonglong uStack_70;
  undefined1 uStack_68;
  undefined7 uStack_67;
  undefined8 uStack_58;
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  uStack_98 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_d8;
  if (param_2 == 0) {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar6 = FUN_18057a310();
      uStack_b8 = 0xfa5;
      FUN_18057a4b0(uVar6,4,&UNK_1807d3bc0,&UNK_1807d3bd8);
    }
  }
  else {
    lVar7 = FUN_1806ac6c0(param_2,&UNK_1807d3b00);
    if (lVar7 != 0) {
      lStack_a0 = 0;
      puVar8 = (undefined8 *)FUN_180596c10();
      uStack_70 = 0xf;
      uStack_78 = 0;
      uStack_88 = 0;
      uStack_90 = 0xffffffff;
      uStack_8c = 0;
      puStack_a8 = puVar8;
      FUN_180577de0(&uStack_88,&UNK_1807c90ad);
      lVar7 = FUN_1806ac6c0(lVar7,&UNK_1807d3b80);
      while (lVar7 != 0) {
        puVar1 = (undefined8 *)*puVar8;
        *puVar8 = puVar8;
        puVar8[1] = puVar8;
        lVar17 = 0;
        lStack_a0 = 0;
        while (puVar1 != puVar8) {
          puVar2 = (undefined8 *)*puVar1;
          if (0xf < (ulonglong)puVar1[6]) {
            __3_YAXPEAX_Z(puVar1[3]);
          }
          puVar1[6] = 0xf;
          puVar1[5] = 0;
          *(undefined1 *)(puVar1 + 3) = 0;
          __3_YAXPEAX_Z(puVar1);
          puVar1 = puVar2;
        }
        lVar9 = *(longlong *)(lVar7 + 0x88);
        while( true ) {
          if (lVar9 == lVar7 + 0x50) goto code_r0x0001805cf235;
          iVar5 = func_0x0001807466d6(*(longlong *)(lVar9 + 0x20) + 0x10,&UNK_1807d3b58);
          if (iVar5 == 0) break;
          lVar9 = *(longlong *)(lVar9 + 0x38);
        }
        pcVar14 = (char *)(*(longlong *)(lVar9 + 0x28) + 0x10);
        if (pcVar14 == (char *)0x0) {
code_r0x0001805cf235:
          cVar4 = FUN_18057a5b0(4);
          if (cVar4 != '\0') {
            uVar6 = FUN_18057a310();
            puStack_b0 = &UNK_1807d3b58;
            uStack_b8 = 0xfbb;
            FUN_18057a4b0(uVar6,4,&UNK_1807d37b0,&UNK_1807d3bd8);
          }
          break;
        }
        uStack_50 = 0xf;
        uStack_58 = 0;
        uStack_68 = 0;
        if (*pcVar14 != '\0') {
          lVar9 = -1;
          do {
            lVar9 = lVar9 + 1;
          } while (pcVar14[lVar9] != '\0');
        }
        FUN_180577de0(&uStack_68);
        for (plVar15 = *(longlong **)(lVar7 + 0x28); plVar15 != (longlong *)0x0;
            plVar15 = (longlong *)plVar15[9]) {
          lVar9 = (**(code **)(*plVar15 + 0x30))(plVar15);
          if (lVar9 != 0) {
            lVar9 = (**(code **)(*plVar15 + 0x30))(plVar15);
            goto joined_r0x0001805cefbd;
          }
        }
code_r0x0001805cf135:
        ppuVar12 = (undefined8 **)FUN_1805d23b0(param_3,&uStack_68);
        if (ppuVar12 != &puStack_a8) {
          FUN_1805a9af0(ppuVar12,*puVar8);
        }
        lVar7 = FUN_1806ac7a0(lVar7);
        if (0xf < uStack_50) {
          __3_YAXPEAX_Z(CONCAT71(uStack_67,uStack_68));
        }
      }
code_r0x0001805cf279:
      if (0xf < uStack_70) {
        __3_YAXPEAX_Z(CONCAT71(uStack_87,uStack_88));
      }
      uStack_70 = 0xf;
      uStack_78 = 0;
      uStack_88 = 0;
      FUN_1805966b0(&puStack_a8);
      __3_YAXPEAX_Z(puStack_a8);
    }
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_d8);
  return;
joined_r0x0001805cefbd:
  if (lVar9 != 0) {
    lVar11 = lVar9 + 0x50;
    lVar16 = *(longlong *)(lVar9 + 0x88);
    while( true ) {
      if (lVar16 == lVar11) goto code_r0x0001805cf1da;
      iVar5 = func_0x0001807466d6(*(longlong *)(lVar16 + 0x20) + 0x10,&UNK_1807d3bf8);
      if (iVar5 == 0) break;
      lVar16 = *(longlong *)(lVar16 + 0x38);
    }
    pcVar14 = (char *)(*(longlong *)(lVar16 + 0x28) + 0x10);
    if (pcVar14 != (char *)0x0) {
      if (*pcVar14 == '\0') {
        lVar16 = 0;
      }
      else {
        lVar16 = -1;
        do {
          lVar16 = lVar16 + 1;
        } while (pcVar14[lVar16] != '\0');
      }
      FUN_180577de0(&uStack_88,pcVar14,lVar16);
      for (lVar16 = *(longlong *)(lVar9 + 0x88); lVar16 != lVar11;
          lVar16 = *(longlong *)(lVar16 + 0x38)) {
        lVar10 = 0;
        while (lVar13 = lVar10 + 1,
              *(char *)(*(longlong *)(lVar16 + 0x20) + 0x10 + lVar10) == (&UNK_1807d1d64)[lVar10]) {
          lVar10 = lVar13;
          if (lVar13 == 6) {
            if (*(longlong *)(lVar16 + 0x28) == -0x10) goto code_r0x0001805cf1b5;
            uStack_90 = atoi();
            lVar16 = *(longlong *)(lVar9 + 0x88);
            goto code_r0x0001805cf07e;
          }
        }
      }
code_r0x0001805cf1b5:
      cVar4 = FUN_18057a5b0(4);
      if (cVar4 == '\0') goto code_r0x0001805cf21d;
      uVar6 = FUN_18057a310();
      puStack_b0 = &UNK_1807d1d64;
      uStack_b8 = 0xfcd;
      goto code_r0x0001805cf204;
    }
code_r0x0001805cf1da:
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar6 = FUN_18057a310();
      puStack_b0 = &UNK_1807d3bf8;
      uStack_b8 = 0xfc5;
      goto code_r0x0001805cf204;
    }
    goto code_r0x0001805cf21d;
  }
  goto code_r0x0001805cf135;
code_r0x0001805cf07e:
  if (lVar16 == lVar11) goto code_r0x0001805cf190;
  lVar10 = 0;
  while (lVar13 = lVar10 + 1,
        *(char *)(*(longlong *)(lVar16 + 0x20) + 0x10 + lVar10) == (&UNK_1807d1d14)[lVar10]) {
    lVar10 = lVar13;
    if (lVar13 == 5) {
      if (*(longlong *)(lVar16 + 0x28) == -0x10) goto code_r0x0001805cf190;
      uStack_8c = atoi();
      lVar11 = FUN_1805a9d20();
      if (lVar17 == 0x492492492492491) {
        __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
        pcVar3 = (code *)swi(3);
        (*pcVar3)();
        return;
      }
      lVar17 = lVar17 + 1;
      puVar8[1] = lVar11;
      **(longlong **)(lVar11 + 8) = lVar11;
      plVar15 = *(longlong **)(lVar9 + 0x48);
      lStack_a0 = lVar17;
      goto code_r0x0001805cf100;
    }
  }
  lVar16 = *(longlong *)(lVar16 + 0x38);
  goto code_r0x0001805cf07e;
code_r0x0001805cf190:
  cVar4 = FUN_18057a5b0(4);
  if (cVar4 != '\0') {
    uVar6 = FUN_18057a310();
    puStack_b0 = &UNK_1807d1d14;
    uStack_b8 = 0xfd5;
code_r0x0001805cf204:
    FUN_18057a4b0(uVar6,4,&UNK_1807d37b0,&UNK_1807d3bd8);
  }
code_r0x0001805cf21d:
  if (0xf < uStack_50) {
    __3_YAXPEAX_Z(CONCAT71(uStack_67,uStack_68));
  }
  goto code_r0x0001805cf279;
code_r0x0001805cf100:
  if (plVar15 == (longlong *)0x0) goto code_r0x0001805cf135;
  lVar9 = (**(code **)(*plVar15 + 0x30))(plVar15);
  if (lVar9 != 0) goto code_r0x0001805cf119;
  plVar15 = (longlong *)plVar15[9];
  goto code_r0x0001805cf100;
code_r0x0001805cf119:
  lVar9 = (**(code **)(*plVar15 + 0x30))(plVar15);
  goto joined_r0x0001805cefbd;
}

