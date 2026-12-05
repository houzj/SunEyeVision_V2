
undefined8 FUN_18010e900(longlong param_1,undefined4 param_2)

{
  int *piVar1;
  longlong *plVar2;
  int iVar3;
  char cVar4;
  undefined8 *puVar5;
  longlong *plVar6;
  longlong *plVar7;
  longlong *plVar8;
  longlong lVar9;
  longlong lVar10;
  undefined8 uVar11;
  undefined8 *puVar12;
  undefined8 *puVar13;
  undefined8 *puVar14;
  longlong *plVar15;
  longlong *plVar16;
  undefined4 extraout_XMM0_Da;
  undefined4 uVar17;
  undefined4 extraout_XMM0_Da_00;
  undefined4 local_res10 [2];
  int local_res18 [2];
  int *local_res20;
  void *local_c8;
  longlong *plStack_c0;
  longlong *local_b8;
  longlong local_b0;
  longlong local_a8;
  longlong *local_a0;
  longlong *local_98;
  int *local_90;
  undefined8 *local_88;
  longlong *local_80;
  undefined8 *local_78 [2];
  longlong *local_68;
  undefined8 local_60;
  longlong local_58;
  longlong *local_50;
  
  local_60 = 0xfffffffffffffffe;
  local_res10[0] = param_2;
  local_80 = (longlong *)FUN_18009e380(param_1 + 0x30,local_res10);
  plVar16 = *(longlong **)*local_80;
  if (plVar16 != (longlong *)*local_80) {
    local_98 = (longlong *)(param_1 + 0xc0);
    uVar17 = extraout_XMM0_Da;
    do {
      plVar6 = local_98;
      local_res18[0] = *(int *)((longlong)plVar16 + 0x1c);
      puVar5 = (undefined8 *)*local_98;
      cVar4 = *(char *)((longlong)puVar5[1] + 0x19);
      puVar14 = puVar5;
      puVar13 = (undefined8 *)puVar5[1];
      while (cVar4 == '\0') {
        if (*(int *)(puVar13 + 4) < local_res18[0]) {
          puVar12 = (undefined8 *)puVar13[2];
          puVar13 = puVar14;
        }
        else {
          puVar12 = (undefined8 *)*puVar13;
        }
        puVar14 = puVar13;
        puVar13 = puVar12;
        cVar4 = *(char *)((longlong)puVar12 + 0x19);
      }
      if ((puVar14 == puVar5) || (local_res18[0] < *(int *)(puVar14 + 4))) {
        local_res20 = local_res18;
        lVar9 = FUN_180085750(local_98,local_res18[0],&local_res20);
        uVar17 = FUN_180085790(plVar6,&local_88,puVar14,lVar9 + 0x20,lVar9);
        puVar14 = local_88;
      }
      plVar6 = (longlong *)puVar14[6];
      lVar9 = puVar14[5];
      if (plVar6 != (longlong *)0x0) {
        LOCK();
        *(int *)(plVar6 + 1) = (int)plVar6[1] + 1;
        UNLOCK();
      }
      local_58 = lVar9;
      local_50 = plVar6;
      if (lVar9 == 0) {
LAB_18010ed62:
        if (plVar6 == (longlong *)0x0) {
          return 0;
        }
        LOCK();
        plVar16 = plVar6 + 1;
        *(int *)plVar16 = (int)*plVar16 + -1;
        UNLOCK();
        if ((int)*plVar16 != 0) {
          return 0;
        }
        (**(code **)*plVar6)(plVar6);
        LOCK();
        piVar1 = (int *)((longlong)plVar6 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 != 0) {
          return 0;
        }
        (**(code **)(*plVar6 + 8))(plVar6);
        return 0;
      }
      local_b0 = 0;
      local_b8 = (longlong *)FUN_18001f150(uVar17,0,0);
      puVar5 = *(undefined8 **)(param_1 + 0xd0);
      cVar4 = *(char *)((longlong)puVar5[1] + 0x19);
      puVar14 = puVar5;
      puVar13 = (undefined8 *)puVar5[1];
      while (cVar4 == '\0') {
        if (*(int *)(puVar13 + 4) < local_res18[0]) {
          puVar12 = (undefined8 *)puVar13[2];
          puVar13 = puVar14;
        }
        else {
          puVar12 = (undefined8 *)*puVar13;
        }
        puVar14 = puVar13;
        puVar13 = puVar12;
        cVar4 = *(char *)((longlong)puVar12 + 0x19);
      }
      if ((puVar14 == puVar5) || (local_res18[0] < *(int *)(puVar14 + 4))) {
        local_90 = local_res18;
        lVar10 = FUN_18009f6e0(param_1 + 0xd0,local_res18[0],&local_90);
        FUN_18009f760(param_1 + 0xd0,local_78,puVar14,lVar10 + 0x20,lVar10);
        puVar14 = local_78[0];
      }
      plVar15 = *(longlong **)puVar14[5];
      if (plVar15 != (longlong *)puVar14[5]) {
        do {
          uVar17 = FUN_18010ab20(param_1,&local_a8);
          plVar7 = local_b8;
          if (local_a8 == 0) {
            if (local_a0 != (longlong *)0x0) {
              LOCK();
              plVar7 = local_a0 + 1;
              *(int *)plVar7 = (int)*plVar7 + -1;
              iVar3 = (int)*plVar7;
              UNLOCK();
              plVar7 = local_a0;
joined_r0x00018010eb01:
              local_a0 = plVar7;
              if (iVar3 == 0) {
                (**(code **)*plVar7)(plVar7);
                LOCK();
                piVar1 = (int *)((longlong)plVar7 + 0xc);
                *piVar1 = *piVar1 + -1;
                UNLOCK();
                if (*piVar1 == 0) {
                  (**(code **)(*local_a0 + 8))();
                }
              }
            }
          }
          else {
            lVar10 = FUN_18001f260(uVar17,local_b8,local_b8[1],&local_a8);
            if (local_b0 == 0x7fffffffffffffe) {
              std::_Xlength_error("list<T> too long");
              goto LAB_18010ed62;
            }
            local_b0 = local_b0 + 1;
            plVar7[1] = lVar10;
            **(longlong **)(lVar10 + 8) = lVar10;
            if (local_a0 != (longlong *)0x0) {
              LOCK();
              plVar7 = local_a0 + 1;
              *(int *)plVar7 = (int)*plVar7 + -1;
              iVar3 = (int)*plVar7;
              UNLOCK();
              plVar7 = local_a0;
              goto joined_r0x00018010eb01;
            }
          }
          if (*(char *)((longlong)plVar15 + 0x19) == '\0') {
            plVar7 = (longlong *)plVar15[2];
            if (*(char *)((longlong)plVar7 + 0x19) == '\0') {
              cVar4 = *(char *)(*plVar7 + 0x19);
              plVar15 = plVar7;
              plVar7 = (longlong *)*plVar7;
              while (cVar4 == '\0') {
                cVar4 = *(char *)(*plVar7 + 0x19);
                plVar15 = plVar7;
                plVar7 = (longlong *)*plVar7;
              }
            }
            else {
              cVar4 = *(char *)(plVar15[1] + 0x19);
              plVar8 = (longlong *)plVar15[1];
              plVar7 = plVar15;
              while ((plVar15 = plVar8, cVar4 == '\0' && (plVar7 == (longlong *)plVar15[2]))) {
                cVar4 = *(char *)(plVar15[1] + 0x19);
                plVar8 = (longlong *)plVar15[1];
                plVar7 = plVar15;
              }
            }
          }
        } while (plVar15 != (longlong *)puVar14[5]);
      }
      local_c8 = operator_new(0x38);
      uVar11 = 0;
      if (local_c8 != (void *)0x0) {
        uVar11 = FUN_180020ae0(local_c8,&local_b8);
      }
      local_c8 = (void *)0x0;
      plStack_c0 = (longlong *)0x0;
      FUN_1800eb9b0(&local_c8,uVar11);
      if (plStack_c0 != (longlong *)0x0) {
        LOCK();
        *(int *)(plStack_c0 + 1) = (int)plStack_c0[1] + 1;
        UNLOCK();
        if (plStack_c0 != (longlong *)0x0) {
          LOCK();
          *(int *)(plStack_c0 + 1) = (int)plStack_c0[1] + 1;
          UNLOCK();
        }
      }
      plVar15 = *(longlong **)(lVar9 + 0x160);
      *(longlong **)(lVar9 + 0x160) = plStack_c0;
      *(void **)(lVar9 + 0x158) = local_c8;
      local_68 = plVar15;
      if (plVar15 != (longlong *)0x0) {
        LOCK();
        plVar7 = plVar15 + 1;
        *(int *)plVar7 = (int)*plVar7 + -1;
        UNLOCK();
        if ((int)*plVar7 == 0) {
          (**(code **)*plVar15)(plVar15);
          LOCK();
          piVar1 = (int *)((longlong)plVar15 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*local_68 + 8))();
          }
        }
      }
      plVar15 = plStack_c0;
      if (plStack_c0 != (longlong *)0x0) {
        LOCK();
        plVar7 = plStack_c0 + 1;
        *(int *)plVar7 = (int)*plVar7 + -1;
        UNLOCK();
        if ((int)*plVar7 == 0) {
          (**(code **)*plStack_c0)(plStack_c0);
          LOCK();
          piVar1 = (int *)((longlong)plVar15 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plStack_c0 + 8))();
          }
        }
        plVar7 = plStack_c0;
        LOCK();
        plVar15 = plVar15 + 1;
        *(int *)plVar15 = (int)*plVar15 + -1;
        UNLOCK();
        if ((int)*plVar15 == 0) {
          (**(code **)*plStack_c0)(plStack_c0);
          LOCK();
          piVar1 = (int *)((longlong)plVar7 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plStack_c0 + 8))();
          }
        }
      }
      plVar15 = (longlong *)*local_b8;
      *local_b8 = (longlong)local_b8;
      local_b8[1] = (longlong)local_b8;
      local_b0 = 0;
      if (plVar15 != local_b8) {
        do {
          plVar7 = (longlong *)*plVar15;
          plVar8 = (longlong *)plVar15[3];
          if (plVar8 != (longlong *)0x0) {
            LOCK();
            plVar2 = plVar8 + 1;
            *(int *)plVar2 = (int)*plVar2 + -1;
            UNLOCK();
            if ((int)*plVar2 == 0) {
              (**(code **)*plVar8)(plVar8);
              LOCK();
              piVar1 = (int *)((longlong)plVar8 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plVar8 + 8))(plVar8);
              }
            }
          }
          operator_delete(plVar15);
          plVar15 = plVar7;
        } while (plVar7 != local_b8);
      }
      operator_delete(local_b8);
      uVar17 = extraout_XMM0_Da_00;
      if (plVar6 != (longlong *)0x0) {
        LOCK();
        plVar15 = plVar6 + 1;
        *(int *)plVar15 = (int)*plVar15 + -1;
        UNLOCK();
        if ((int)*plVar15 == 0) {
          uVar17 = (**(code **)*plVar6)(plVar6);
          LOCK();
          piVar1 = (int *)((longlong)plVar6 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            uVar17 = (**(code **)(*plVar6 + 8))(plVar6);
          }
        }
      }
      if (*(char *)((longlong)plVar16 + 0x19) == '\0') {
        plVar6 = (longlong *)plVar16[2];
        if (*(char *)((longlong)plVar6 + 0x19) == '\0') {
          cVar4 = *(char *)(*plVar6 + 0x19);
          plVar16 = plVar6;
          plVar6 = (longlong *)*plVar6;
          while (cVar4 == '\0') {
            cVar4 = *(char *)(*plVar6 + 0x19);
            plVar16 = plVar6;
            plVar6 = (longlong *)*plVar6;
          }
        }
        else {
          cVar4 = *(char *)(plVar16[1] + 0x19);
          plVar15 = (longlong *)plVar16[1];
          plVar6 = plVar16;
          while ((plVar16 = plVar15, cVar4 == '\0' && (plVar6 == (longlong *)plVar16[2]))) {
            cVar4 = *(char *)(plVar16[1] + 0x19);
            plVar15 = (longlong *)plVar16[1];
            plVar6 = plVar16;
          }
        }
      }
    } while (plVar16 != (longlong *)*local_80);
  }
  return 0;
}

