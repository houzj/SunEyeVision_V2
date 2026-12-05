
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1806a46a0(longlong param_1,char *param_2,char *param_3)

{
  longlong lVar1;
  char *pcVar2;
  ulonglong uVar3;
  char *pcVar4;
  ulonglong uVar5;
  char cVar6;
  uint uVar7;
  uint uVar8;
  undefined8 uVar9;
  longlong *plVar10;
  undefined1 *puVar11;
  char *pcVar12;
  longlong lVar13;
  longlong lVar14;
  ulonglong uVar15;
  ulonglong uVar16;
  undefined1 *puVar17;
  char *pcVar18;
  undefined1 auStack_b8 [32];
  undefined8 uStack_98;
  char *pcStack_90;
  char *pcStack_88;
  char *pcStack_80;
  char *pcStack_78;
  undefined8 uStack_70;
  longlong lStack_68;
  undefined1 uStack_60;
  undefined7 uStack_5f;
  ulonglong uStack_50;
  ulonglong uStack_48;
  ulonglong uStack_40;
  
  uStack_70 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_b8;
  pcStack_88 = param_2;
  if (param_3 == (char *)0x0) {
    cVar6 = FUN_18057a5b0(4);
    if (cVar6 != '\0') {
      uVar9 = FUN_18057a310();
      uStack_98 = CONCAT44(uStack_98._4_4_,0x1b3);
      FUN_18057a4b0(uVar9,4,&UNK_1807eba08,&UNK_1807eb7e0);
    }
    goto code_r0x0001806a4963;
  }
  lVar1 = param_1 + 0x268;
  lStack_68 = lVar1;
  if (lVar1 != 0) {
    EnterCriticalSection(lVar1);
  }
  uStack_48 = 0xf;
  lVar13 = 0;
  uStack_50 = 0;
  uStack_60 = 0;
  uVar8 = 0;
  lVar14 = lVar13;
  if (*param_2 != '\0') {
    lVar14 = -1;
    do {
      lVar14 = lVar14 + 1;
    } while (param_2[lVar14] != '\0');
  }
  FUN_180577de0(&uStack_60,param_2,lVar14);
  uVar5 = uStack_50;
  pcStack_80 = (char *)(param_1 + 0x290);
  pcVar2 = *(char **)pcStack_80;
  puVar17 = (undefined1 *)CONCAT71(uStack_5f,uStack_60);
  cVar6 = (*(char **)(pcVar2 + 8))[0x19];
  pcVar4 = pcVar2;
  pcVar18 = *(char **)(pcVar2 + 8);
  uVar16 = uStack_48;
  while (cVar6 == '\0') {
    plVar10 = (longlong *)(pcVar18 + 0x20);
    puVar11 = &uStack_60;
    if (0xf < uVar16) {
      puVar11 = puVar17;
    }
    uVar3 = *(ulonglong *)(pcVar18 + 0x30);
    if (0xf < *(ulonglong *)(pcVar18 + 0x38)) {
      plVar10 = (longlong *)*plVar10;
    }
    uVar15 = uVar5;
    if (uVar3 < uVar5) {
      uVar15 = uVar3;
    }
    uVar7 = uVar8;
    if (uVar15 != 0) {
      uVar7 = func_0x00018074660a(plVar10,puVar11);
      puVar17 = (undefined1 *)CONCAT71(uStack_5f,uStack_60);
      uVar16 = uStack_48;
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
      pcVar12 = *(char **)(pcVar18 + 0x10);
      pcVar18 = pcVar4;
    }
    else {
      pcVar12 = *(char **)pcVar18;
    }
    pcVar4 = pcVar18;
    pcVar18 = pcVar12;
    param_2 = pcStack_88;
    cVar6 = pcVar12[0x19];
  }
  if (pcVar4 == pcVar2) {
code_r0x0001806a488d:
    pcStack_88 = pcVar2;
  }
  else {
    plVar10 = (longlong *)(pcVar4 + 0x20);
    uVar3 = *(ulonglong *)(pcVar4 + 0x30);
    if (0xf < *(ulonglong *)(pcVar4 + 0x38)) {
      plVar10 = (longlong *)*plVar10;
    }
    puVar11 = &uStack_60;
    if (0xf < uVar16) {
      puVar11 = puVar17;
    }
    uVar15 = uVar3;
    if (uVar5 < uVar3) {
      uVar15 = uVar5;
    }
    if (uVar15 != 0) {
      uVar8 = func_0x00018074660a(puVar11,plVar10);
      puVar17 = (undefined1 *)CONCAT71(uStack_5f,uStack_60);
      uVar16 = uStack_48;
    }
    if (uVar8 == 0) {
      if (uVar5 < uVar3) {
        uVar8 = 0xffffffff;
      }
      else {
        uVar8 = (uint)(uVar5 != uVar3);
      }
    }
    pcStack_88 = pcVar4;
    if ((int)uVar8 < 0) goto code_r0x0001806a488d;
  }
  pcVar2 = pcStack_88;
  if (0xf < uVar16) {
    __3_YAXPEAX_Z(puVar17);
  }
  pcVar4 = pcStack_80;
  uStack_48 = 0xf;
  uStack_50 = 0;
  uStack_60 = 0;
  if (pcVar2 == *(char **)pcStack_80) {
    pcStack_80 = param_2;
    pcStack_78 = param_3;
    uStack_98 = FUN_1806a5b40(pcVar4,&pcStack_80);
    FUN_1806a5ba0(pcVar4,&pcStack_80);
  }
  else {
    if (*param_3 != '\0') {
      lVar13 = -1;
      do {
        lVar13 = lVar13 + 1;
      } while (param_3[lVar13] != '\0');
    }
    FUN_180577de0(pcVar2 + 0x40,param_3,lVar13);
  }
  cVar6 = FUN_18057a5b0(1);
  if (cVar6 != '\0') {
    uVar9 = FUN_18057a310();
    uStack_98 = CONCAT44(uStack_98._4_4_,0x1c2);
    pcStack_90 = param_3;
    FUN_18057a4b0(uVar9,1,&UNK_1807eba38,&UNK_1807eb7e0);
  }
  if (lVar1 != 0) {
    LeaveCriticalSection(lVar1);
  }
code_r0x0001806a4963:
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_b8);
  return;
}

