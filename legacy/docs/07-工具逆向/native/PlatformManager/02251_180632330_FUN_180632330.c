
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180632330(undefined8 param_1,longlong param_2,undefined8 param_3,longlong param_4,
                  longlong param_5,longlong *param_6)

{
  char *pcVar1;
  longlong *plVar2;
  int *piVar3;
  longlong *plVar4;
  char cVar5;
  undefined4 uVar6;
  int iVar7;
  undefined4 uVar8;
  undefined8 uVar9;
  undefined8 *puVar10;
  undefined8 *puVar11;
  undefined8 *puVar12;
  longlong lVar13;
  longlong lVar14;
  undefined1 auStack_f8 [32];
  undefined4 uStack_d8;
  undefined *puStack_d0;
  undefined8 *puStack_c8;
  undefined8 *puStack_c0;
  undefined8 uStack_b8;
  int iStack_b0;
  longlong *plStack_a8;
  longlong *plStack_a0;
  longlong lStack_98;
  longlong *plStack_90;
  longlong lStack_88;
  longlong *plStack_80;
  longlong lStack_78;
  longlong *plStack_70;
  undefined8 uStack_68;
  undefined1 uStack_60;
  undefined7 uStack_5f;
  undefined8 uStack_50;
  ulonglong uStack_48;
  ulonglong uStack_40;
  
  uStack_68 = 0xfffffffffffffffe;
  uStack_40 = _DAT_1808559e0 ^ (ulonglong)auStack_f8;
  plStack_70 = param_6;
  lStack_78 = param_4;
  cVar5 = FUN_18057a5b0(2);
  if (cVar5 != '\0') {
    uVar9 = FUN_18057a310();
    uStack_d8 = 0x1c45;
    FUN_18057a4b0(uVar9,2,&UNK_1807e2df0,&UNK_1807e2e10);
  }
  puStack_c8 = (undefined8 *)0x0;
  puStack_c0 = (undefined8 *)0x0;
  lVar13 = 0;
  uStack_b8 = 0;
  pcVar1 = (char *)(param_2 + 5);
  uStack_48 = 0xf;
  uStack_50 = 0;
  uStack_60 = 0;
  lVar14 = -1;
  if (*pcVar1 != '\0') {
    lVar13 = -1;
    do {
      lVar13 = lVar13 + 1;
    } while (pcVar1[lVar13] != '\0');
  }
  FUN_180577de0(&uStack_60,pcVar1,lVar13);
  FUN_18058cf50(&uStack_60,&UNK_1807cc60c,&puStack_c8);
  if (0xf < uStack_48) {
    __3_YAXPEAX_Z(CONCAT71(uStack_5f,uStack_60));
  }
  puVar12 = puStack_c0;
  puVar11 = puStack_c8;
  if ((ulonglong)((longlong)puStack_c0 - (longlong)puStack_c8 >> 5) < 2) {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar9 = FUN_18057a310();
      puStack_d0 = &UNK_1807e2d10;
      uStack_d8 = 0x1c4c;
      FUN_18057a4b0(uVar9,4,&UNK_1807cc748,&UNK_1807e2e10);
    }
    iVar7 = -0x1fffffff;
    puVar10 = puVar11;
    if (puVar11 != (undefined8 *)0x0) {
      for (; puVar10 != puVar12; puVar10 = puVar10 + 4) {
        if (0xf < (ulonglong)puVar10[3]) {
          __3_YAXPEAX_Z(*puVar10);
        }
        puVar10[3] = 0xf;
        puVar10[2] = 0;
        *(undefined1 *)puVar10 = 0;
      }
      __3_YAXPEAX_Z(puVar11);
    }
  }
  else {
    puVar10 = puStack_c8;
    if (0xf < (ulonglong)puStack_c8[3]) {
      puVar10 = (undefined8 *)*puStack_c8;
    }
    uVar6 = atoi(puVar10);
    if ((uRam000000018087957c & 1) == 0) {
      uRam000000018087957c = uRam000000018087957c | 1;
      FUN_1805d2e40();
      FUN_180745c88(&UNK_18075ec30);
    }
    FUN_1805d6520(0x180879580,&plStack_a8,uVar6);
    if (plStack_a8 == (longlong *)0x0) {
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        uVar9 = FUN_18057a310();
        puStack_d0 = &UNK_1807e1128;
        uStack_d8 = 0x1c50;
        FUN_18057a4b0(uVar9,4,&UNK_1807cc748,&UNK_1807e2e10);
      }
      plVar4 = plStack_a0;
      puVar10 = puVar11;
      if (plStack_a0 != (longlong *)0x0) {
        LOCK();
        plVar2 = plStack_a0 + 1;
        *(int *)plVar2 = (int)*plVar2 + -1;
        UNLOCK();
        puVar11 = puStack_c8;
        puVar12 = puStack_c0;
        puVar10 = puStack_c8;
        if ((int)*plVar2 == 0) {
          (**(code **)*plStack_a0)(plStack_a0);
          LOCK();
          piVar3 = (int *)((longlong)plVar4 + 0xc);
          *piVar3 = *piVar3 + -1;
          UNLOCK();
          puVar11 = puStack_c8;
          puVar12 = puStack_c0;
          puVar10 = puStack_c8;
          if (*piVar3 == 0) {
            (**(code **)(*plStack_a0 + 8))();
            puVar11 = puStack_c8;
            puVar12 = puStack_c0;
            puVar10 = puStack_c8;
          }
        }
      }
      for (; puVar11 != puVar12; puVar11 = puVar11 + 4) {
        if (0xf < (ulonglong)puVar11[3]) {
          __3_YAXPEAX_Z(*puVar11);
        }
        puVar11[3] = 0xf;
        puVar11[2] = 0;
        *(undefined1 *)puVar11 = 0;
      }
      __3_YAXPEAX_Z(puVar10);
      iVar7 = -0x1ffffcfe;
    }
    else {
      iStack_b0 = FUN_180656af0(plStack_a8,puVar11 + 4);
      if (iStack_b0 == 0) {
        uVar8 = *(undefined4 *)((longlong)plStack_a8 + 0x1ac);
        if ((uRam000000018087957c & 1) == 0) {
          uRam000000018087957c = uRam000000018087957c | 1;
          FUN_1805d2e40();
          FUN_180745c88(&UNK_18075ec30);
        }
        FUN_1805d6520(0x180879580,&lStack_88,uVar8);
        if (lStack_88 != 0) {
          FUN_180657500(lStack_88,uVar6,puVar11 + 4);
        }
        iVar7 = (**(code **)(*plStack_a8 + 0x68))(plStack_a8);
        if (iVar7 != 1) {
          if ((uRam000000018087957c & 1) == 0) {
            uRam000000018087957c = uRam000000018087957c | 1;
            FUN_1805d2e40();
            FUN_180745c88(&UNK_18075ec30);
          }
          uVar8 = (**(code **)(*plStack_a8 + 0xf0))(plStack_a8);
          FUN_1805dd580(0x180879580,&lStack_98,uVar8);
          if (lStack_98 != 0) {
            FUN_180657500(lStack_98,uVar6,puVar11 + 4);
          }
          plVar4 = plStack_90;
          if (plStack_90 != (longlong *)0x0) {
            LOCK();
            plVar2 = plStack_90 + 1;
            *(int *)plVar2 = (int)*plVar2 + -1;
            UNLOCK();
            puVar11 = puStack_c8;
            puVar12 = puStack_c0;
            if ((int)*plVar2 == 0) {
              (**(code **)*plStack_90)(plStack_90);
              LOCK();
              piVar3 = (int *)((longlong)plVar4 + 0xc);
              *piVar3 = *piVar3 + -1;
              UNLOCK();
              puVar11 = puStack_c8;
              puVar12 = puStack_c0;
              if (*piVar3 == 0) {
                (**(code **)(*plStack_90 + 8))();
                puVar11 = puStack_c8;
                puVar12 = puStack_c0;
              }
            }
          }
        }
        plVar4 = plStack_80;
        if (plStack_80 != (longlong *)0x0) {
          LOCK();
          plVar2 = plStack_80 + 1;
          *(int *)plVar2 = (int)*plVar2 + -1;
          UNLOCK();
          puVar11 = puStack_c8;
          puVar12 = puStack_c0;
          if ((int)*plVar2 == 0) {
            (**(code **)*plStack_80)(plStack_80);
            LOCK();
            piVar3 = (int *)((longlong)plVar4 + 0xc);
            *piVar3 = *piVar3 + -1;
            UNLOCK();
            puVar11 = puStack_c8;
            puVar12 = puStack_c0;
            if (*piVar3 == 0) {
              (**(code **)(*plStack_80 + 8))();
              puVar11 = puStack_c8;
              puVar12 = puStack_c0;
            }
          }
        }
        plVar4 = plStack_a0;
        puVar10 = puVar11;
        if (plStack_a0 != (longlong *)0x0) {
          LOCK();
          plVar2 = plStack_a0 + 1;
          *(int *)plVar2 = (int)*plVar2 + -1;
          UNLOCK();
          puVar11 = puStack_c8;
          puVar12 = puStack_c0;
          puVar10 = puStack_c8;
          if ((int)*plVar2 == 0) {
            (**(code **)*plStack_a0)(plStack_a0);
            LOCK();
            piVar3 = (int *)((longlong)plVar4 + 0xc);
            *piVar3 = *piVar3 + -1;
            UNLOCK();
            puVar11 = puStack_c8;
            puVar12 = puStack_c0;
            puVar10 = puStack_c8;
            if (*piVar3 == 0) {
              (**(code **)(*plStack_a0 + 8))();
              puVar11 = puStack_c8;
              puVar12 = puStack_c0;
              puVar10 = puStack_c8;
            }
          }
        }
        for (; puVar11 != puVar12; puVar11 = puVar11 + 4) {
          if (0xf < (ulonglong)puVar11[3]) {
            __3_YAXPEAX_Z(*puVar11);
          }
          puVar11[3] = 0xf;
          puVar11[2] = 0;
          *(undefined1 *)puVar11 = 0;
        }
        __3_YAXPEAX_Z(puVar10);
        param_4 = lStack_78;
        _snprintf(lStack_78,param_5 + -1,&UNK_1807d7774);
        goto code_r0x000180632880;
      }
      cVar5 = FUN_18057a5b0(4);
      if (cVar5 != '\0') {
        uVar9 = FUN_18057a310();
        puStack_d0 = &UNK_1807e2dd8;
        uStack_d8 = 0x1c53;
        FUN_18057a4b0(uVar9,4,&UNK_1807cc748,&UNK_1807e2e10);
      }
      plVar4 = plStack_a0;
      puVar10 = puVar11;
      if (plStack_a0 != (longlong *)0x0) {
        LOCK();
        plVar2 = plStack_a0 + 1;
        *(int *)plVar2 = (int)*plVar2 + -1;
        UNLOCK();
        puVar11 = puStack_c8;
        puVar12 = puStack_c0;
        puVar10 = puStack_c8;
        if ((int)*plVar2 == 0) {
          (**(code **)*plStack_a0)(plStack_a0);
          LOCK();
          piVar3 = (int *)((longlong)plVar4 + 0xc);
          *piVar3 = *piVar3 + -1;
          UNLOCK();
          puVar11 = puStack_c8;
          puVar12 = puStack_c0;
          puVar10 = puStack_c8;
          if (*piVar3 == 0) {
            (**(code **)(*plStack_a0 + 8))();
            puVar11 = puStack_c8;
            puVar12 = puStack_c0;
            puVar10 = puStack_c8;
          }
        }
      }
      for (; puVar11 != puVar12; puVar11 = puVar11 + 4) {
        if (0xf < (ulonglong)puVar11[3]) {
          __3_YAXPEAX_Z(*puVar11);
        }
        puVar11[3] = 0xf;
        puVar11[2] = 0;
        *(undefined1 *)puVar11 = 0;
      }
      __3_YAXPEAX_Z(puVar10);
      iVar7 = iStack_b0;
    }
  }
  _snprintf(param_4,param_5 + -1,&UNK_1807d7c04,iVar7);
code_r0x000180632880:
  do {
    lVar14 = lVar14 + 1;
  } while (*(char *)(param_4 + lVar14) != '\0');
  *plStack_70 = lVar14;
  FUN_180745b60(uStack_40 ^ (ulonglong)auStack_f8);
  return;
}

