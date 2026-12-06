
undefined8 FUN_1800ea790(longlong param_1,int param_2)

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
  int local_res18 [2];
  longlong *local_res20;
  undefined8 *local_f8;
  undefined8 local_f0;
  undefined8 *local_e8;
  longlong *local_e0;
  longlong *local_d8;
  undefined8 *local_d0;
  longlong local_c8;
  undefined8 *local_c0;
  undefined8 *local_b8;
  undefined8 *local_b0;
  int *local_a8;
  undefined8 *local_a0;
  undefined8 *local_98;
  undefined8 *local_90;
  undefined8 *local_88;
  undefined8 local_80;
  longlong local_78;
  longlong *local_70;
  undefined1 local_68 [8];
  longlong local_60;
  longlong *local_58;
  
  local_80 = 0xfffffffffffffffe;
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
    local_a0 = puVar4;
    ppuVar8 = &local_a0;
  }
  else {
    local_98 = puVar5;
    ppuVar8 = &local_98;
  }
  local_b8 = *ppuVar8;
  if (local_b8 == puVar4) {
    uVar7 = 0xe0000316;
  }
  else {
    puVar4 = (undefined8 *)local_b8[5];
    for (puVar5 = (undefined8 *)*puVar4; puVar5 != puVar4; puVar5 = (undefined8 *)*puVar5) {
      local_d8 = (longlong *)puVar5[3];
      local_78 = puVar5[2];
      local_c8 = local_78;
      if (local_d8 != (longlong *)0x0) {
        LOCK();
        *(int *)(local_d8 + 1) = (int)local_d8[1] + 1;
        UNLOCK();
      }
      plVar6 = *(longlong **)(local_78 + 0x118);
      plVar14 = (longlong *)*plVar6;
      local_70 = local_d8;
      if (plVar14 != plVar6) {
        plVar15 = (longlong *)(param_1 + 0x18);
        local_res20 = plVar15;
        do {
          plVar13 = (longlong *)plVar14[3];
          local_60 = plVar14[2];
          if (plVar13 != (longlong *)0x0) {
            LOCK();
            *(int *)(plVar13 + 1) = (int)plVar13[1] + 1;
            UNLOCK();
          }
          local_res18[0] = *(int *)(local_60 + 0x2c);
          puVar16 = *(undefined8 **)(param_1 + 8);
          cVar3 = *(char *)((longlong)puVar16[1] + 0x19);
          puVar12 = puVar16;
          puVar17 = (undefined8 *)puVar16[1];
          while (cVar3 == '\0') {
            if (*(int *)(puVar17 + 4) < local_res18[0]) {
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
          if ((puVar12 == puVar16) || (local_res18[0] < *(int *)(puVar12 + 4))) {
            local_d0 = puVar16;
            ppuVar8 = &local_d0;
          }
          else {
            local_88 = puVar12;
            ppuVar8 = &local_88;
          }
          local_e0 = plVar13;
          local_58 = plVar13;
          if (*ppuVar8 != puVar16) {
            FUN_1800eb4f0((longlong *)(param_1 + 8),local_res18);
          }
          puVar16 = (undefined8 *)*plVar15;
          cVar3 = *(char *)((longlong)puVar16[1] + 0x19);
          puVar12 = puVar16;
          puVar17 = (undefined8 *)puVar16[1];
          while (cVar3 == '\0') {
            if (*(int *)(puVar17 + 4) < local_res18[0]) {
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
          if ((puVar12 == puVar16) || (local_res18[0] < *(int *)(puVar12 + 4))) {
            local_c0 = puVar16;
            ppuVar8 = &local_c0;
          }
          else {
            local_90 = puVar12;
            ppuVar8 = &local_90;
          }
          if (*ppuVar8 != puVar16) {
            cVar3 = *(char *)((longlong)puVar16[1] + 0x19);
            puVar12 = puVar16;
            puVar11 = (undefined8 *)puVar16[1];
            while (cVar3 == '\0') {
              if (*(int *)(puVar11 + 4) < local_res18[0]) {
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
            if ((puVar12 == puVar16) || (local_res18[0] < *(int *)(puVar12 + 4))) {
              local_a8 = local_res18;
              lVar9 = FUN_1800eba20(plVar15,puVar17,&local_a8);
              FUN_1800ebaa0(plVar15,&local_b0,puVar12,lVar9 + 0x20,lVar9);
              puVar12 = local_b0;
            }
            FUN_18001ed80(&local_f8,puVar12 + 5);
            puVar12 = local_f8;
            for (puVar16 = (undefined8 *)*local_f8; puVar16 != puVar12;
                puVar16 = (undefined8 *)*puVar16) {
              if ((DAT_1802b3980 & 1) == 0) {
                DAT_1802b3980 = DAT_1802b3980 | 1;
                FUN_18015adb0();
                atexit(FUN_180202e30);
              }
              FUN_18015b520(&DAT_1802b3990);
            }
            FUN_1800eb4f0(local_res20,local_res18);
            puVar16 = (undefined8 *)*local_f8;
            *local_f8 = local_f8;
            local_f8[1] = local_f8;
            local_f0 = 0;
            if (puVar16 != local_f8) {
              do {
                local_e8 = (undefined8 *)*puVar16;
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
                puVar16 = local_e8;
              } while (local_e8 != local_f8);
            }
            operator_delete(local_f8);
            plVar13 = local_e0;
            plVar15 = local_res20;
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
      plVar6 = local_d8;
      FUN_1800b4b30(param_1 + 0x68,local_c8 + 0x198);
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
    FUN_180090f60(param_1 + 0x28,local_68,local_b8);
    uVar7 = FUN_1800eb370(param_1,param_2);
  }
  return uVar7;
}

