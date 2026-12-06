
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806a4990(longlong param_1,char *param_2)

{
  longlong lVar1;
  undefined8 *puVar2;
  ulonglong uVar3;
  longlong *plVar4;
  longlong *plVar5;
  undefined8 *puVar6;
  ulonglong uVar7;
  longlong *plVar8;
  char cVar9;
  uint uVar10;
  uint uVar11;
  undefined8 uVar12;
  longlong *plVar13;
  undefined1 *puVar14;
  longlong lVar15;
  undefined8 *puVar16;
  longlong lVar17;
  ulonglong uVar18;
  undefined8 *puVar19;
  undefined8 *puVar20;
  ulonglong uVar21;
  undefined1 *puVar22;
  undefined1 auStack_b8 [32];
  undefined4 uStack_98;
  char *pcStack_90;
  undefined8 *puStack_88;
  longlong *plStack_80;
  longlong *plStack_78;
  longlong lStack_70;
  undefined8 uStack_68;
  undefined1 uStack_60;
  undefined7 uStack_5f;
  ulonglong uStack_50;
  ulonglong uStack_48;
  ulonglong uStack_40;
  
  uStack_68 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_b8;
  if (param_2 == (char *)0x0) {
    cVar9 = FUN_18057a5b0(4);
    if (cVar9 != '\0') {
      uVar12 = FUN_18057a310();
      uStack_98 = 0x1cb;
      FUN_18057a4b0(uVar12,4,&UNK_1807eb9d0,&UNK_1807eb9a8);
    }
    goto code_r0x0001806a4d0d;
  }
  lVar1 = param_1 + 0x268;
  lStack_70 = lVar1;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  uStack_48 = 0xf;
  uStack_50 = 0;
  uStack_60 = 0;
  lVar15 = -1;
  uVar11 = 0;
  lVar17 = 0;
  if (*param_2 != '\0') {
    lVar17 = -1;
    do {
      lVar17 = lVar17 + 1;
    } while (param_2[lVar17] != '\0');
  }
  FUN_180577de0(&uStack_60,param_2,lVar17);
  uVar7 = uStack_50;
  plStack_80 = (longlong *)(param_1 + 0x290);
  puVar2 = (undefined8 *)*plStack_80;
  puVar22 = (undefined1 *)CONCAT71(uStack_5f,uStack_60);
  cVar9 = *(char *)((longlong)puVar2[1] + 0x19);
  puVar19 = puVar2;
  puVar6 = puVar2;
  puVar20 = (undefined8 *)puVar2[1];
  uVar21 = uStack_48;
  while (puStack_88 = puVar19, cVar9 == '\0') {
    plVar13 = puVar20 + 4;
    puVar14 = &uStack_60;
    if (0xf < uVar21) {
      puVar14 = puVar22;
    }
    uVar3 = puVar20[6];
    if (0xf < (ulonglong)puVar20[7]) {
      plVar13 = (longlong *)*plVar13;
    }
    uVar18 = uVar7;
    if (uVar3 < uVar7) {
      uVar18 = uVar3;
    }
    puVar19 = puStack_88;
    uVar10 = uVar11;
    puStack_88 = puVar6;
    if (uVar18 != 0) {
      uVar10 = func_0x00018074660a(plVar13,puVar14);
      puVar22 = (undefined1 *)CONCAT71(uStack_5f,uStack_60);
      puVar19 = puStack_88;
      uVar21 = uStack_48;
    }
    if (uVar10 == 0) {
      if (uVar3 < uVar7) {
        uVar10 = 0xffffffff;
      }
      else {
        uVar10 = (uint)(uVar3 != uVar7);
      }
    }
    if ((int)uVar10 < 0) {
      puVar16 = (undefined8 *)puVar20[2];
      puVar20 = puVar19;
    }
    else {
      puVar16 = (undefined8 *)*puVar20;
      puStack_88 = puVar20;
    }
    lVar1 = lStack_70;
    puVar19 = puVar20;
    puVar6 = puStack_88;
    puVar20 = puVar16;
    cVar9 = *(char *)((longlong)puVar16 + 0x19);
  }
  if (puStack_88 == puVar2) {
code_r0x0001806a4b83:
    puStack_88 = puVar2;
  }
  else {
    plVar13 = puStack_88 + 4;
    uVar3 = puStack_88[6];
    if (0xf < (ulonglong)puStack_88[7]) {
      plVar13 = (longlong *)*plVar13;
    }
    puVar14 = &uStack_60;
    if (0xf < uVar21) {
      puVar14 = puVar22;
    }
    uVar18 = uVar3;
    if (uVar7 < uVar3) {
      uVar18 = uVar7;
    }
    if (uVar18 != 0) {
      puStack_88 = puVar6;
      uVar11 = func_0x00018074660a(puVar14,plVar13);
      puVar22 = (undefined1 *)CONCAT71(uStack_5f,uStack_60);
      uVar21 = uStack_48;
    }
    if (uVar11 == 0) {
      if (uVar7 < uVar3) {
        uVar11 = 0xffffffff;
      }
      else {
        uVar11 = (uint)(uVar7 != uVar3);
      }
    }
    if ((int)uVar11 < 0) goto code_r0x0001806a4b83;
  }
  puVar2 = puStack_88;
  if (0xf < uVar21) {
    __3_YAXPEAX_Z(puVar22);
  }
  plVar13 = plStack_80;
  if (puVar2 == (undefined8 *)*plStack_80) {
    cVar9 = FUN_18057a5b0(2);
    if (cVar9 != '\0') {
      uVar12 = FUN_18057a310();
      uStack_98 = 0x1d3;
      pcStack_90 = param_2;
      FUN_18057a4b0(uVar12,2,&UNK_1807eb950,&UNK_1807eb9a8);
    }
  }
  else {
    uStack_48 = 0xf;
    uStack_50 = 0;
    uStack_60 = 0;
    cVar9 = *param_2;
    lVar17 = 0;
    while (cVar9 != '\0') {
      lVar15 = lVar15 + 1;
      lVar17 = lVar15;
      cVar9 = param_2[lVar15];
    }
    FUN_180577de0(&uStack_60,param_2,lVar17);
    FUN_1806a5870(plVar13,&plStack_80,&uStack_60);
    plVar5 = plStack_80;
    while (plVar5 != plStack_78) {
      if (*(char *)((longlong)plVar5 + 0x19) == '\0') {
        plVar4 = (longlong *)plVar5[2];
        if (*(char *)((longlong)plVar4 + 0x19) == '\0') {
          cVar9 = *(char *)(*plVar4 + 0x19);
          plVar5 = plVar4;
          plVar4 = (longlong *)*plVar4;
          while (cVar9 == '\0') {
            cVar9 = *(char *)(*plVar4 + 0x19);
            plVar5 = plVar4;
            plVar4 = (longlong *)*plVar4;
          }
        }
        else {
          cVar9 = *(char *)(plVar5[1] + 0x19);
          plVar8 = (longlong *)plVar5[1];
          plVar4 = plVar5;
          while ((plVar5 = plVar8, cVar9 == '\0' && (plVar4 == (longlong *)plVar5[2]))) {
            cVar9 = *(char *)(plVar5[1] + 0x19);
            plVar8 = (longlong *)plVar5[1];
            plVar4 = plVar5;
          }
        }
      }
    }
    FUN_1806a52f0(plVar13,&plStack_80);
    if (0xf < uStack_48) {
      __3_YAXPEAX_Z(CONCAT71(uStack_5f,uStack_60));
    }
    cVar9 = FUN_18057a5b0(2);
    if (cVar9 != '\0') {
      uVar12 = FUN_18057a310();
      uStack_98 = 0x1d8;
      pcStack_90 = param_2;
      FUN_18057a4b0(uVar12,2,&UNK_1807eb980,&UNK_1807eb9a8);
    }
  }
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
code_r0x0001806a4d0d:
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_b8);
  return;
}

