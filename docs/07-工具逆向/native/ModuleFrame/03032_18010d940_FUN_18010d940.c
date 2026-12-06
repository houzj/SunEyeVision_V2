
/* WARNING: Removing unreachable block (ram,0x00018010deac) */
/* WARNING: Removing unreachable block (ram,0x00018010deb3) */
/* WARNING: Removing unreachable block (ram,0x00018010dec2) */

undefined8 FUN_18010d940(int *param_1,int param_2)

{
  int *piVar1;
  char cVar2;
  undefined8 *puVar3;
  int iVar4;
  longlong *plVar5;
  undefined8 **ppuVar6;
  longlong lVar7;
  undefined8 *puVar8;
  longlong *plVar9;
  undefined8 *puVar10;
  undefined8 *puVar11;
  longlong *plVar12;
  longlong *plVar13;
  longlong *plVar14;
  int *piVar15;
  undefined8 *puVar16;
  undefined8 uVar17;
  int *local_res8;
  int local_res10 [2];
  undefined1 local_res18;
  int local_res20 [2];
  longlong *local_118;
  undefined8 local_110;
  longlong local_108;
  longlong *local_100;
  longlong local_f8;
  longlong *local_f0;
  longlong *local_e8;
  longlong local_e0;
  longlong *plStack_d8;
  undefined8 *local_d0;
  int *local_c8;
  undefined8 *local_c0;
  undefined8 *local_b8;
  int *local_b0;
  undefined8 *local_a8;
  int *local_a0;
  int *local_98;
  undefined8 *local_90;
  undefined8 *local_88;
  int *local_80;
  undefined8 local_78;
  undefined1 local_70 [16];
  undefined1 local_60 [32];
  
  local_78 = 0xfffffffffffffffe;
  piVar15 = param_1 + 0x46;
  local_res8 = param_1;
  local_res10[0] = param_2;
  local_b0 = piVar15;
  iVar4 = _Mtx_lock(piVar15);
  if (iVar4 != 0) {
    std::_Throw_C_error(iVar4);
  }
  plVar14 = (longlong *)(param_1 + 4);
  local_e8 = plVar14;
  plVar5 = (longlong *)FUN_18009e380(plVar14,local_res10);
  piVar1 = local_res8;
  plVar12 = *(longlong **)*plVar5;
  if (plVar12 != (longlong *)*plVar5) {
    do {
      local_res20[0] = *(int *)((longlong)plVar12 + 0x1c);
      puVar3 = *(undefined8 **)(piVar1 + 0x18);
      cVar2 = *(char *)((longlong)puVar3[1] + 0x19);
      puVar16 = puVar3;
      puVar10 = (undefined8 *)puVar3[1];
      while (cVar2 == '\0') {
        if (*(int *)(puVar10 + 4) < local_res20[0]) {
          puVar11 = (undefined8 *)puVar10[2];
          puVar10 = puVar16;
        }
        else {
          puVar11 = (undefined8 *)*puVar10;
        }
        puVar16 = puVar10;
        puVar10 = puVar11;
        cVar2 = *(char *)((longlong)puVar11 + 0x19);
      }
      if ((puVar16 == puVar3) || (local_res20[0] < *(int *)(puVar16 + 4))) {
        local_b8 = puVar3;
        ppuVar6 = &local_b8;
      }
      else {
        local_a8 = puVar16;
        ppuVar6 = &local_a8;
      }
      if (*ppuVar6 != puVar3) {
        cVar2 = *(char *)((longlong)puVar3[1] + 0x19);
        puVar16 = puVar3;
        puVar11 = (undefined8 *)puVar3[1];
        while (cVar2 == '\0') {
          if (*(int *)(puVar11 + 4) < local_res20[0]) {
            puVar8 = (undefined8 *)puVar11[2];
            puVar11 = puVar16;
          }
          else {
            puVar8 = (undefined8 *)*puVar11;
          }
          puVar16 = puVar11;
          puVar11 = puVar8;
          cVar2 = *(char *)((longlong)puVar8 + 0x19);
        }
        if ((puVar16 == puVar3) || (local_res20[0] < *(int *)(puVar16 + 4))) {
          local_a0 = local_res20;
          lVar7 = FUN_18009f6e0(piVar1 + 0x18,puVar10,&local_a0);
          FUN_18009f760(piVar1 + 0x18,&local_90,puVar16,lVar7 + 0x20,lVar7);
          puVar16 = local_90;
        }
        puVar3 = *(undefined8 **)(piVar1 + 0x14);
        cVar2 = *(char *)((longlong)puVar3[1] + 0x19);
        puVar10 = puVar3;
        puVar11 = (undefined8 *)puVar3[1];
        while (cVar2 == '\0') {
          if (*(int *)(puVar11 + 4) < local_res20[0]) {
            puVar8 = (undefined8 *)puVar11[2];
            puVar11 = puVar10;
          }
          else {
            puVar8 = (undefined8 *)*puVar11;
          }
          puVar10 = puVar11;
          puVar11 = puVar8;
          cVar2 = *(char *)((longlong)puVar8 + 0x19);
        }
        if ((puVar10 == puVar3) || (local_res20[0] < *(int *)(puVar10 + 4))) {
          local_80 = local_res20;
          lVar7 = FUN_18009f6e0(piVar1 + 0x14);
          FUN_18009f760(piVar1 + 0x14,&local_88,puVar10,lVar7 + 0x20,lVar7);
          puVar10 = local_88;
        }
        puVar10 = puVar10 + 5;
        if (puVar10 != puVar16 + 5) {
          FUN_180070280(puVar10);
          local_res18 = 0;
          FUN_180077c20(puVar10,puVar16 + 5,0);
        }
      }
      if (*(char *)((longlong)plVar12 + 0x19) == '\0') {
        plVar14 = (longlong *)plVar12[2];
        if (*(char *)((longlong)plVar14 + 0x19) == '\0') {
          cVar2 = *(char *)(*plVar14 + 0x19);
          plVar12 = plVar14;
          plVar14 = (longlong *)*plVar14;
          while (cVar2 == '\0') {
            cVar2 = *(char *)(*plVar14 + 0x19);
            plVar12 = plVar14;
            plVar14 = (longlong *)*plVar14;
          }
        }
        else {
          cVar2 = *(char *)(plVar12[1] + 0x19);
          plVar13 = (longlong *)plVar12[1];
          plVar14 = plVar12;
          while ((plVar12 = plVar13, cVar2 == '\0' && (plVar14 == (longlong *)plVar12[2]))) {
            cVar2 = *(char *)(plVar12[1] + 0x19);
            plVar13 = (longlong *)plVar12[1];
            plVar14 = plVar12;
          }
        }
      }
      piVar15 = local_b0;
      plVar14 = local_e8;
    } while (plVar12 != (longlong *)*plVar5);
  }
  iVar4 = _Mtx_unlock(piVar15);
  if (iVar4 != 0) {
    std::_Throw_C_error(iVar4);
  }
  piVar15 = local_res8;
  if (DAT_1802a66bc < 6) {
    FUN_180116330(local_res8,local_res10[0]);
  }
  uVar17 = 0;
  plVar12 = (longlong *)*plVar14;
  cVar2 = *(char *)(plVar12[1] + 0x19);
  plVar5 = plVar12;
  plVar13 = (longlong *)plVar12[1];
  while (cVar2 == '\0') {
    if ((int)plVar13[4] < local_res10[0]) {
      plVar9 = (longlong *)plVar13[2];
      plVar13 = plVar5;
    }
    else {
      plVar9 = (longlong *)*plVar13;
    }
    plVar5 = plVar13;
    plVar13 = plVar9;
    cVar2 = *(char *)((longlong)plVar9 + 0x19);
  }
  if ((plVar5 == plVar12) || (local_res10[0] < (int)plVar5[4])) {
    local_res8 = local_res10;
    lVar7 = FUN_18009f6e0(plVar14,local_res10[0],&local_res8);
    FUN_18009f760(plVar14,&local_e8,plVar5,lVar7 + 0x20,lVar7);
    plVar5 = local_e8;
  }
  puVar3 = *(undefined8 **)(piVar15 + 0xc);
  cVar2 = *(char *)((longlong)puVar3[1] + 0x19);
  puVar16 = puVar3;
  puVar10 = (undefined8 *)puVar3[1];
  while (cVar2 == '\0') {
    if (*(int *)(puVar10 + 4) < local_res10[0]) {
      puVar11 = (undefined8 *)puVar10[2];
      puVar10 = puVar16;
    }
    else {
      puVar11 = (undefined8 *)*puVar10;
    }
    puVar16 = puVar10;
    puVar10 = puVar11;
    cVar2 = *(char *)((longlong)puVar11 + 0x19);
  }
  if ((puVar16 == puVar3) || (local_res10[0] < *(int *)(puVar16 + 4))) {
    local_98 = local_res10;
    lVar7 = FUN_18009f6e0(piVar15 + 0xc,local_res10[0],&local_98);
    FUN_18009f760(piVar15 + 0xc,&local_d0,puVar16,lVar7 + 0x20,lVar7);
    puVar16 = local_d0;
  }
  local_118 = (longlong *)0x0;
  local_110 = 0;
  local_118 = (longlong *)FUN_180079120(&local_118);
  puVar3 = (undefined8 *)plVar5[5];
  puVar10 = (undefined8 *)*puVar3;
  while (puVar10 != puVar3) {
    lVar7 = FUN_180073700(&local_118,(longlong)puVar10 + 0x1c);
    FUN_180073730(&local_118,local_70,0,lVar7 + 0x1c,lVar7);
    if (*(char *)((longlong)puVar10 + 0x19) == '\0') {
      puVar11 = (undefined8 *)puVar10[2];
      if (*(char *)((longlong)puVar11 + 0x19) == '\0') {
        cVar2 = *(char *)((longlong)*puVar11 + 0x19);
        puVar10 = puVar11;
        puVar11 = (undefined8 *)*puVar11;
        while (cVar2 == '\0') {
          cVar2 = *(char *)((longlong)*puVar11 + 0x19);
          puVar10 = puVar11;
          puVar11 = (undefined8 *)*puVar11;
        }
      }
      else {
        cVar2 = *(char *)((longlong)puVar10[1] + 0x19);
        puVar8 = (undefined8 *)puVar10[1];
        puVar11 = puVar10;
        while ((puVar10 = puVar8, cVar2 == '\0' && (puVar11 == (undefined8 *)puVar10[2]))) {
          cVar2 = *(char *)((longlong)puVar10[1] + 0x19);
          puVar8 = (undefined8 *)puVar10[1];
          puVar11 = puVar10;
        }
      }
    }
  }
  puVar3 = (undefined8 *)puVar16[5];
  puVar16 = (undefined8 *)*puVar3;
  while (puVar16 != puVar3) {
    lVar7 = FUN_180073700(&local_118,(longlong)puVar16 + 0x1c);
    FUN_180073730(&local_118,local_60,0,lVar7 + 0x1c,lVar7);
    if (*(char *)((longlong)puVar16 + 0x19) == '\0') {
      puVar10 = (undefined8 *)puVar16[2];
      if (*(char *)((longlong)puVar10 + 0x19) == '\0') {
        cVar2 = *(char *)((longlong)*puVar10 + 0x19);
        puVar16 = puVar10;
        puVar10 = (undefined8 *)*puVar10;
        while (cVar2 == '\0') {
          cVar2 = *(char *)((longlong)*puVar10 + 0x19);
          puVar16 = puVar10;
          puVar10 = (undefined8 *)*puVar10;
        }
      }
      else {
        cVar2 = *(char *)((longlong)puVar16[1] + 0x19);
        puVar11 = (undefined8 *)puVar16[1];
        puVar10 = puVar16;
        while ((puVar16 = puVar11, cVar2 == '\0' && (puVar10 == (undefined8 *)puVar16[2]))) {
          cVar2 = *(char *)((longlong)puVar16[1] + 0x19);
          puVar11 = (undefined8 *)puVar16[1];
          puVar10 = puVar16;
        }
      }
    }
  }
  plVar12 = (longlong *)*local_118;
  if (plVar12 != local_118) {
    do {
      piVar1 = (int *)((longlong)plVar12 + 0x1c);
      FUN_18010ab20(piVar15,&local_f8,*piVar1);
      plVar14 = local_f0;
      if (local_f8 == 0) {
        uVar17 = 0xe0000018;
        if (local_f0 != (longlong *)0x0) {
          LOCK();
          plVar12 = local_f0 + 1;
          *(int *)plVar12 = (int)*plVar12 + -1;
          UNLOCK();
          if ((int)*plVar12 == 0) {
            (**(code **)*local_f0)(local_f0);
            LOCK();
            piVar15 = (int *)((longlong)plVar14 + 0xc);
            *piVar15 = *piVar15 + -1;
            UNLOCK();
            if (*piVar15 == 0) {
              (**(code **)(*local_f0 + 8))();
            }
          }
        }
        break;
      }
      puVar3 = *(undefined8 **)(piVar15 + 0x14);
      puVar16 = puVar3;
      if (*(char *)((longlong)puVar3[1] + 0x19) == '\0') {
        puVar10 = (undefined8 *)puVar3[1];
        do {
          if (*(int *)(puVar10 + 4) < *piVar1) {
            puVar11 = (undefined8 *)puVar10[2];
          }
          else {
            puVar11 = (undefined8 *)*puVar10;
            puVar16 = puVar10;
          }
          puVar10 = puVar11;
        } while (*(char *)((longlong)puVar11 + 0x19) == '\0');
      }
      if ((puVar16 == puVar3) || (*piVar1 < *(int *)(puVar16 + 4))) {
        local_c8 = piVar1;
        lVar7 = FUN_18009f6e0(piVar15 + 0x14);
        FUN_18009f760(piVar15 + 0x14,&local_c0,puVar16,lVar7 + 0x20,lVar7);
        puVar16 = local_c0;
      }
      plVar14 = *(longlong **)puVar16[5];
      if (plVar14 != (longlong *)puVar16[5]) {
        do {
          FUN_18010ab20(piVar15,&local_108,*(undefined4 *)((longlong)plVar14 + 0x1c));
          plVar5 = local_100;
          if (local_108 != 0) {
            if (local_100 != (longlong *)0x0) {
              LOCK();
              *(int *)(local_100 + 1) = (int)local_100[1] + 1;
              UNLOCK();
            }
            plStack_d8 = local_100;
            local_e0 = local_108;
            FUN_18001dfd0(local_f8,&local_e0);
          }
          plVar13 = local_100;
          if (plVar5 != (longlong *)0x0) {
            LOCK();
            plVar5 = plVar5 + 1;
            *(int *)plVar5 = (int)*plVar5 + -1;
            UNLOCK();
            if ((int)*plVar5 == 0) {
              (**(code **)*local_100)(local_100);
              LOCK();
              piVar1 = (int *)((longlong)plVar13 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*local_100 + 8))();
              }
            }
          }
          if (*(char *)((longlong)plVar14 + 0x19) == '\0') {
            plVar5 = (longlong *)plVar14[2];
            if (*(char *)((longlong)plVar5 + 0x19) == '\0') {
              cVar2 = *(char *)(*plVar5 + 0x19);
              plVar14 = plVar5;
              plVar5 = (longlong *)*plVar5;
              while (cVar2 == '\0') {
                cVar2 = *(char *)(*plVar5 + 0x19);
                plVar14 = plVar5;
                plVar5 = (longlong *)*plVar5;
              }
            }
            else {
              cVar2 = *(char *)(plVar14[1] + 0x19);
              plVar13 = (longlong *)plVar14[1];
              plVar5 = plVar14;
              while ((plVar14 = plVar13, cVar2 == '\0' && (plVar5 == (longlong *)plVar14[2]))) {
                cVar2 = *(char *)(plVar14[1] + 0x19);
                plVar13 = (longlong *)plVar14[1];
                plVar5 = plVar14;
              }
            }
          }
        } while (plVar14 != (longlong *)puVar16[5]);
      }
      plVar14 = local_f0;
      if (local_f0 != (longlong *)0x0) {
        LOCK();
        plVar5 = local_f0 + 1;
        *(int *)plVar5 = (int)*plVar5 + -1;
        UNLOCK();
        if ((int)*plVar5 == 0) {
          (**(code **)*local_f0)(local_f0);
          LOCK();
          piVar1 = (int *)((longlong)plVar14 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*local_f0 + 8))();
          }
        }
      }
      if (*(char *)((longlong)plVar12 + 0x19) == '\0') {
        plVar14 = (longlong *)plVar12[2];
        if (*(char *)((longlong)plVar14 + 0x19) == '\0') {
          cVar2 = *(char *)(*plVar14 + 0x19);
          plVar12 = plVar14;
          plVar14 = (longlong *)*plVar14;
          while (cVar2 == '\0') {
            cVar2 = *(char *)(*plVar14 + 0x19);
            plVar12 = plVar14;
            plVar14 = (longlong *)*plVar14;
          }
        }
        else {
          cVar2 = *(char *)(plVar12[1] + 0x19);
          plVar5 = (longlong *)plVar12[1];
          plVar14 = plVar12;
          while ((plVar12 = plVar5, cVar2 == '\0' && (plVar14 == (longlong *)plVar12[2]))) {
            cVar2 = *(char *)(plVar12[1] + 0x19);
            plVar5 = (longlong *)plVar12[1];
            plVar14 = plVar12;
          }
        }
      }
    } while (plVar12 != local_118);
  }
  cVar2 = *(char *)(local_118[1] + 0x19);
  plVar12 = (longlong *)local_118[1];
  while (cVar2 == '\0') {
    FUN_18003c700(&local_118,plVar12[2]);
    plVar14 = (longlong *)*plVar12;
    operator_delete(plVar12);
    plVar12 = plVar14;
    cVar2 = *(char *)((longlong)plVar14 + 0x19);
  }
  local_118[1] = (longlong)local_118;
  *local_118 = (longlong)local_118;
  local_118[2] = (longlong)local_118;
  local_110 = 0;
  operator_delete(local_118);
  return uVar17;
}

