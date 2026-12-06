
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180632fa0(undefined8 param_1,longlong param_2,undefined8 param_3,undefined8 param_4)

{
  char *pcVar1;
  longlong *plVar2;
  int *piVar3;
  longlong *plVar4;
  char cVar5;
  undefined4 uVar6;
  int iVar7;
  undefined8 uVar8;
  undefined8 *puVar9;
  undefined8 *puVar10;
  longlong lVar11;
  longlong lVar12;
  undefined8 *puVar13;
  undefined1 auStack_e8 [32];
  undefined4 uStack_c8;
  undefined *puStack_c0;
  undefined8 *puStack_b8;
  undefined8 *puStack_b0;
  undefined8 uStack_a8;
  longlong lStack_a0;
  longlong *plStack_98;
  undefined8 uStack_90;
  undefined1 uStack_88;
  undefined7 uStack_87;
  undefined8 uStack_78;
  ulonglong uStack_70;
  char cStack_68;
  undefined8 uStack_67;
  undefined8 uStack_5f;
  undefined8 uStack_57;
  undefined4 uStack_4f;
  undefined2 uStack_4b;
  undefined1 uStack_49;
  ulonglong uStack_48;
  
  uStack_90 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_e8;
  cVar5 = FUN_18057a5b0(2);
  if (cVar5 != '\0') {
    uVar8 = FUN_18057a310();
    uStack_c8 = 0x1c9c;
    FUN_18057a4b0(uVar8,2,&UNK_1807e2ed8,&UNK_1807e2f00);
  }
  puStack_b8 = (undefined8 *)0x0;
  puStack_b0 = (undefined8 *)0x0;
  lVar11 = 0;
  uStack_a8 = 0;
  pcVar1 = (char *)(param_2 + 5);
  uStack_70 = 0xf;
  uStack_78 = 0;
  uStack_88 = 0;
  lVar12 = lVar11;
  if (*pcVar1 != '\0') {
    lVar12 = -1;
    do {
      lVar12 = lVar12 + 1;
    } while (pcVar1[lVar12] != '\0');
  }
  FUN_180577de0(&uStack_88,pcVar1,lVar12);
  FUN_18058cf50(&uStack_88,&UNK_1807cc60c,&puStack_b8);
  if (0xf < uStack_70) {
    __3_YAXPEAX_Z(CONCAT71(uStack_87,uStack_88));
  }
  puVar10 = puStack_b0;
  puVar13 = puStack_b8;
  if ((ulonglong)((longlong)puStack_b0 - (longlong)puStack_b8 >> 5) < 2) {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar8 = FUN_18057a310();
      puStack_c0 = &UNK_1807e2d10;
      uStack_c8 = 0x1ca3;
      FUN_18057a4b0(uVar8,4,&UNK_1807cc748,&UNK_1807e2f00);
    }
    iVar7 = -0x1fffffff;
    puVar9 = puVar13;
    if (puVar13 != (undefined8 *)0x0) {
      for (; puVar9 != puVar10; puVar9 = puVar9 + 4) {
        if (0xf < (ulonglong)puVar9[3]) {
          __3_YAXPEAX_Z(*puVar9);
        }
        puVar9[3] = 0xf;
        puVar9[2] = 0;
        *(undefined1 *)puVar9 = 0;
      }
      goto code_r0x0001806332fa;
    }
  }
  else {
    puVar9 = puStack_b8;
    if (0xf < (ulonglong)puStack_b8[3]) {
      puVar9 = (undefined8 *)*puStack_b8;
    }
    uVar6 = atoi(puVar9);
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    FUN_1805d6520(0x180879580,&lStack_a0,uVar6);
    if (lStack_a0 == 0) {
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        uVar8 = FUN_18057a310();
        puStack_c0 = &UNK_1807e1128;
        uStack_c8 = 0x1ca7;
        FUN_18057a4b0(uVar8,4,&UNK_1807cc748,&UNK_1807e2f00);
      }
      plVar4 = plStack_98;
      iVar7 = -0x1ffffcfe;
      puVar9 = puVar13;
      if (plStack_98 != (longlong *)0x0) {
        LOCK();
        plVar2 = plStack_98 + 1;
        *(int *)plVar2 = (int)*plVar2 + -1;
        UNLOCK();
        puVar9 = puStack_b8;
        puVar13 = puStack_b8;
        puVar10 = puStack_b0;
        if ((int)*plVar2 == 0) {
          (**(code **)*plStack_98)(plStack_98);
          LOCK();
          piVar3 = (int *)((longlong)plVar4 + 0xc);
          *piVar3 = *piVar3 + -1;
          UNLOCK();
          puVar9 = puStack_b8;
          puVar13 = puStack_b8;
          puVar10 = puStack_b0;
          if (*piVar3 == 0) {
            (**(code **)(*plStack_98 + 8))();
            puVar9 = puStack_b8;
            puVar13 = puStack_b8;
            puVar10 = puStack_b0;
          }
        }
      }
      for (; puVar9 != puVar10; puVar9 = puVar9 + 4) {
        if (0xf < (ulonglong)puVar9[3]) {
          __3_YAXPEAX_Z(*puVar9);
        }
        puVar9[3] = 0xf;
        puVar9[2] = 0;
        *(undefined1 *)puVar9 = 0;
      }
    }
    else {
      iVar7 = FUN_180657be0(lStack_a0,puVar13 + 4,param_4);
      plVar4 = plStack_98;
      if (iVar7 == 0) {
        puVar9 = puVar13;
        if (plStack_98 != (longlong *)0x0) {
          LOCK();
          plVar2 = plStack_98 + 1;
          *(int *)plVar2 = (int)*plVar2 + -1;
          UNLOCK();
          puVar13 = puStack_b8;
          puVar9 = puStack_b8;
          puVar10 = puStack_b0;
          if ((int)*plVar2 == 0) {
            (**(code **)*plStack_98)(plStack_98);
            LOCK();
            piVar3 = (int *)((longlong)plVar4 + 0xc);
            *piVar3 = *piVar3 + -1;
            UNLOCK();
            puVar13 = puStack_b8;
            puVar9 = puStack_b8;
            puVar10 = puStack_b0;
            if (*piVar3 == 0) {
              (**(code **)(*plStack_98 + 8))();
              puVar13 = puStack_b8;
              puVar9 = puStack_b8;
              puVar10 = puStack_b0;
            }
          }
        }
        for (; puVar13 != puVar10; puVar13 = puVar13 + 4) {
          if (0xf < (ulonglong)puVar13[3]) {
            __3_YAXPEAX_Z(*puVar13);
          }
          puVar13[3] = 0xf;
          puVar13[2] = 0;
          *(undefined1 *)puVar13 = 0;
        }
        __3_YAXPEAX_Z(puVar9);
        goto code_r0x0001806333c9;
      }
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        uVar8 = FUN_18057a310();
        puStack_c0 = &UNK_1807e2e90;
        uStack_c8 = 0x1caa;
        FUN_18057a4b0(uVar8,4,&UNK_1807cc748,&UNK_1807e2f00);
      }
      plVar4 = plStack_98;
      puVar9 = puVar13;
      if (plStack_98 != (longlong *)0x0) {
        LOCK();
        plVar2 = plStack_98 + 1;
        *(int *)plVar2 = (int)*plVar2 + -1;
        UNLOCK();
        puVar9 = puStack_b8;
        puVar13 = puStack_b8;
        puVar10 = puStack_b0;
        if ((int)*plVar2 == 0) {
          (**(code **)*plStack_98)(plStack_98);
          LOCK();
          piVar3 = (int *)((longlong)plVar4 + 0xc);
          *piVar3 = *piVar3 + -1;
          UNLOCK();
          puVar9 = puStack_b8;
          puVar13 = puStack_b8;
          puVar10 = puStack_b0;
          if (*piVar3 == 0) {
            (**(code **)(*plStack_98 + 8))();
            puVar9 = puStack_b8;
            puVar13 = puStack_b8;
            puVar10 = puStack_b0;
          }
        }
      }
      for (; puVar9 != puVar10; puVar9 = puVar9 + 4) {
        if (0xf < (ulonglong)puVar9[3]) {
          __3_YAXPEAX_Z(*puVar9);
        }
        puVar9[3] = 0xf;
        puVar9[2] = 0;
        *(undefined1 *)puVar9 = 0;
      }
    }
code_r0x0001806332fa:
    __3_YAXPEAX_Z(puVar13);
  }
  cStack_68 = '\0';
  uStack_67 = 0;
  uStack_5f = 0;
  uStack_57 = 0;
  uStack_4f = 0;
  uStack_4b = 0;
  uStack_49 = 0;
  _snprintf(&cStack_68,0x1f,&UNK_1807d7c04,iVar7);
  if (cStack_68 != '\0') {
    lVar12 = -1;
    do {
      lVar11 = lVar12 + 1;
      pcVar1 = (char *)((longlong)&uStack_67 + lVar12);
      lVar12 = lVar11;
    } while (*pcVar1 != '\0');
  }
  FUN_180577de0(param_4,&cStack_68,lVar11);
code_r0x0001806333c9:
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_e8);
  return;
}

