
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180726430(longlong param_1)

{
  bool bVar1;
  ulonglong uVar2;
  char cVar3;
  uint uVar4;
  uint uVar5;
  longlong *plVar6;
  undefined1 *puVar7;
  undefined1 *puVar8;
  uint uVar9;
  uint uVar10;
  longlong *plVar11;
  ulonglong uVar12;
  ulonglong uVar13;
  ulonglong uVar14;
  undefined1 auStack_e8 [32];
  uint uStack_c8;
  undefined8 uStack_c0;
  undefined1 uStack_b8;
  undefined7 uStack_b7;
  ulonglong uStack_a8;
  ulonglong uStack_a0;
  undefined1 uStack_98;
  undefined7 uStack_97;
  ulonglong uStack_88;
  ulonglong uStack_80;
  undefined1 uStack_78;
  undefined7 uStack_77;
  ulonglong uStack_68;
  ulonglong uStack_60;
  undefined1 uStack_58;
  undefined7 uStack_57;
  undefined8 uStack_48;
  ulonglong uStack_40;
  ulonglong uStack_38;
  
  uStack_c0 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_e8;
  uStack_c8 = 0;
  uStack_40 = 0xf;
  uStack_48 = 0;
  uStack_58 = 0;
  uStack_a0 = 0xf;
  uStack_a8 = 0;
  uStack_b8 = 0;
  FUN_180577de0(&uStack_b8,&UNK_1807699c8,1);
  uVar14 = uStack_a0;
  uVar2 = uStack_a8;
  plVar11 = (longlong *)(param_1 + 0x30);
  puVar8 = (undefined1 *)CONCAT71(uStack_b7,uStack_b8);
  puVar7 = &uStack_b8;
  if (0xf < uStack_a0) {
    puVar7 = puVar8;
  }
  uVar13 = *(ulonglong *)(param_1 + 0x40);
  plVar6 = plVar11;
  if (0xf < *(ulonglong *)(param_1 + 0x48)) {
    plVar6 = (longlong *)*plVar11;
  }
  uVar12 = uStack_a8;
  if (uVar13 < uStack_a8) {
    uVar12 = uVar13;
  }
  uVar5 = 0;
  uVar9 = uVar5;
  if (uVar12 != 0) {
    uVar9 = func_0x00018074660a(plVar6,puVar7);
  }
  if (uVar9 == 0) {
    if (uVar13 < uVar2) {
      uVar9 = 0xffffffff;
    }
    else {
      uVar9 = (uint)(uVar13 != uVar2);
    }
  }
  if (uVar9 == 0) {
    FUN_180729cb0(param_1 + 0x28);
    puVar8 = (undefined1 *)CONCAT71(uStack_b7,uStack_b8);
    uVar14 = uStack_a0;
  }
  if (0xf < uVar14) {
    func_0x000180745cac(puVar8);
  }
  if (uVar9 != 0) {
    cVar3 = FUN_180722e40(param_1,&uStack_58);
  }
  else {
    cVar3 = FUN_180722c20();
    if (cVar3 == '\0') goto code_r0x000180726947;
    uStack_80 = 0xf;
    uStack_88 = 0;
    uStack_98 = 0;
    FUN_180577de0(&uStack_98,&UNK_180765904,1);
    cVar3 = FUN_1807201d0(param_1,&uStack_98);
    if (0xf < uStack_80) {
      func_0x000180745cac(CONCAT71(uStack_97,uStack_98));
    }
  }
  if (cVar3 == '\0') goto code_r0x000180726947;
  uStack_80 = 0xf;
  uStack_88 = 0;
  uStack_98 = 0;
  FUN_180577de0(&uStack_98,&UNK_1807ebe90,1);
  uVar2 = uStack_88;
  uVar9 = 1;
  uStack_c8 = 1;
  puVar8 = &uStack_98;
  if (0xf < uStack_80) {
    puVar8 = (undefined1 *)CONCAT71(uStack_97,uStack_98);
  }
  uVar14 = *(ulonglong *)(param_1 + 0x40);
  plVar6 = plVar11;
  if (0xf < *(ulonglong *)(param_1 + 0x48)) {
    plVar6 = (longlong *)*plVar11;
  }
  uVar13 = uStack_88;
  if (uVar14 < uStack_88) {
    uVar13 = uVar14;
  }
  uVar10 = uVar5;
  if (uVar13 != 0) {
    uVar10 = func_0x00018074660a(plVar6,puVar8);
  }
  if (uVar10 == 0) {
    if (uVar14 < uVar2) {
      uVar10 = 0xffffffff;
    }
    else {
      uVar10 = (uint)(uVar14 != uVar2);
    }
  }
  if (uVar10 == 0) {
    FUN_180729cb0(param_1 + 0x28);
    uStack_a0 = 0xf;
    uStack_a8 = 0;
    uStack_b8 = 0;
    FUN_180577de0(&uStack_b8,&UNK_180770518,1);
    uVar2 = uStack_a8;
    uVar9 = 3;
    uStack_c8 = 3;
    puVar8 = &uStack_b8;
    if (0xf < uStack_a0) {
      puVar8 = (undefined1 *)CONCAT71(uStack_b7,uStack_b8);
    }
    uVar14 = *(ulonglong *)(param_1 + 0x40);
    plVar6 = plVar11;
    if (0xf < *(ulonglong *)(param_1 + 0x48)) {
      plVar6 = (longlong *)*plVar11;
    }
    uVar13 = uStack_a8;
    if (uVar14 < uStack_a8) {
      uVar13 = uVar14;
    }
    uVar10 = uVar5;
    if (uVar13 != 0) {
      uVar10 = func_0x00018074660a(plVar6,puVar8);
    }
    if (uVar10 == 0) {
      if (uVar14 < uVar2) {
        uVar10 = 0xffffffff;
      }
      else {
        uVar10 = (uint)(uVar14 != uVar2);
      }
    }
    if (uVar10 == 0) goto code_r0x000180726758;
    uStack_60 = 0xf;
    uStack_68 = 0;
    uStack_78 = 0;
    FUN_180577de0(&uStack_78,&UNK_1807ecadc,1);
    uVar2 = uStack_68;
    uVar9 = 7;
    puVar8 = &uStack_78;
    if (0xf < uStack_60) {
      puVar8 = (undefined1 *)CONCAT71(uStack_77,uStack_78);
    }
    uVar14 = *(ulonglong *)(param_1 + 0x40);
    plVar6 = plVar11;
    if (0xf < *(ulonglong *)(param_1 + 0x48)) {
      plVar6 = (longlong *)*plVar11;
    }
    uVar13 = uStack_68;
    if (uVar14 < uStack_68) {
      uVar13 = uVar14;
    }
    uVar10 = uVar5;
    if (uVar13 != 0) {
      uVar10 = func_0x00018074660a(plVar6,puVar8);
    }
    if (uVar10 == 0) {
      if (uVar14 < uVar2) {
        uVar10 = 0xffffffff;
      }
      else {
        uVar10 = (uint)(uVar14 != uVar2);
      }
    }
    if (uVar10 == 0) goto code_r0x000180726758;
    bVar1 = true;
  }
  else {
code_r0x000180726758:
    bVar1 = false;
  }
  if ((uVar9 & 4) != 0) {
    uVar9 = uVar9 & 0xfffffffb;
    if (0xf < uStack_60) {
      func_0x000180745cac(CONCAT71(uStack_77,uStack_78));
    }
    uStack_60 = 0xf;
    uStack_68 = 0;
    uStack_78 = 0;
  }
  if ((uVar9 & 2) != 0) {
    uVar9 = uVar9 & 0xfffffffd;
    if (0xf < uStack_a0) {
      func_0x000180745cac(CONCAT71(uStack_b7,uStack_b8));
    }
    uStack_a0 = 0xf;
    uStack_a8 = 0;
    uStack_b8 = 0;
  }
  if (((uVar9 & 1) != 0) && (uVar9 = uVar9 & 0xfffffffe, 0xf < uStack_80)) {
    func_0x000180745cac(CONCAT71(uStack_97,uStack_98));
  }
  if (bVar1) {
    cVar3 = FUN_180726be0();
  }
  else {
    cVar3 = FUN_180726990(param_1);
  }
  if (cVar3 == '\0') goto code_r0x000180726947;
  uStack_80 = 0xf;
  uStack_88 = 0;
  uStack_98 = 0;
  FUN_180577de0(&uStack_98,&UNK_1807db3cc,1);
  uVar2 = uStack_88;
  uVar10 = uVar9 | 8;
  puVar8 = &uStack_98;
  if (0xf < uStack_80) {
    puVar8 = (undefined1 *)CONCAT71(uStack_97,uStack_98);
  }
  uVar14 = *(ulonglong *)(param_1 + 0x40);
  plVar6 = plVar11;
  if (0xf < *(ulonglong *)(param_1 + 0x48)) {
    plVar6 = (longlong *)*plVar11;
  }
  uVar13 = uStack_88;
  if (uVar14 < uStack_88) {
    uVar13 = uVar14;
  }
  uVar4 = uVar5;
  uStack_c8 = uVar10;
  if (uVar13 != 0) {
    uVar4 = func_0x00018074660a(plVar6,puVar8);
  }
  if (uVar4 == 0) {
    if (uVar14 < uVar2) {
      uVar4 = 0xffffffff;
    }
    else {
      uVar4 = (uint)(uVar14 != uVar2);
    }
  }
  if (uVar4 == 0) {
code_r0x0001807268fa:
    FUN_180729cb0(param_1 + 0x28);
  }
  else {
    uStack_a0 = 0xf;
    uStack_a8 = 0;
    uStack_b8 = 0;
    FUN_180577de0(&uStack_b8,&UNK_1807db468,1);
    uVar2 = uStack_a8;
    uVar10 = uVar9 | 0x18;
    puVar8 = &uStack_b8;
    if (0xf < uStack_a0) {
      puVar8 = (undefined1 *)CONCAT71(uStack_b7,uStack_b8);
    }
    uVar14 = *(ulonglong *)(param_1 + 0x40);
    if (0xf < *(ulonglong *)(param_1 + 0x48)) {
      plVar11 = (longlong *)*plVar11;
    }
    uVar13 = uStack_a8;
    if (uVar14 < uStack_a8) {
      uVar13 = uVar14;
    }
    uStack_c8 = uVar10;
    if (uVar13 != 0) {
      uVar5 = func_0x00018074660a(plVar11,puVar8);
    }
    if (uVar5 == 0) {
      if (uVar14 < uVar2) {
        uVar5 = 0xffffffff;
      }
      else {
        uVar5 = (uint)(uVar14 != uVar2);
      }
    }
    if (uVar5 == 0) goto code_r0x0001807268fa;
  }
  if ((uVar10 & 0x10) != 0) {
    uVar10 = uVar10 & 0xffffffef;
    if (0xf < uStack_a0) {
      func_0x000180745cac(CONCAT71(uStack_b7,uStack_b8));
    }
    uStack_a0 = 0xf;
    uStack_a8 = 0;
    uStack_b8 = 0;
  }
  if (((uVar10 & 8) != 0) && (0xf < uStack_80)) {
    func_0x000180745cac(CONCAT71(uStack_97,uStack_98));
  }
code_r0x000180726947:
  if (0xf < uStack_40) {
    func_0x000180745cac(CONCAT71(uStack_57,uStack_58));
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_e8);
  return;
}

