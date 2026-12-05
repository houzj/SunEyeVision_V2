
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180631840(undefined8 param_1,longlong param_2,undefined8 param_3,longlong param_4,
                  longlong param_5,longlong *param_6)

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
  undefined8 *puVar11;
  longlong lVar12;
  longlong lVar13;
  undefined1 auStack_c8 [32];
  undefined4 uStack_a8;
  undefined *puStack_a0;
  undefined8 *puStack_98;
  undefined8 *puStack_90;
  undefined8 uStack_88;
  longlong lStack_80;
  longlong *plStack_78;
  undefined8 uStack_70;
  undefined1 uStack_68;
  undefined7 uStack_67;
  undefined8 uStack_58;
  ulonglong uStack_50;
  ulonglong uStack_48;
  
  uStack_70 = 0xfffffffffffffffe;
  uStack_48 = _DAT_1808559e0 ^ (ulonglong)auStack_c8;
  cVar5 = FUN_18057a5b0(1);
  if (cVar5 != '\0') {
    uVar8 = FUN_18057a310();
    uStack_a8 = 0x1c09;
    FUN_18057a4b0(uVar8,1,&UNK_1807e2d28,&UNK_1807e2c48);
  }
  puStack_98 = (undefined8 *)0x0;
  puStack_90 = (undefined8 *)0x0;
  lVar12 = 0;
  uStack_88 = 0;
  pcVar1 = (char *)(param_2 + 5);
  uStack_50 = 0xf;
  uStack_58 = 0;
  uStack_68 = 0;
  lVar13 = -1;
  if (*pcVar1 != '\0') {
    lVar12 = -1;
    do {
      lVar12 = lVar12 + 1;
    } while (pcVar1[lVar12] != '\0');
  }
  FUN_180577de0(&uStack_68,pcVar1,lVar12);
  FUN_18058cf50(&uStack_68,&UNK_1807cc60c,&puStack_98);
  if (0xf < uStack_50) {
    __3_YAXPEAX_Z(CONCAT71(uStack_67,uStack_68));
  }
  puVar11 = puStack_90;
  puVar10 = puStack_98;
  if ((ulonglong)((longlong)puStack_90 - (longlong)puStack_98 >> 5) < 2) {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar8 = FUN_18057a310();
      puStack_a0 = &UNK_1807e2d10;
      uStack_a8 = 0x1c10;
      FUN_18057a4b0(uVar8,4,&UNK_1807cc748,&UNK_1807e2c48);
    }
    iVar7 = -0x1fffffff;
    puVar9 = puVar10;
    if (puVar10 != (undefined8 *)0x0) {
      for (; puVar9 != puVar11; puVar9 = puVar9 + 4) {
        if (0xf < (ulonglong)puVar9[3]) {
          __3_YAXPEAX_Z(*puVar9);
        }
        puVar9[3] = 0xf;
        puVar9[2] = 0;
        *(undefined1 *)puVar9 = 0;
      }
      goto code_r0x000180631baf;
    }
  }
  else {
    puVar9 = puStack_98;
    if (0xf < (ulonglong)puStack_98[3]) {
      puVar9 = (undefined8 *)*puStack_98;
    }
    uVar6 = atoi(puVar9);
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    FUN_1805d6520(0x180879580,&lStack_80,uVar6);
    if (lStack_80 == 0) {
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        uVar8 = FUN_18057a310();
        puStack_a0 = &UNK_1807e1128;
        uStack_a8 = 0x1c14;
        FUN_18057a4b0(uVar8,4,&UNK_1807cc748,&UNK_1807e2c48);
      }
      plVar4 = plStack_78;
      iVar7 = -0x1ffffcfe;
      puVar9 = puVar10;
      if (plStack_78 != (longlong *)0x0) {
        LOCK();
        plVar2 = plStack_78 + 1;
        *(int *)plVar2 = (int)*plVar2 + -1;
        UNLOCK();
        puVar9 = puStack_98;
        puVar11 = puStack_90;
        puVar10 = puStack_98;
        if ((int)*plVar2 == 0) {
          (**(code **)*plStack_78)(plStack_78);
          LOCK();
          piVar3 = (int *)((longlong)plVar4 + 0xc);
          *piVar3 = *piVar3 + -1;
          UNLOCK();
          puVar9 = puStack_98;
          puVar11 = puStack_90;
          puVar10 = puStack_98;
          if (*piVar3 == 0) {
            (**(code **)(*plStack_78 + 8))();
            puVar9 = puStack_98;
            puVar11 = puStack_90;
            puVar10 = puStack_98;
          }
        }
      }
      for (; puVar9 != puVar11; puVar9 = puVar9 + 4) {
        if (0xf < (ulonglong)puVar9[3]) {
          __3_YAXPEAX_Z(*puVar9);
        }
        puVar9[3] = 0xf;
        puVar9[2] = 0;
        *(undefined1 *)puVar9 = 0;
      }
    }
    else {
      iVar7 = FUN_180656700(lStack_80,puVar10 + 4);
      plVar4 = plStack_78;
      if (iVar7 == 0) {
        puVar9 = puVar10;
        if (plStack_78 != (longlong *)0x0) {
          LOCK();
          plVar2 = plStack_78 + 1;
          *(int *)plVar2 = (int)*plVar2 + -1;
          UNLOCK();
          puVar10 = puStack_98;
          puVar11 = puStack_90;
          puVar9 = puStack_98;
          if ((int)*plVar2 == 0) {
            (**(code **)*plStack_78)(plStack_78);
            LOCK();
            piVar3 = (int *)((longlong)plVar4 + 0xc);
            *piVar3 = *piVar3 + -1;
            UNLOCK();
            puVar10 = puStack_98;
            puVar11 = puStack_90;
            puVar9 = puStack_98;
            if (*piVar3 == 0) {
              (**(code **)(*plStack_78 + 8))();
              puVar10 = puStack_98;
              puVar11 = puStack_90;
              puVar9 = puStack_98;
            }
          }
        }
        for (; puVar10 != puVar11; puVar10 = puVar10 + 4) {
          if (0xf < (ulonglong)puVar10[3]) {
            __3_YAXPEAX_Z(*puVar10);
          }
          puVar10[3] = 0xf;
          puVar10[2] = 0;
          *(undefined1 *)puVar10 = 0;
        }
        __3_YAXPEAX_Z(puVar9);
        _snprintf(param_4,param_5 + -1,&UNK_1807d7774);
        goto code_r0x000180631c60;
      }
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        uVar8 = FUN_18057a310();
        puStack_a0 = &UNK_1807e2cf8;
        uStack_a8 = 0x1c17;
        FUN_18057a4b0(uVar8,4,&UNK_1807cc748,&UNK_1807e2c48);
      }
      plVar4 = plStack_78;
      puVar9 = puVar10;
      if (plStack_78 != (longlong *)0x0) {
        LOCK();
        plVar2 = plStack_78 + 1;
        *(int *)plVar2 = (int)*plVar2 + -1;
        UNLOCK();
        puVar9 = puStack_98;
        puVar11 = puStack_90;
        puVar10 = puStack_98;
        if ((int)*plVar2 == 0) {
          (**(code **)*plStack_78)(plStack_78);
          LOCK();
          piVar3 = (int *)((longlong)plVar4 + 0xc);
          *piVar3 = *piVar3 + -1;
          UNLOCK();
          puVar9 = puStack_98;
          puVar11 = puStack_90;
          puVar10 = puStack_98;
          if (*piVar3 == 0) {
            (**(code **)(*plStack_78 + 8))();
            puVar9 = puStack_98;
            puVar11 = puStack_90;
            puVar10 = puStack_98;
          }
        }
      }
      for (; puVar9 != puVar11; puVar9 = puVar9 + 4) {
        if (0xf < (ulonglong)puVar9[3]) {
          __3_YAXPEAX_Z(*puVar9);
        }
        puVar9[3] = 0xf;
        puVar9[2] = 0;
        *(undefined1 *)puVar9 = 0;
      }
    }
code_r0x000180631baf:
    __3_YAXPEAX_Z(puVar10);
  }
  _snprintf(param_4,param_5 + -1,&UNK_1807d7c04,iVar7);
code_r0x000180631c60:
  do {
    lVar13 = lVar13 + 1;
  } while (*(char *)(param_4 + lVar13) != '\0');
  *param_6 = lVar13;
  FUN_180745b60(uStack_48 ^ (ulonglong)auStack_c8);
  return;
}

