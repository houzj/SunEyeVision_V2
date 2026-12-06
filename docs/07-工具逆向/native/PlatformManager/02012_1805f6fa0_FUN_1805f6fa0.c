
undefined8 FUN_1805f6fa0(longlong param_1,longlong *param_2)

{
  int *piVar1;
  longlong *plVar2;
  longlong lVar3;
  longlong *plVar4;
  char cVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  undefined8 uVar8;
  longlong lVar9;
  undefined8 *puVar10;
  undefined8 *puVar11;
  undefined8 *puVar12;
  undefined8 *puVar13;
  undefined8 *puVar14;
  undefined4 extraout_XMM0_Da;
  undefined4 uVar15;
  undefined4 extraout_XMM0_Da_00;
  undefined4 uVar16;
  undefined4 extraout_XMM0_Da_01;
  int aiStackX_18 [2];
  int aiStackX_20 [2];
  undefined8 in_stack_ffffffffffffff08;
  undefined8 *puStack_e8;
  longlong lStack_e0;
  int aiStack_d8 [2];
  undefined8 *puStack_d0;
  undefined8 uStack_c8;
  longlong *plStack_c0;
  longlong *plStack_b8;
  undefined8 *puStack_b0;
  undefined8 uStack_a8;
  int *piStack_a0;
  int *piStack_98;
  undefined8 *puStack_90;
  undefined8 *puStack_88;
  undefined8 *puStack_80;
  int *piStack_78;
  undefined8 uStack_70;
  longlong lStack_68;
  longlong *plStack_60;
  longlong lStack_58;
  undefined1 auStack_50 [8];
  longlong *plStack_48;
  
  uVar16 = (undefined4)((ulonglong)in_stack_ffffffffffffff08 >> 0x20);
  uStack_70 = 0xfffffffffffffffe;
  lStack_e0 = 0;
  puVar6 = (undefined8 *)FUN_1805a1900(param_1,0,0);
  puStack_e8 = puVar6;
  if ((uRam0000000180976944 & 1) == 0) {
    uRam0000000180976944 = uRam0000000180976944 | 1;
    puRam0000000180976948 = &UNK_1807ecd40;
    uRam0000000180976950 = 0;
    uRam0000000180976958 = 0;
    FUN_180745c88(FUN_18075fac0);
  }
  puVar7 = (undefined8 *)FUN_1806b0e80(0x180976948,auStack_50);
  plStack_c0 = (longlong *)*puVar7;
  plStack_b8 = (longlong *)puVar7[1];
  *puVar7 = 0;
  puVar7[1] = 0;
  uVar15 = extraout_XMM0_Da;
  if (plStack_48 != (longlong *)0x0) {
    LOCK();
    plVar4 = plStack_48 + 1;
    *(int *)plVar4 = (int)*plVar4 + -1;
    UNLOCK();
    puVar6 = puStack_e8;
    if ((int)*plVar4 == 0) {
      uVar15 = (**(code **)*plStack_48)(plStack_48);
      LOCK();
      piVar1 = (int *)((longlong)plStack_48 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      puVar6 = puStack_e8;
      if (*piVar1 == 0) {
        uVar15 = (**(code **)(*plStack_48 + 8))(plStack_48);
        puVar6 = puStack_e8;
      }
    }
  }
  plVar4 = plStack_c0;
  if (plStack_c0 == (longlong *)0x0) {
    cVar5 = FUN_18057a5b0(4);
    if (cVar5 != '\0') {
      uVar8 = FUN_18057a310();
      FUN_18057a4b0(uVar8,4,&UNK_1807cc748,&UNK_1807dbfe8,CONCAT44(uVar16,0x25b1),&UNK_1807dbec0);
    }
    uVar8 = 0xe0000003;
  }
  else {
    plVar2 = plStack_c0 + 0x3b;
    plStack_60 = plVar2;
    if (plVar2 != (longlong *)0x0) {
      uVar15 = EnterCriticalSection(plVar2);
    }
    if (plVar4[0x41] == 0) {
      if (plVar2 != (longlong *)0x0) {
        uVar15 = LeaveCriticalSection(plVar2);
      }
    }
    else {
      uVar15 = FUN_1806583b0(&puStack_e8,puVar6,*(undefined8 *)plVar4[0x40]);
      if (plVar2 != (longlong *)0x0) {
        uVar15 = LeaveCriticalSection(plVar2);
      }
      if (lStack_e0 != 0) {
        aiStackX_18[0] = (**(code **)(*plVar4 + 0x58))(plVar4);
        puVar6 = (undefined8 *)*param_2;
        cVar5 = *(char *)((longlong)puVar6[1] + 0x19);
        puVar7 = puVar6;
        puVar13 = (undefined8 *)puVar6[1];
        while (cVar5 == '\0') {
          if (*(int *)(puVar13 + 4) < aiStackX_18[0]) {
            puVar10 = (undefined8 *)puVar13[2];
            puVar13 = puVar7;
          }
          else {
            puVar10 = (undefined8 *)*puVar13;
          }
          puVar7 = puVar13;
          puVar13 = puVar10;
          cVar5 = *(char *)((longlong)puVar10 + 0x19);
        }
        if ((puVar7 == puVar6) ||
           (uVar15 = extraout_XMM0_Da_00, aiStackX_18[0] < *(int *)(puVar7 + 4))) {
          piStack_78 = aiStackX_18;
          lVar9 = FUN_1805a3670(param_2,aiStackX_18[0],&piStack_78);
          uVar15 = FUN_1805a36f0(param_2,&puStack_80,puVar7,lVar9 + 0x20,lVar9);
          puVar7 = puStack_80;
        }
        if ((undefined8 **)(puVar7 + 5) != &puStack_e8) {
          uVar15 = FUN_1805a2700(puVar7 + 5,*puStack_e8,puStack_e8);
        }
      }
    }
    uStack_c8 = 0;
    puStack_d0 = (undefined8 *)FUN_18058c5d0(uVar15,0,0);
    uVar16 = FUN_1805dd720(param_1,&puStack_d0);
    puVar7 = puStack_d0;
    for (puVar6 = (undefined8 *)*puStack_d0; puVar6 != puVar7; puVar6 = (undefined8 *)*puVar6) {
      uVar16 = FUN_18059f090(&puStack_e8);
      lVar3 = puVar6[2];
      lVar9 = lVar3 + 0x1d8;
      lStack_58 = lVar9;
      if (lVar9 != 0) {
        uVar16 = EnterCriticalSection(lVar9);
      }
      if (*(longlong *)(lVar3 + 0x208) != 0) {
        uVar16 = FUN_1806583b0(&puStack_e8,puStack_e8,**(undefined8 **)(lVar3 + 0x200));
      }
      if (lVar9 != 0) {
        uVar16 = LeaveCriticalSection(lVar9);
      }
      if (lStack_e0 != 0) {
        aiStackX_20[0] = (**(code **)(*(longlong *)puVar6[2] + 0xf0))();
        puVar13 = (undefined8 *)*param_2;
        cVar5 = *(char *)((longlong)puVar13[1] + 0x19);
        puVar10 = puVar13;
        puVar14 = (undefined8 *)puVar13[1];
        while (cVar5 == '\0') {
          if (*(int *)(puVar14 + 4) < aiStackX_20[0]) {
            puVar11 = (undefined8 *)puVar14[2];
            puVar14 = puVar10;
          }
          else {
            puVar11 = (undefined8 *)*puVar14;
          }
          puVar10 = puVar14;
          puVar14 = puVar11;
          cVar5 = *(char *)((longlong)puVar11 + 0x19);
        }
        if ((puVar10 == puVar13) ||
           (uVar16 = extraout_XMM0_Da_01, aiStackX_20[0] < *(int *)(puVar10 + 4))) {
          piStack_98 = aiStackX_20;
          lVar9 = FUN_1805a3670(param_2,aiStackX_20[0],&piStack_98);
          uVar16 = FUN_1805a36f0(param_2,&puStack_88,puVar10,lVar9 + 0x20,lVar9);
          puVar10 = puStack_88;
        }
        if ((undefined8 **)(puVar10 + 5) != &puStack_e8) {
          uVar16 = FUN_1805a2700(puVar10 + 5,*puStack_e8,puStack_e8);
        }
      }
    }
    uStack_a8 = 0;
    puStack_b0 = (undefined8 *)FUN_18058c5d0(uVar16,0,0);
    FUN_180699da0(param_1 + 0x7d490,&puStack_b0);
    puVar13 = puStack_b0;
    for (puVar6 = (undefined8 *)*puStack_b0; puVar6 != puVar13; puVar6 = (undefined8 *)*puVar6) {
      FUN_18059f090(&puStack_e8);
      lVar3 = puVar6[2];
      lVar9 = lVar3 + 0x1d8;
      lStack_68 = lVar9;
      if (lVar9 != 0) {
        EnterCriticalSection(lVar9);
      }
      if (*(longlong *)(lVar3 + 0x208) != 0) {
        FUN_1806583b0(&puStack_e8,puStack_e8,**(undefined8 **)(lVar3 + 0x200));
      }
      if (lVar9 != 0) {
        LeaveCriticalSection(lVar9);
      }
      if (lStack_e0 != 0) {
        aiStack_d8[0] = (**(code **)(*(longlong *)puVar6[2] + 0x58))();
        puVar10 = (undefined8 *)*param_2;
        cVar5 = *(char *)((longlong)puVar10[1] + 0x19);
        puVar14 = puVar10;
        puVar11 = (undefined8 *)puVar10[1];
        while (cVar5 == '\0') {
          if (*(int *)(puVar11 + 4) < aiStack_d8[0]) {
            puVar12 = (undefined8 *)puVar11[2];
            puVar11 = puVar14;
          }
          else {
            puVar12 = (undefined8 *)*puVar11;
          }
          puVar14 = puVar11;
          puVar11 = puVar12;
          cVar5 = *(char *)((longlong)puVar12 + 0x19);
        }
        if ((puVar14 == puVar10) || (aiStack_d8[0] < *(int *)(puVar14 + 4))) {
          piStack_a0 = aiStack_d8;
          lVar9 = FUN_1805a3670(param_2,aiStack_d8[0],&piStack_a0);
          FUN_1805a36f0(param_2,&puStack_90,puVar14,lVar9 + 0x20,lVar9);
          puVar14 = puStack_90;
        }
        if ((undefined8 **)(puVar14 + 5) != &puStack_e8) {
          FUN_1805a2700(puVar14 + 5,*puStack_e8,puStack_e8);
        }
      }
    }
    puVar6 = (undefined8 *)*puVar13;
    *puVar13 = puVar13;
    puVar13[1] = puVar13;
    if (puVar6 != puVar13) {
      do {
        puVar10 = (undefined8 *)*puVar6;
        plVar4 = (longlong *)puVar6[3];
        if (plVar4 != (longlong *)0x0) {
          LOCK();
          plVar2 = plVar4 + 1;
          *(int *)plVar2 = (int)*plVar2 + -1;
          UNLOCK();
          puVar13 = puStack_b0;
          if ((int)*plVar2 == 0) {
            (**(code **)*plVar4)(plVar4);
            LOCK();
            piVar1 = (int *)((longlong)plVar4 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            puVar13 = puStack_b0;
            if (*piVar1 == 0) {
              (**(code **)(*plVar4 + 8))(plVar4);
              puVar13 = puStack_b0;
            }
          }
        }
        __3_YAXPEAX_Z(puVar6);
        puVar6 = puVar10;
        puVar7 = puStack_d0;
      } while (puVar10 != puVar13);
    }
    __3_YAXPEAX_Z(puVar13);
    puVar6 = (undefined8 *)*puVar7;
    *puVar7 = puVar7;
    puVar7[1] = puVar7;
    if (puVar6 != puVar7) {
      do {
        puVar13 = (undefined8 *)*puVar6;
        plVar4 = (longlong *)puVar6[3];
        if (plVar4 != (longlong *)0x0) {
          LOCK();
          plVar2 = plVar4 + 1;
          *(int *)plVar2 = (int)*plVar2 + -1;
          UNLOCK();
          puVar7 = puStack_d0;
          if ((int)*plVar2 == 0) {
            (**(code **)*plVar4)(plVar4);
            LOCK();
            piVar1 = (int *)((longlong)plVar4 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            puVar7 = puStack_d0;
            if (*piVar1 == 0) {
              (**(code **)(*plVar4 + 8))(plVar4);
              puVar7 = puStack_d0;
            }
          }
        }
        __3_YAXPEAX_Z(puVar6);
        puVar6 = puVar13;
      } while (puVar13 != puVar7);
    }
    __3_YAXPEAX_Z(puVar7);
    uVar8 = 0;
  }
  plVar4 = plStack_b8;
  if (plStack_b8 != (longlong *)0x0) {
    LOCK();
    plVar2 = plStack_b8 + 1;
    *(int *)plVar2 = (int)*plVar2 + -1;
    UNLOCK();
    if ((int)*plVar2 == 0) {
      (**(code **)*plStack_b8)(plStack_b8);
      LOCK();
      piVar1 = (int *)((longlong)plVar4 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*plStack_b8 + 8))();
      }
    }
  }
  FUN_18059f090(&puStack_e8);
  __3_YAXPEAX_Z(puStack_e8);
  return uVar8;
}

