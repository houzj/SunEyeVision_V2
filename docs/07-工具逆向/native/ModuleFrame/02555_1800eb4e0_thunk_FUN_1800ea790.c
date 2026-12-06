
undefined8 thunk_FUN_1800ea790(longlong param_1,int param_2)

{
  int *piVar1;
  longlong *plVar2;
  char cVar3;
  undefined8 *puVar4;
  undefined8 *puVar5;
  longlong *plVar6;
  undefined8 uVar7;
  undefined8 **ppuVar8;
  longlong lVar9;
  undefined8 *puVar10;
  undefined8 *puVar11;
  undefined8 *puVar12;
  longlong *plVar13;
  longlong *plVar14;
  longlong *plVar15;
  undefined8 *puVar16;
  undefined8 *puVar17;
  int aiStackX_18 [2];
  longlong *plStackX_20;
  undefined8 *puStack_f8;
  undefined8 uStack_f0;
  undefined8 *puStack_e8;
  longlong *plStack_e0;
  longlong *plStack_d8;
  undefined8 *puStack_d0;
  longlong lStack_c8;
  undefined8 *puStack_c0;
  undefined8 *puStack_b8;
  undefined8 *puStack_b0;
  int *piStack_a8;
  undefined8 *puStack_a0;
  undefined8 *puStack_98;
  undefined8 *puStack_90;
  undefined8 *puStack_88;
  undefined8 uStack_80;
  longlong lStack_78;
  longlong *plStack_70;
  undefined1 auStack_68 [8];
  longlong lStack_60;
  longlong *plStack_58;
  
  uStack_80 = 0xfffffffffffffffe;
  puVar4 = *(undefined8 **)(param_1 + 0x28);
  cVar3 = *(char *)((longlong)puVar4[1] + 0x19);
  puVar5 = puVar4;
  puVar16 = (undefined8 *)puVar4[1];
  while (cVar3 == '\0') {
    if (*(int *)(puVar16 + 4) < param_2) {
      puVar12 = (undefined8 *)puVar16[2];
      puVar16 = puVar5;
    }
    else {
      puVar12 = (undefined8 *)*puVar16;
    }
    puVar5 = puVar16;
    puVar16 = puVar12;
    cVar3 = *(char *)((longlong)puVar12 + 0x19);
  }
  if ((puVar5 == puVar4) || (param_2 < *(int *)(puVar5 + 4))) {
    puStack_a0 = puVar4;
    ppuVar8 = &puStack_a0;
  }
  else {
    puStack_98 = puVar5;
    ppuVar8 = &puStack_98;
  }
  puStack_b8 = *ppuVar8;
  if (puStack_b8 == puVar4) {
    uVar7 = 0xe0000316;
  }
  else {
    puVar4 = (undefined8 *)puStack_b8[5];
    for (puVar5 = (undefined8 *)*puVar4; puVar5 != puVar4; puVar5 = (undefined8 *)*puVar5) {
      plStack_d8 = (longlong *)puVar5[3];
      lStack_78 = puVar5[2];
      lStack_c8 = lStack_78;
      if (plStack_d8 != (longlong *)0x0) {
        LOCK();
        *(int *)(plStack_d8 + 1) = (int)plStack_d8[1] + 1;
        UNLOCK();
      }
      plVar6 = *(longlong **)(lStack_78 + 0x118);
      plVar14 = (longlong *)*plVar6;
      plStack_70 = plStack_d8;
      if (plVar14 != plVar6) {
        plVar15 = (longlong *)(param_1 + 0x18);
        plStackX_20 = plVar15;
        do {
          plVar13 = (longlong *)plVar14[3];
          lStack_60 = plVar14[2];
          if (plVar13 != (longlong *)0x0) {
            LOCK();
            *(int *)(plVar13 + 1) = (int)plVar13[1] + 1;
            UNLOCK();
          }
          aiStackX_18[0] = *(int *)(lStack_60 + 0x2c);
          puVar16 = *(undefined8 **)(param_1 + 8);
          cVar3 = *(char *)((longlong)puVar16[1] + 0x19);
          puVar12 = puVar16;
          puVar17 = (undefined8 *)puVar16[1];
          while (cVar3 == '\0') {
            if (*(int *)(puVar17 + 4) < aiStackX_18[0]) {
              puVar11 = (undefined8 *)puVar17[2];
              puVar17 = puVar12;
            }
            else {
              puVar11 = (undefined8 *)*puVar17;
            }
            puVar12 = puVar17;
            puVar17 = puVar11;
            cVar3 = *(char *)((longlong)puVar11 + 0x19);
          }
          if ((puVar12 == puVar16) || (aiStackX_18[0] < *(int *)(puVar12 + 4))) {
            puStack_d0 = puVar16;
            ppuVar8 = &puStack_d0;
          }
          else {
            puStack_88 = puVar12;
            ppuVar8 = &puStack_88;
          }
          plStack_e0 = plVar13;
          plStack_58 = plVar13;
          if (*ppuVar8 != puVar16) {
            FUN_1800eb4f0((longlong *)(param_1 + 8),aiStackX_18);
          }
          puVar16 = (undefined8 *)*plVar15;
          cVar3 = *(char *)((longlong)puVar16[1] + 0x19);
          puVar12 = puVar16;
          puVar17 = (undefined8 *)puVar16[1];
          while (cVar3 == '\0') {
            if (*(int *)(puVar17 + 4) < aiStackX_18[0]) {
              puVar11 = (undefined8 *)puVar17[2];
              puVar17 = puVar12;
            }
            else {
              puVar11 = (undefined8 *)*puVar17;
            }
            puVar12 = puVar17;
            puVar17 = puVar11;
            cVar3 = *(char *)((longlong)puVar11 + 0x19);
          }
          if ((puVar12 == puVar16) || (aiStackX_18[0] < *(int *)(puVar12 + 4))) {
            puStack_c0 = puVar16;
            ppuVar8 = &puStack_c0;
          }
          else {
            puStack_90 = puVar12;
            ppuVar8 = &puStack_90;
          }
          if (*ppuVar8 != puVar16) {
            cVar3 = *(char *)((longlong)puVar16[1] + 0x19);
            puVar12 = puVar16;
            puVar11 = (undefined8 *)puVar16[1];
            while (cVar3 == '\0') {
              if (*(int *)(puVar11 + 4) < aiStackX_18[0]) {
                puVar10 = (undefined8 *)puVar11[2];
                puVar11 = puVar12;
              }
              else {
                puVar10 = (undefined8 *)*puVar11;
              }
              puVar12 = puVar11;
              puVar11 = puVar10;
              cVar3 = *(char *)((longlong)puVar10 + 0x19);
            }
            if ((puVar12 == puVar16) || (aiStackX_18[0] < *(int *)(puVar12 + 4))) {
              piStack_a8 = aiStackX_18;
              lVar9 = FUN_1800eba20(plVar15,puVar17,&piStack_a8);
              FUN_1800ebaa0(plVar15,&puStack_b0,puVar12,lVar9 + 0x20,lVar9);
              puVar12 = puStack_b0;
            }
            FUN_18001ed80(&puStack_f8,puVar12 + 5);
            puVar12 = puStack_f8;
            for (puVar16 = (undefined8 *)*puStack_f8; puVar16 != puVar12;
                puVar16 = (undefined8 *)*puVar16) {
              if ((DAT_1802b3980 & 1) == 0) {
                DAT_1802b3980 = DAT_1802b3980 | 1;
                FUN_18015adb0();
                atexit(FUN_180202e30);
              }
              FUN_18015b520(&DAT_1802b3990);
            }
            FUN_1800eb4f0(plStackX_20,aiStackX_18);
            puVar16 = (undefined8 *)*puStack_f8;
            *puStack_f8 = puStack_f8;
            puStack_f8[1] = puStack_f8;
            uStack_f0 = 0;
            if (puVar16 != puStack_f8) {
              do {
                puStack_e8 = (undefined8 *)*puVar16;
                plVar15 = (longlong *)puVar16[3];
                if (plVar15 != (longlong *)0x0) {
                  LOCK();
                  plVar13 = plVar15 + 1;
                  *(int *)plVar13 = (int)*plVar13 + -1;
                  UNLOCK();
                  if ((int)*plVar13 == 0) {
                    (**(code **)*plVar15)(plVar15);
                    LOCK();
                    piVar1 = (int *)((longlong)plVar15 + 0xc);
                    *piVar1 = *piVar1 + -1;
                    UNLOCK();
                    if (*piVar1 == 0) {
                      (**(code **)(*plVar15 + 8))(plVar15);
                    }
                  }
                }
                operator_delete(puVar16);
                puVar16 = puStack_e8;
              } while (puStack_e8 != puStack_f8);
            }
            operator_delete(puStack_f8);
            plVar13 = plStack_e0;
            plVar15 = plStackX_20;
          }
          if (plVar13 != (longlong *)0x0) {
            LOCK();
            plVar2 = plVar13 + 1;
            *(int *)plVar2 = (int)*plVar2 + -1;
            UNLOCK();
            if ((int)*plVar2 == 0) {
              (**(code **)*plVar13)(plVar13);
              LOCK();
              piVar1 = (int *)((longlong)plVar13 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plVar13 + 8))(plVar13);
              }
            }
          }
          plVar14 = (longlong *)*plVar14;
        } while (plVar14 != plVar6);
      }
      plVar6 = plStack_d8;
      FUN_1800b4b30(param_1 + 0x68,lStack_c8 + 0x198);
      if ((DAT_1802b3980 & 1) == 0) {
        DAT_1802b3980 = DAT_1802b3980 | 1;
        FUN_18015adb0();
        atexit(FUN_180202e30);
      }
      FUN_18015b2b0(&DAT_1802b3990);
      if (plVar6 != (longlong *)0x0) {
        LOCK();
        plVar14 = plVar6 + 1;
        *(int *)plVar14 = (int)*plVar14 + -1;
        UNLOCK();
        if ((int)*plVar14 == 0) {
          (**(code **)*plVar6)(plVar6);
          LOCK();
          piVar1 = (int *)((longlong)plVar6 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar6 + 8))(plVar6);
          }
        }
      }
    }
    FUN_180090f60(param_1 + 0x28,auStack_68,puStack_b8);
    uVar7 = FUN_1800eb370(param_1,param_2);
  }
  return uVar7;
}

