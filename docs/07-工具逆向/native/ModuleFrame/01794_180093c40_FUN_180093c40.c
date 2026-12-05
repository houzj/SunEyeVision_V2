
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x0001800940e9) */
/* WARNING: Removing unreachable block (ram,0x0001800940f0) */
/* WARNING: Removing unreachable block (ram,0x0001800940f9) */
/* WARNING: Removing unreachable block (ram,0x00018009411e) */
/* WARNING: Removing unreachable block (ram,0x000180094128) */
/* WARNING: Removing unreachable block (ram,0x00018009412e) */
/* WARNING: Removing unreachable block (ram,0x00018009413b) */
/* WARNING: Removing unreachable block (ram,0x000180094103) */
/* WARNING: Removing unreachable block (ram,0x000180094110) */
/* WARNING: Removing unreachable block (ram,0x00018009411c) */
/* WARNING: Removing unreachable block (ram,0x00018009413e) */
/* WARNING: Removing unreachable block (ram,0x0001800941c3) */
/* WARNING: Removing unreachable block (ram,0x0001800941c8) */
/* WARNING: Removing unreachable block (ram,0x0001800941d0) */
/* WARNING: Removing unreachable block (ram,0x0001800941d9) */
/* WARNING: Removing unreachable block (ram,0x0001800941fe) */
/* WARNING: Removing unreachable block (ram,0x000180094208) */
/* WARNING: Removing unreachable block (ram,0x00018009420e) */
/* WARNING: Removing unreachable block (ram,0x00018009421b) */
/* WARNING: Removing unreachable block (ram,0x0001800941e3) */
/* WARNING: Removing unreachable block (ram,0x0001800941f0) */
/* WARNING: Removing unreachable block (ram,0x0001800941fc) */
/* WARNING: Removing unreachable block (ram,0x00018009421e) */

void FUN_180093c40(longlong param_1,undefined4 param_2)

{
  int *piVar1;
  int iVar2;
  longlong *plVar3;
  longlong *plVar4;
  longlong *plVar5;
  undefined4 uVar6;
  longlong lVar7;
  longlong *plVar8;
  char cVar9;
  longlong *plVar10;
  undefined8 uVar11;
  undefined8 *puVar12;
  undefined8 *puVar13;
  undefined8 *puVar14;
  undefined8 *puVar15;
  undefined8 *puVar16;
  undefined1 auStack_128 [32];
  longlong *local_108;
  undefined1 local_100;
  int local_f8 [2];
  undefined8 *local_f0;
  undefined8 local_e8;
  undefined4 local_e0;
  longlong *local_d8;
  undefined8 local_d0;
  undefined4 local_c8;
  int local_c4;
  longlong local_c0;
  longlong *plStack_b8;
  undefined8 *local_b0;
  undefined8 *local_a8;
  int *local_a0;
  int *local_98;
  longlong *local_88;
  undefined8 local_70;
  undefined8 local_68 [2];
  undefined8 local_58;
  ulonglong local_50;
  ulonglong local_48;
  
  local_70 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_128;
  if (DAT_1802b229e == '\0') {
    local_c8 = param_2;
    if ((DAT_1802b3ec0 & 1) == 0) {
      DAT_1802b3ec0 = DAT_1802b3ec0 | 1;
      FUN_18009b460();
      atexit((_func_5014 *)&LAB_1802031f0);
    }
    plVar10 = (longlong *)FUN_18009e0b0(&DAT_1802b3ed0,param_2);
    if (plVar10[1] != 0) {
      local_f8[0] = -1;
      local_50 = 0xf;
      local_58 = 0;
      local_68[0]._0_1_ = 0;
      FUN_180006300(local_68,&DAT_18021cf35,0);
      local_e0 = 0;
      local_c0 = 0;
      plStack_b8 = (longlong *)0x0;
      if (*(char *)(param_1 + 0x10) == '\0') {
        puVar12 = (undefined8 *)*plVar10;
        for (puVar16 = (undefined8 *)*puVar12; puVar16 != puVar12; puVar16 = (undefined8 *)*puVar16)
        {
          local_f8[0] = *(int *)(puVar16 + 9);
          if (local_68 != puVar16 + 5) {
            FUN_180006470(local_68,puVar16 + 5,0,0xffffffffffffffff);
          }
          local_e0 = *(undefined4 *)(puVar16 + 4);
          FUN_18007dd70(&local_c0,puVar16 + 2);
          local_100 = 0;
          local_108 = &local_c0;
          FUN_1800942b0(param_1,local_f8[0],local_68,local_e0);
        }
      }
      else {
        uVar11 = FUN_18008ed40();
        uVar11 = FUN_18009e210(uVar11,param_2);
        FUN_180076c10(&local_d8,uVar11);
        local_f0 = (undefined8 *)0x0;
        local_e8 = 0;
        local_f0 = (undefined8 *)FUN_180070510();
        uVar6 = local_c8;
        plVar5 = local_d8;
        plVar3 = (longlong *)*local_d8;
        while (plVar3 != plVar5) {
          local_c4 = *(int *)((longlong)plVar3 + 0x1c);
          cVar9 = *(char *)((longlong)local_f0[1] + 0x19);
          puVar12 = (undefined8 *)local_f0[1];
          puVar16 = local_f0;
          while (puVar13 = puVar12, cVar9 == '\0') {
            if (*(int *)((longlong)puVar13 + 0x1c) < local_c4) {
              puVar12 = (undefined8 *)puVar13[2];
              puVar13 = puVar16;
            }
            else {
              puVar12 = (undefined8 *)*puVar13;
            }
            cVar9 = *(char *)((longlong)puVar12 + 0x19);
            puVar16 = puVar13;
          }
          if ((puVar16 == local_f0) || (local_c4 < *(int *)((longlong)puVar16 + 0x1c))) {
            local_98 = &local_c4;
            local_108 = (longlong *)FUN_1800728c0(&local_f0);
            FUN_180072900(&local_f0,&local_a8,puVar16,(longlong)local_108 + 0x1c);
            puVar16 = local_a8;
          }
          cVar9 = FUN_18009a260(param_1,uVar6,local_c4,1);
          *(uint *)(puVar16 + 4) = (uint)(cVar9 != '\0');
          if (*(char *)((longlong)plVar3 + 0x19) == '\0') {
            plVar4 = (longlong *)plVar3[2];
            if (*(char *)((longlong)plVar4 + 0x19) == '\0') {
              cVar9 = *(char *)(*plVar4 + 0x19);
              plVar3 = plVar4;
              plVar4 = (longlong *)*plVar4;
              while (cVar9 == '\0') {
                cVar9 = *(char *)(*plVar4 + 0x19);
                plVar3 = plVar4;
                plVar4 = (longlong *)*plVar4;
              }
            }
            else {
              cVar9 = *(char *)(plVar3[1] + 0x19);
              plVar8 = (longlong *)plVar3[1];
              plVar4 = plVar3;
              while ((plVar3 = plVar8, cVar9 == '\0' && (plVar4 == (longlong *)plVar3[2]))) {
                cVar9 = *(char *)(plVar3[1] + 0x19);
                plVar8 = (longlong *)plVar3[1];
                plVar4 = plVar3;
              }
            }
          }
        }
        puVar12 = (undefined8 *)*plVar10;
        plVar10 = local_d8;
        uVar6 = local_c8;
        for (puVar16 = (undefined8 *)*puVar12; local_d8 = plVar10, local_c8 = uVar6,
            puVar16 != puVar12; puVar16 = (undefined8 *)*puVar16) {
          local_f8[0] = *(int *)(puVar16 + 9);
          if (local_68 != puVar16 + 5) {
            FUN_180006470(local_68,puVar16 + 5,0,0xffffffffffffffff);
          }
          plVar3 = plStack_b8;
          local_e0 = *(undefined4 *)(puVar16 + 4);
          plVar10 = (longlong *)puVar16[3];
          local_c0 = puVar16[2];
          if (plVar10 != (longlong *)0x0) {
            LOCK();
            *(int *)(plVar10 + 1) = (int)plVar10[1] + 1;
            UNLOCK();
          }
          local_88 = plStack_b8;
          if (plStack_b8 != (longlong *)0x0) {
            LOCK();
            plVar5 = plStack_b8 + 1;
            lVar7 = *plVar5;
            *(int *)plVar5 = (int)*plVar5 + -1;
            UNLOCK();
            if ((int)lVar7 == 1) {
              puVar13 = (undefined8 *)*plStack_b8;
              plStack_b8 = plVar10;
              (*(code *)*puVar13)(plVar3);
              LOCK();
              piVar1 = (int *)((longlong)plVar3 + 0xc);
              iVar2 = *piVar1;
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              plVar10 = plStack_b8;
              if (iVar2 == 1) {
                (**(code **)(*local_88 + 8))();
                plVar10 = plStack_b8;
              }
            }
          }
          plStack_b8 = plVar10;
          cVar9 = *(char *)((longlong)local_f0[1] + 0x19);
          puVar13 = (undefined8 *)local_f0[1];
          puVar15 = local_f0;
          while (puVar14 = puVar13, cVar9 == '\0') {
            if (*(int *)((longlong)puVar14 + 0x1c) < local_f8[0]) {
              puVar13 = (undefined8 *)puVar14[2];
              puVar14 = puVar15;
            }
            else {
              puVar13 = (undefined8 *)*puVar14;
            }
            cVar9 = *(char *)((longlong)puVar13 + 0x19);
            puVar15 = puVar14;
          }
          if ((puVar15 == local_f0) || (local_f8[0] < *(int *)((longlong)puVar15 + 0x1c))) {
            local_a0 = local_f8;
            local_108 = (longlong *)FUN_1800728c0(&local_f0);
            FUN_180072900(&local_f0,&local_b0,puVar15,(longlong)local_108 + 0x1c);
            puVar15 = local_b0;
          }
          local_100 = *(int *)(puVar15 + 4) != 0;
          local_108 = &local_c0;
          FUN_1800942b0(param_1,local_f8[0],local_68,local_e0);
          plVar10 = local_d8;
          uVar6 = local_c8;
        }
        plVar3 = (longlong *)*plVar10;
        while (plVar3 != plVar10) {
          FUN_18009a260(param_1,uVar6,*(undefined4 *)((longlong)plVar3 + 0x1c),0);
          if (*(char *)((longlong)plVar3 + 0x19) == '\0') {
            plVar5 = (longlong *)plVar3[2];
            if (*(char *)((longlong)plVar5 + 0x19) == '\0') {
              cVar9 = *(char *)(*plVar5 + 0x19);
              plVar3 = plVar5;
              plVar5 = (longlong *)*plVar5;
              while (cVar9 == '\0') {
                cVar9 = *(char *)(*plVar5 + 0x19);
                plVar3 = plVar5;
                plVar5 = (longlong *)*plVar5;
              }
            }
            else {
              cVar9 = *(char *)(plVar3[1] + 0x19);
              plVar4 = (longlong *)plVar3[1];
              plVar5 = plVar3;
              while ((plVar3 = plVar4, cVar9 == '\0' && (plVar5 == (longlong *)plVar3[2]))) {
                cVar9 = *(char *)(plVar3[1] + 0x19);
                plVar4 = (longlong *)plVar3[1];
                plVar5 = plVar3;
              }
            }
          }
        }
        cVar9 = *(char *)((longlong)local_f0[1] + 0x19);
        plVar10 = (longlong *)local_f0[1];
        while (cVar9 == '\0') {
          FUN_18003c700(&local_f0,plVar10[2]);
          plVar3 = (longlong *)*plVar10;
          operator_delete(plVar10);
          plVar10 = plVar3;
          cVar9 = *(char *)((longlong)plVar3 + 0x19);
        }
        local_f0[1] = local_f0;
        *local_f0 = local_f0;
        local_f0[2] = local_f0;
        local_e8 = 0;
        operator_delete(local_f0);
        cVar9 = *(char *)(local_d8[1] + 0x19);
        plVar10 = (longlong *)local_d8[1];
        while (cVar9 == '\0') {
          FUN_18003c700(&local_d8,plVar10[2]);
          plVar3 = (longlong *)*plVar10;
          operator_delete(plVar10);
          plVar10 = plVar3;
          cVar9 = *(char *)((longlong)plVar3 + 0x19);
        }
        local_d8[1] = (longlong)local_d8;
        *local_d8 = (longlong)local_d8;
        local_d8[2] = (longlong)local_d8;
        local_d0 = 0;
        operator_delete(local_d8);
      }
      plVar10 = plStack_b8;
      if (plStack_b8 != (longlong *)0x0) {
        LOCK();
        plVar3 = plStack_b8 + 1;
        lVar7 = *plVar3;
        *(int *)plVar3 = (int)*plVar3 + -1;
        UNLOCK();
        if ((int)lVar7 == 1) {
          (**(code **)*plStack_b8)(plStack_b8);
          LOCK();
          piVar1 = (int *)((longlong)plVar10 + 0xc);
          iVar2 = *piVar1;
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (iVar2 == 1) {
            (**(code **)(*plVar10 + 8))(plVar10);
          }
        }
      }
      if (0xf < local_50) {
        operator_delete((void *)CONCAT71(local_68[0]._1_7_,(undefined1)local_68[0]));
      }
    }
  }
  return;
}

