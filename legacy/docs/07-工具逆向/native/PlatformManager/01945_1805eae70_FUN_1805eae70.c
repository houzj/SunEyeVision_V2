
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1805eae70(undefined8 param_1,longlong *param_2)

{
  int *piVar1;
  char cVar2;
  int iVar3;
  undefined4 uVar4;
  undefined8 uVar5;
  undefined8 *puVar6;
  longlong *plVar7;
  longlong *plVar8;
  undefined8 *puVar9;
  longlong *plVar10;
  longlong lVar11;
  undefined8 *puVar12;
  undefined1 auStack_c8 [32];
  undefined4 uStack_a8;
  undefined4 uStack_a0;
  undefined8 *puStack_98;
  undefined8 *puStack_90;
  undefined8 uStack_88;
  longlong *plStack_80;
  longlong *plStack_78;
  longlong *plStack_70;
  undefined8 uStack_68;
  undefined8 uStack_60;
  undefined1 uStack_58;
  undefined7 uStack_57;
  undefined8 uStack_48;
  ulonglong uStack_40;
  ulonglong uStack_38;
  
  uStack_60 = 0xfffffffffffffffe;
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_c8;
  plStack_70 = param_2;
  uStack_68 = param_1;
  if (param_2[1] != 0) {
    cVar2 = FUN_18057a5b0(2);
    if (cVar2 != '\0') {
      uVar5 = FUN_18057a310();
      uStack_a8 = 0x1b89;
      FUN_18057a4b0(uVar5,2,&UNK_1807da0e8,&UNK_1807d9fc8);
    }
    puStack_98 = (undefined8 *)0x0;
    puStack_90 = (undefined8 *)0x0;
    uStack_88 = 0;
    plVar8 = *(longlong **)*param_2;
    puVar9 = puStack_98;
    puVar12 = puStack_90;
    if (plVar8 != (longlong *)*param_2) {
      puVar12 = (undefined8 *)0x0;
      puVar9 = (undefined8 *)0x0;
      do {
        lVar11 = 0;
        for (puVar6 = puVar9; puVar6 != puVar12; puVar6 = puVar6 + 4) {
          if (0xf < (ulonglong)puVar6[3]) {
            __3_YAXPEAX_Z(*puVar6);
          }
          puVar6[3] = 0xf;
          puVar6[2] = 0;
          *(undefined1 *)puVar6 = 0;
        }
        plVar10 = plVar8 + 2;
        plVar7 = plVar10;
        if (0xf < (ulonglong)plVar8[5]) {
          plVar7 = (longlong *)*plVar10;
        }
        uStack_40 = 0xf;
        uStack_48 = 0;
        uStack_58 = 0;
        if ((char)*plVar7 != '\0') {
          lVar11 = -1;
          do {
            lVar11 = lVar11 + 1;
          } while (*(char *)((longlong)plVar7 + lVar11) != '\0');
        }
        puStack_90 = puVar9;
        FUN_180577de0(&uStack_58,plVar7,lVar11);
        iVar3 = FUN_18058cf50(&uStack_58,&UNK_1807cd240,&puStack_98);
        if (0xf < uStack_40) {
          __3_YAXPEAX_Z(CONCAT71(uStack_57,uStack_58));
        }
        puVar12 = puStack_90;
        puVar9 = puStack_98;
        if ((iVar3 != 0) || ((ulonglong)((longlong)puStack_90 - (longlong)puStack_98 >> 5) < 10)) {
          cVar2 = FUN_18057a5b0(4);
          if (cVar2 != '\0') {
            uVar5 = FUN_18057a310();
            uStack_a8 = 0x1b94;
            FUN_18057a4b0(uVar5,4,&UNK_1807da0d0,&UNK_1807d9fc8);
          }
          goto code_r0x0001805eb230;
        }
        puVar6 = puStack_98;
        if (0xf < (ulonglong)puStack_98[3]) {
          puVar6 = (undefined8 *)*puStack_98;
        }
        uVar4 = atoi(puVar6);
        puVar6 = puVar9 + 0xc;
        FUN_1805dd580(uStack_68,&plStack_80,uVar4);
        if (plStack_80 == (longlong *)0x0) {
          cVar2 = FUN_18057a5b0(4);
          if (cVar2 != '\0') {
            uVar5 = FUN_18057a310();
            uStack_a8 = 0x1ba0;
            uStack_a0 = uVar4;
            FUN_18057a4b0(uVar5,4,&UNK_1807d97c8,&UNK_1807d9fc8);
          }
          plVar8 = plStack_78;
          if (plStack_78 != (longlong *)0x0) {
            LOCK();
            plVar10 = plStack_78 + 1;
            *(int *)plVar10 = (int)*plVar10 + -1;
            UNLOCK();
            puVar9 = puStack_98;
            puVar12 = puStack_90;
            if ((int)*plVar10 == 0) {
              (**(code **)*plStack_78)(plStack_78);
              LOCK();
              piVar1 = (int *)((longlong)plVar8 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              puVar9 = puStack_98;
              puVar12 = puStack_90;
              if (*piVar1 == 0) {
                (**(code **)(*plStack_78 + 8))();
                puVar9 = puStack_98;
                puVar12 = puStack_90;
              }
            }
          }
          goto code_r0x0001805eb230;
        }
        if (0xf < (ulonglong)plVar8[5]) {
          plVar10 = (longlong *)*plVar10;
        }
        if (0xf < (ulonglong)puVar9[0xf]) {
          puVar6 = (undefined8 *)*puVar6;
        }
        iVar3 = (**(code **)(*plStack_80 + 0x168))(plStack_80,puVar6,plVar10,plVar8[4]);
        plVar10 = plStack_78;
        if (iVar3 != 0) {
          if (plStack_78 != (longlong *)0x0) {
            LOCK();
            plVar8 = plStack_78 + 1;
            *(int *)plVar8 = (int)*plVar8 + -1;
            UNLOCK();
            puVar9 = puStack_98;
            puVar12 = puStack_90;
            if ((int)*plVar8 == 0) {
              (**(code **)*plStack_78)(plStack_78);
              LOCK();
              piVar1 = (int *)((longlong)plVar10 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              puVar9 = puStack_98;
              puVar12 = puStack_90;
              if (*piVar1 == 0) {
                (**(code **)(*plStack_78 + 8))();
                puVar9 = puStack_98;
                puVar12 = puStack_90;
              }
            }
          }
          break;
        }
        if (plStack_78 != (longlong *)0x0) {
          LOCK();
          plVar7 = plStack_78 + 1;
          *(int *)plVar7 = (int)*plVar7 + -1;
          UNLOCK();
          puVar9 = puStack_98;
          puVar12 = puStack_90;
          if ((int)*plVar7 == 0) {
            (**(code **)*plStack_78)(plStack_78);
            LOCK();
            piVar1 = (int *)((longlong)plVar10 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            puVar9 = puStack_98;
            puVar12 = puStack_90;
            if (*piVar1 == 0) {
              (**(code **)(*plStack_78 + 8))();
              puVar9 = puStack_98;
              puVar12 = puStack_90;
            }
          }
        }
        plVar8 = (longlong *)*plVar8;
      } while (plVar8 != (longlong *)*plStack_70);
    }
    cVar2 = FUN_18057a5b0(2);
    if (cVar2 != '\0') {
      if ((uRam00000001808793b0 & 1) == 0) {
        uRam00000001808793b0 = uRam00000001808793b0 | 1;
        uRam0000000180879360 = 1;
        uRam0000000180879368 = 0;
        uRam0000000180879370 = 0;
        uRam0000000180879378 = 0;
        uRam0000000180879380 = 0;
        uRam0000000180879388 = 0;
        uRam0000000180879390 = 0;
        uRam0000000180879398 = 0;
        uRam00000001808793a0 = 0;
        FUN_180745c88(&UNK_18075e4e0);
      }
      uStack_a8 = 0x1bab;
      FUN_18057a4b0(0x180879360,2,&UNK_1807da0a8,&UNK_1807d9fc8);
    }
code_r0x0001805eb230:
    puVar6 = puVar9;
    if (puVar9 != (undefined8 *)0x0) {
      for (; puVar6 != puVar12; puVar6 = puVar6 + 4) {
        if (0xf < (ulonglong)puVar6[3]) {
          __3_YAXPEAX_Z(*puVar6);
        }
        puVar6[3] = 0xf;
        puVar6[2] = 0;
        *(undefined1 *)puVar6 = 0;
      }
      __3_YAXPEAX_Z(puVar9);
    }
  }
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_c8);
  return;
}

