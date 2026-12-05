
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180654e50(longlong param_1,char *param_2)

{
  longlong *plVar1;
  ulonglong uVar2;
  code *pcVar3;
  char cVar4;
  uint uVar5;
  undefined8 uVar6;
  longlong lVar7;
  undefined1 *puVar8;
  longlong lVar9;
  longlong *plVar10;
  ulonglong uVar11;
  longlong *plVar12;
  longlong *plVar13;
  ulonglong uVar14;
  ulonglong uVar15;
  bool bVar16;
  undefined1 auStack_c8 [32];
  undefined4 uStack_a8;
  char *pcStack_a0;
  longlong lStack_98;
  undefined8 uStack_90;
  undefined1 uStack_88;
  undefined7 uStack_87;
  undefined8 uStack_78;
  ulonglong uStack_70;
  undefined1 uStack_68;
  undefined7 uStack_67;
  undefined8 uStack_58;
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  uStack_90 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_c8;
  if (param_2 == (char *)0x0) {
    cVar4 = FUN_18057a5b0(4);
    if (cVar4 != '\0') {
      uVar6 = FUN_18057a310();
      uStack_a8 = 0x1ab;
      FUN_18057a4b0(uVar6,4,&UNK_1807e6060,&UNK_1807e6088);
    }
  }
  else {
    uStack_70 = 0xf;
    uVar15 = 0;
    uStack_78 = 0;
    uStack_88 = 0;
    uVar11 = uVar15;
    if (*param_2 != '\0') {
      uVar11 = 0xffffffffffffffff;
      do {
        uVar11 = uVar11 + 1;
      } while (param_2[uVar11] != '\0');
    }
    FUN_180577de0(&uStack_88,param_2,uVar11);
    lVar7 = FUN_1805820d0(&uStack_88,&UNK_1807cd240,0,3);
    if (lVar7 != -1) {
      uVar6 = FUN_1805820d0(&uStack_88,&UNK_1807cd240,lVar7 + 1,3);
      puVar8 = (undefined1 *)FUN_1805815f0(&uStack_88,&uStack_68,0,uVar6);
      if (&uStack_88 != puVar8) {
        if (0xf < uStack_70) {
          __3_YAXPEAX_Z(CONCAT71(uStack_87,uStack_88));
        }
        uStack_70 = 0xf;
        uStack_78 = 0;
        uStack_88 = 0;
        FUN_180581c90(&uStack_88,puVar8);
      }
      if (0xf < uStack_50) {
        __3_YAXPEAX_Z(CONCAT71(uStack_67,uStack_68));
      }
      FUN_180581e20(&uStack_88,&UNK_1807cd240,3);
    }
    lStack_98 = param_1 + 0x178;
    if (lStack_98 != 0) {
      EnterCriticalSection(lStack_98);
    }
    plVar1 = (longlong *)(param_1 + 0x168);
    plVar13 = *(longlong **)*plVar1;
    bVar16 = plVar13 == (longlong *)*plVar1;
    while (!bVar16) {
      plVar12 = plVar13 + 2;
      uVar11 = uVar15;
      if (*param_2 != '\0') {
        uVar11 = 0xffffffffffffffff;
        do {
          uVar11 = uVar11 + 1;
        } while (param_2[uVar11] != '\0');
      }
      uVar2 = plVar13[4];
      plVar10 = plVar12;
      if (0xf < (ulonglong)plVar13[5]) {
        plVar10 = (longlong *)*plVar12;
      }
      uVar14 = uVar11;
      if (uVar2 < uVar11) {
        uVar14 = uVar2;
      }
      uVar5 = 0;
      if (uVar14 != 0) {
        uVar5 = func_0x00018074660a(plVar10,param_2);
      }
      if (uVar5 == 0) {
        if (uVar11 <= uVar2) {
          uVar5 = (uint)(uVar2 != uVar11);
          goto code_r0x00018065504b;
        }
      }
      else {
code_r0x00018065504b:
        if (uVar5 == 0) {
          cVar4 = FUN_18057a5b0(1);
          if (cVar4 != '\0') {
            uVar6 = FUN_18057a310();
            uStack_a8 = 0x1be;
            pcStack_a0 = param_2;
            FUN_18057a4b0(uVar6,1,&UNK_1807e5f18,&UNK_1807e6088);
          }
          goto code_r0x00018065522d;
        }
      }
      puVar8 = &uStack_88;
      if (0xf < uStack_70) {
        puVar8 = (undefined1 *)CONCAT71(uStack_87,uStack_88);
      }
      lVar7 = FUN_1805820d0(plVar12,puVar8,0,uStack_78);
      if (lVar7 == 0) {
        cVar4 = FUN_18057a5b0(3);
        if (cVar4 != '\0') {
          if (0xf < (ulonglong)plVar13[5]) {
            plVar12 = (longlong *)*plVar12;
          }
          uVar6 = FUN_18057a310();
          uStack_a8 = 0x1c4;
          pcStack_a0 = (char *)plVar12;
          FUN_18057a4b0(uVar6,3,&UNK_1807e5e58,&UNK_1807e6088);
        }
        plVar12 = (longlong *)*plVar13;
        *(longlong *)plVar13[1] = *plVar13;
        *(longlong *)(*plVar13 + 8) = plVar13[1];
        *(longlong *)(param_1 + 0x170) = *(longlong *)(param_1 + 0x170) + -1;
        if (0xf < (ulonglong)plVar13[5]) {
          __3_YAXPEAX_Z(plVar13[2]);
        }
        plVar13[5] = 0xf;
        plVar13[4] = 0;
        *(undefined1 *)(plVar13 + 2) = 0;
        __3_YAXPEAX_Z(plVar13);
      }
      else {
        plVar12 = (longlong *)*plVar13;
      }
      plVar13 = plVar12;
      bVar16 = plVar12 == (longlong *)*plVar1;
    }
    cVar4 = FUN_18057a5b0(1);
    if (cVar4 != '\0') {
      uVar6 = FUN_18057a310();
      uStack_a8 = 0x1cc;
      pcStack_a0 = param_2;
      FUN_18057a4b0(uVar6,1,&UNK_1807e5dd0,&UNK_1807e6088);
    }
    uStack_50 = 0xf;
    uStack_58 = 0;
    uStack_68 = 0;
    if (*param_2 != '\0') {
      uVar15 = 0xffffffffffffffff;
      do {
        uVar15 = uVar15 + 1;
      } while (param_2[uVar15] != '\0');
    }
    FUN_180577de0(&uStack_68,param_2,uVar15);
    lVar7 = *plVar1;
    lVar9 = FUN_1805fbc20(plVar1,lVar7,*(undefined8 *)(lVar7 + 8),&uStack_68);
    if (*(longlong *)(param_1 + 0x170) == 0x555555555555554) {
      __Xlength_error_std__YAXPEBD_Z(&UNK_1807cd518);
      pcVar3 = (code *)swi(3);
      (*pcVar3)();
      return;
    }
    *(longlong *)(param_1 + 0x170) = *(longlong *)(param_1 + 0x170) + 1;
    *(longlong *)(lVar7 + 8) = lVar9;
    **(longlong **)(lVar9 + 8) = lVar9;
    if (0xf < uStack_50) {
      __3_YAXPEAX_Z(CONCAT71(uStack_67,uStack_68));
    }
code_r0x00018065522d:
    if (lStack_98 != 0) {
      LeaveCriticalSection();
    }
    if (0xf < uStack_70) {
      __3_YAXPEAX_Z(CONCAT71(uStack_87,uStack_88));
    }
  }
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_c8);
  return;
}

