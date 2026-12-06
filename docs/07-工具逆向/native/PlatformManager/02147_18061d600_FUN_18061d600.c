
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18061d600(longlong param_1,undefined1 *param_2)

{
  char *pcVar1;
  longlong lVar2;
  char cVar3;
  ulonglong uVar4;
  undefined1 *puVar5;
  ulonglong uVar6;
  uint uVar7;
  longlong *plVar8;
  undefined1 *puVar9;
  longlong *plVar10;
  longlong *plVar11;
  longlong *plVar12;
  longlong lVar13;
  ulonglong uVar14;
  ulonglong uVar15;
  undefined1 auStack_b8 [32];
  longlong lStack_98;
  undefined1 *puStack_88;
  longlong *plStack_80;
  undefined8 uStack_78;
  longlong lStack_70;
  undefined1 uStack_68;
  undefined7 uStack_67;
  ulonglong uStack_58;
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  uStack_78 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_b8;
  lVar2 = param_1 + 0x1b0;
  puStack_88 = param_2;
  lStack_70 = lVar2;
  if (lVar2 != 0) {
    EnterCriticalSection(lVar2);
  }
  pcVar1 = param_2 + 0xc;
  uStack_50 = 0xf;
  uStack_58 = 0;
  uStack_68 = 0;
  if (*pcVar1 == '\0') {
    lVar13 = 0;
  }
  else {
    lVar13 = -1;
    do {
      lVar13 = lVar13 + 1;
    } while (pcVar1[lVar13] != '\0');
  }
  FUN_180577de0(&uStack_68,pcVar1,lVar13);
  uVar15 = uStack_50;
  uVar6 = uStack_58;
  plStack_80 = (longlong *)(param_1 + 0x1d8);
  plVar10 = (longlong *)*plStack_80;
  puVar5 = (undefined1 *)CONCAT71(uStack_67,uStack_68);
  cVar3 = *(char *)(plVar10[1] + 0x19);
  plVar12 = plVar10;
  plVar11 = (longlong *)plVar10[1];
  while (cVar3 == '\0') {
    plVar8 = plVar11 + 4;
    puVar9 = &uStack_68;
    if (0xf < uVar15) {
      puVar9 = puVar5;
    }
    uVar4 = plVar11[6];
    if (0xf < (ulonglong)plVar11[7]) {
      plVar8 = (longlong *)*plVar8;
    }
    uVar14 = uVar6;
    if (uVar4 < uVar6) {
      uVar14 = uVar4;
    }
    if (uVar14 == 0) {
      uVar7 = 0;
    }
    else {
      uVar7 = func_0x00018074660a(plVar8,puVar9);
    }
    if (uVar7 == 0) {
      if (uVar4 < uVar6) {
        uVar7 = 0xffffffff;
      }
      else {
        uVar7 = (uint)(uVar4 != uVar6);
      }
    }
    if ((int)uVar7 < 0) {
      plVar8 = (longlong *)plVar11[2];
      plVar11 = plVar12;
    }
    else {
      plVar8 = (longlong *)*plVar11;
    }
    plVar12 = plVar11;
    plVar11 = plVar8;
    param_2 = puStack_88;
    cVar3 = *(char *)((longlong)plVar8 + 0x19);
  }
  if (plVar12 != plVar10) {
    plVar10 = plVar12 + 4;
    uVar4 = plVar12[6];
    if (0xf < (ulonglong)plVar12[7]) {
      plVar10 = (longlong *)*plVar10;
    }
    puVar9 = &uStack_68;
    if (0xf < uVar15) {
      puVar9 = puVar5;
    }
    uVar15 = uVar4;
    if (uVar6 < uVar4) {
      uVar15 = uVar6;
    }
    if (uVar15 == 0) {
      uVar7 = 0;
    }
    else {
      uVar7 = func_0x00018074660a(puVar9,plVar10);
    }
    if (uVar7 == 0) {
      if (uVar6 < uVar4) {
        uVar7 = 0xffffffff;
      }
      else {
        uVar7 = (uint)(uVar6 != uVar4);
      }
    }
    if (-1 < (int)uVar7) goto code_r0x00018061d7bf;
  }
  puStack_88 = &uStack_68;
  lStack_98 = FUN_180639660(plStack_80);
  FUN_180639720(plStack_80,&plStack_80,plVar12,lStack_98 + 0x20);
  plVar12 = plStack_80;
code_r0x00018061d7bf:
  func_0x0001806021a0(plVar12 + 8,param_2);
  if (0xf < uStack_50) {
    __3_YAXPEAX_Z(CONCAT71(uStack_67,uStack_68));
  }
  uStack_50 = 0xf;
  uStack_58 = 0;
  uStack_68 = 0;
  if (lVar2 != 0) {
    LeaveCriticalSection(lVar2);
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_b8);
  return;
}

