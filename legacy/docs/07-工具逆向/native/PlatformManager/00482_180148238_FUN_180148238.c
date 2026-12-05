
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180148238(char *param_1,undefined8 param_2)

{
  longlong lVar1;
  char cVar2;
  int iVar3;
  longlong lVar4;
  undefined1 *puVar5;
  ulonglong *puVar6;
  ulonglong *puVar7;
  ulonglong *puVar8;
  int iVar9;
  uint uVar10;
  ulonglong *puVar11;
  int iVar12;
  bool bVar13;
  undefined1 auStack_88 [32];
  char *pcStack_68;
  undefined8 uStack_60;
  undefined1 auStack_58 [16];
  ulonglong auStack_48 [2];
  
  auStack_48[0] = _DAT_1808559e0 ^ (ulonglong)auStack_88;
  uStack_60 = param_2;
  func_0x000180746610(auStack_58,0,0x10);
  cVar2 = *param_1;
  puVar8 = (ulonglong *)0x0;
  if (cVar2 == ':') {
    param_1 = param_1 + 1;
    cVar2 = *param_1;
    if (cVar2 != ':') goto code_r0x000180148428;
  }
  iVar3 = 0;
  uVar10 = 0;
  pcStack_68 = param_1;
  if (cVar2 != '\0') {
    puVar11 = (ulonglong *)(auStack_58 + 2);
    puVar6 = (ulonglong *)auStack_58;
    do {
      iVar9 = (int)cVar2;
      param_1 = param_1 + 1;
      iVar12 = -0x7f83b830;
      lVar4 = func_0x0001807460b2(&UNK_1807c47d0,iVar9);
      puVar7 = puVar6;
      if (lVar4 == 0) {
        iVar12 = -0x7f83b818;
        lVar4 = func_0x0001807460b2(&UNK_1807c47e8,iVar9);
        if (lVar4 != 0) goto code_r0x000180148339;
        if (iVar9 != 0x3a) {
          if (((iVar9 != 0x2e) ||
              (puVar7 = (ulonglong *)((longlong)puVar6 + 4), auStack_48 < puVar7)) ||
             (iVar3 = FUN_18014815c(pcStack_68,puVar6), iVar3 != 0)) goto code_r0x000180148428;
          goto code_r0x000180148387;
        }
        pcStack_68 = param_1;
        if (iVar3 == 0) {
          bVar13 = puVar8 != (ulonglong *)0x0;
          puVar8 = puVar6;
          if (bVar13) goto code_r0x000180148428;
        }
        else {
          if ((*param_1 == '\0') || (auStack_48 < puVar11)) goto code_r0x000180148428;
          puVar11 = (ulonglong *)((longlong)puVar11 + 2);
          iVar3 = 0;
          *(char *)puVar6 = (char)(uVar10 >> 8);
          *(char *)((longlong)puVar6 + 1) = (char)uVar10;
          uVar10 = 0;
          puVar7 = (ulonglong *)((longlong)puVar6 + 2);
        }
      }
      else {
code_r0x000180148339:
        iVar3 = iVar3 + 1;
        uVar10 = (int)lVar4 - iVar12 | uVar10 << 4;
        if (4 < iVar3) goto code_r0x000180148428;
      }
      cVar2 = *param_1;
      puVar6 = puVar7;
    } while (cVar2 != '\0');
    if (iVar3 != 0) {
      if (auStack_48 < (ulonglong *)((longlong)puVar7 + 2U)) goto code_r0x000180148428;
      *(char *)puVar7 = (char)(uVar10 >> 8);
      *(char *)((longlong)puVar7 + 1) = (char)uVar10;
      puVar7 = (ulonglong *)((longlong)puVar7 + 2);
    }
code_r0x000180148387:
    if (puVar8 != (ulonglong *)0x0) {
      if (puVar7 == auStack_48) goto code_r0x000180148428;
      lVar4 = (longlong)((int)puVar7 - (int)puVar8);
      if (0 < lVar4) {
        puVar5 = (undefined1 *)(lVar4 + -1 + (longlong)puVar8);
        lVar1 = -(longlong)puVar8 - lVar4;
        do {
          puVar5[(longlong)auStack_48 + lVar1] = *puVar5;
          *puVar5 = 0;
          puVar5 = puVar5 + -1;
          lVar4 = lVar4 + -1;
        } while (lVar4 != 0);
      }
      puVar7 = auStack_48;
    }
    if (puVar7 == auStack_48) {
      func_0x000180746604(uStack_60,auStack_58,0x10);
    }
  }
code_r0x000180148428:
  FUN_180745b60(auStack_48[0] ^ (ulonglong)auStack_88);
  return;
}

