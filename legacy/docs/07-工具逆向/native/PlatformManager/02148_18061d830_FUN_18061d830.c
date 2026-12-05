
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18061d830(longlong param_1,char *param_2,undefined4 *param_3)

{
  longlong lVar1;
  undefined8 *puVar2;
  ulonglong uVar3;
  undefined8 *puVar4;
  ulonglong uVar5;
  char cVar6;
  uint uVar7;
  undefined8 uVar8;
  longlong *plVar9;
  undefined1 *puVar10;
  longlong *plVar11;
  undefined8 *puVar12;
  longlong lVar13;
  ulonglong uVar14;
  ulonglong uVar15;
  undefined1 *puVar16;
  undefined8 *puVar17;
  undefined1 auStack_a8 [32];
  undefined4 uStack_88;
  char *pcStack_80;
  longlong *plStack_78;
  undefined4 *puStack_70;
  undefined8 uStack_68;
  undefined1 uStack_60;
  undefined7 uStack_5f;
  ulonglong uStack_50;
  ulonglong uStack_48;
  ulonglong uStack_40;
  
  uStack_68 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_a8;
  puStack_70 = param_3;
  if (param_2 == (char *)0x0) {
    cVar6 = FUN_18057a5b0(2);
    if (cVar6 != '\0') {
      uVar8 = FUN_18057a310();
      uStack_88 = 0xd48;
      FUN_18057a4b0(uVar8,2,&UNK_1807df920,&UNK_1807df960);
    }
    goto code_r0x00018061daa1;
  }
  cVar6 = FUN_18057a5b0(2);
  if (cVar6 != '\0') {
    uVar8 = FUN_18057a310();
    uStack_88 = 0xd4b;
    pcStack_80 = param_2;
    FUN_18057a4b0(uVar8,2,&UNK_1807df988,&UNK_1807df960);
  }
  lVar1 = param_1 + 0x1b0;
  plStack_78 = (longlong *)lVar1;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  uStack_48 = 0xf;
  uStack_50 = 0;
  uStack_60 = 0;
  if (*param_2 == '\0') {
    lVar13 = 0;
  }
  else {
    lVar13 = -1;
    do {
      lVar13 = lVar13 + 1;
    } while (param_2[lVar13] != '\0');
  }
  FUN_180577de0(&uStack_60,param_2,lVar13);
  uVar15 = uStack_48;
  uVar5 = uStack_50;
  puVar2 = *(undefined8 **)(param_1 + 0x1d8);
  puVar16 = (undefined1 *)CONCAT71(uStack_5f,uStack_60);
  cVar6 = *(char *)((longlong)puVar2[1] + 0x19);
  plVar9 = (longlong *)(param_1 + 0x1d8);
  puVar4 = puVar2;
  puVar17 = (undefined8 *)puVar2[1];
  while (plStack_78 = plVar9, cVar6 == '\0') {
    plVar9 = puVar17 + 4;
    puVar10 = &uStack_60;
    if (0xf < uVar15) {
      puVar10 = puVar16;
    }
    uVar3 = puVar17[6];
    if (0xf < (ulonglong)puVar17[7]) {
      plVar9 = (longlong *)*plVar9;
    }
    uVar14 = uVar5;
    if (uVar3 < uVar5) {
      uVar14 = uVar3;
    }
    if (uVar14 == 0) {
      uVar7 = 0;
    }
    else {
      uVar7 = func_0x00018074660a(plVar9,puVar10);
    }
    if (uVar7 == 0) {
      if (uVar3 < uVar5) {
        uVar7 = 0xffffffff;
      }
      else {
        uVar7 = (uint)(uVar3 != uVar5);
      }
    }
    if ((int)uVar7 < 0) {
      puVar12 = (undefined8 *)puVar17[2];
      puVar17 = puVar4;
    }
    else {
      puVar12 = (undefined8 *)*puVar17;
    }
    plVar9 = plStack_78;
    puVar4 = puVar17;
    puVar17 = puVar12;
    cVar6 = *(char *)((longlong)puVar12 + 0x19);
  }
  if (puVar4 == puVar2) {
code_r0x00018061da39:
    plStack_78 = puVar2;
  }
  else {
    plVar11 = puVar4 + 4;
    uVar3 = puVar4[6];
    if (0xf < (ulonglong)puVar4[7]) {
      plVar11 = (longlong *)*plVar11;
    }
    puVar10 = &uStack_60;
    if (0xf < uVar15) {
      puVar10 = puVar16;
    }
    uVar14 = uVar3;
    if (uVar5 < uVar3) {
      uVar14 = uVar5;
    }
    if (uVar14 == 0) {
      uVar7 = 0;
    }
    else {
      uVar7 = func_0x00018074660a(puVar10,plVar11);
    }
    if (uVar7 == 0) {
      if (uVar5 < uVar3) {
        uVar7 = 0xffffffff;
      }
      else {
        uVar7 = (uint)(uVar5 != uVar3);
      }
    }
    plStack_78 = puVar4;
    if ((int)uVar7 < 0) goto code_r0x00018061da39;
  }
  if ((undefined8 *)*plVar9 != plStack_78) {
    *puStack_70 = *(undefined4 *)(plStack_78 + 8);
    FUN_180639080(plVar9,&puStack_70);
    puVar16 = (undefined1 *)CONCAT71(uStack_5f,uStack_60);
    uVar15 = uStack_48;
  }
  if (0xf < uVar15) {
    __3_YAXPEAX_Z(puVar16);
  }
  uStack_48 = 0xf;
  uStack_50 = 0;
  uStack_60 = 0;
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
code_r0x00018061daa1:
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_a8);
  return;
}

