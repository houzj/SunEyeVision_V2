
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180117100(longlong param_1,undefined4 param_2,longlong *param_3)

{
  uint *puVar1;
  int *piVar2;
  char cVar3;
  int iVar4;
  undefined8 *puVar5;
  longlong *plVar6;
  longlong lVar7;
  longlong *plVar8;
  int iVar9;
  longlong *plVar10;
  undefined8 **ppuVar11;
  undefined8 *puVar12;
  undefined8 *puVar13;
  undefined8 *puVar14;
  longlong *plVar15;
  undefined8 *puVar16;
  longlong *plVar17;
  undefined1 auStack_e8 [32];
  longlong local_c8;
  undefined4 local_c0;
  undefined8 *local_b8;
  longlong *local_a8;
  undefined8 local_a0;
  undefined4 local_98 [2];
  uint *local_90;
  undefined8 *local_88;
  undefined8 *local_80;
  undefined8 *local_78;
  undefined8 local_70;
  void *local_68 [3];
  ulonglong local_50;
  ulonglong local_48;
  
  local_70 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_e8;
  local_98[0] = param_2;
  plVar10 = (longlong *)FUN_18009e380(param_1 + 0x10,local_98);
  plVar15 = *(longlong **)*plVar10;
  if (plVar15 != (longlong *)*plVar10) {
    do {
      FUN_18006ded0(param_1 + 0x70,(longlong)plVar15 + 0x1c);
      if (*(char *)((longlong)plVar15 + 0x19) == '\0') {
        plVar17 = (longlong *)plVar15[2];
        if (*(char *)((longlong)plVar17 + 0x19) == '\0') {
          cVar3 = *(char *)(*plVar17 + 0x19);
          plVar15 = plVar17;
          plVar17 = (longlong *)*plVar17;
          while (cVar3 == '\0') {
            cVar3 = *(char *)(*plVar17 + 0x19);
            plVar15 = plVar17;
            plVar17 = (longlong *)*plVar17;
          }
        }
        else {
          cVar3 = *(char *)(plVar15[1] + 0x19);
          plVar6 = (longlong *)plVar15[1];
          plVar17 = plVar15;
          while ((plVar15 = plVar6, cVar3 == '\0' && (plVar17 == (longlong *)plVar15[2]))) {
            cVar3 = *(char *)(plVar15[1] + 0x19);
            plVar6 = (longlong *)plVar15[1];
            plVar17 = plVar15;
          }
        }
      }
    } while (plVar15 != (longlong *)*plVar10);
  }
  plVar15 = *(longlong **)*param_3;
  if (plVar15 != (longlong *)*param_3) {
    do {
      local_a8 = (longlong *)0x0;
      local_a0 = 0;
      local_a8 = (longlong *)FUN_180079120(&local_a8);
      iVar9 = FUN_180111c80(param_1,(int)plVar15[2],&local_a8);
      if (iVar9 != 0) {
        if ((DAT_1802b2218 & 1) == 0) {
          DAT_1802b2218 = DAT_1802b2218 | 1;
          _DAT_1802b2230 = 1;
          DAT_1802b2238 = 0;
          DAT_1802b2240 = (longlong *)0x0;
          uRam00000001802b2248 = 0;
          DAT_1802b2250 = 0;
          uRam00000001802b2258 = 0;
          DAT_1802b2260 = 0;
          uRam00000001802b2268 = 0;
          _DAT_1802b2270 = 0;
          atexit(thunk_FUN_18001da80);
        }
        plVar10 = DAT_1802b2240;
        lVar7 = DAT_1802b2238;
        if (DAT_1802b2240 != (longlong *)0x0) {
          LOCK();
          *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
          UNLOCK();
        }
        if (lVar7 == 0) {
          if (plVar10 != (longlong *)0x0) {
            LOCK();
            plVar15 = plVar10 + 1;
            *(int *)plVar15 = (int)*plVar15 + -1;
            UNLOCK();
            if ((int)*plVar15 == 0) {
              (**(code **)*plVar10)(plVar10);
              LOCK();
              piVar2 = (int *)((longlong)plVar10 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar10 + 8))(plVar10);
              }
            }
          }
        }
        else {
          iVar4 = *(int *)(lVar7 + 0x40);
          if (plVar10 != (longlong *)0x0) {
            LOCK();
            plVar17 = plVar10 + 1;
            *(int *)plVar17 = (int)*plVar17 + -1;
            UNLOCK();
            if ((int)*plVar17 == 0) {
              (**(code **)*plVar10)(plVar10);
              LOCK();
              piVar2 = (int *)((longlong)plVar10 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar10 + 8))(plVar10);
              }
            }
          }
          if (iVar4 < 5) {
            local_b8 = (undefined8 *)FUN_18008f870(local_68,iVar9);
            if (0xf < (ulonglong)local_b8[3]) {
              local_b8 = (undefined8 *)*local_b8;
            }
            if ((DAT_1802b2218 & 1) == 0) {
              DAT_1802b2218 = DAT_1802b2218 | 1;
              _DAT_1802b2230 = 1;
              DAT_1802b2238 = 0;
              DAT_1802b2240 = (longlong *)0x0;
              uRam00000001802b2248 = 0;
              DAT_1802b2250 = 0;
              uRam00000001802b2258 = 0;
              DAT_1802b2260 = 0;
              uRam00000001802b2268 = 0;
              _DAT_1802b2270 = 0;
              atexit(thunk_FUN_18001da80);
            }
            local_c0 = (undefined4)plVar15[2];
            local_c8 = CONCAT44(local_c8._4_4_,0xb54);
            FUN_180015b40(&DAT_1802b2230,4,
                          "[%s@%d] Get modules in loop failed, loop id=%d, error code=%s",
                          "CTopoDataMgr::UpdateModule2LoopRelation");
            if (0xf < local_50) {
              operator_delete(local_68[0]);
            }
          }
        }
        cVar3 = *(char *)(local_a8[1] + 0x19);
        plVar15 = (longlong *)local_a8[1];
        while (cVar3 == '\0') {
          FUN_18003c700(&local_a8,plVar15[2]);
          plVar10 = (longlong *)*plVar15;
          operator_delete(plVar15);
          plVar15 = plVar10;
          cVar3 = *(char *)((longlong)plVar10 + 0x19);
        }
        local_a8[1] = (longlong)local_a8;
        *local_a8 = (longlong)local_a8;
        local_a8[2] = (longlong)local_a8;
        local_a0 = 0;
        operator_delete(local_a8);
        return;
      }
      plVar10 = (longlong *)*local_a8;
      plVar17 = local_a8;
      if (plVar10 != local_a8) {
        do {
          puVar5 = *(undefined8 **)(param_1 + 0x70);
          puVar1 = (uint *)((longlong)plVar10 + 0x1c);
          puVar14 = (undefined8 *)puVar5[1];
          puVar16 = puVar5;
          if (*(char *)((longlong)puVar14 + 0x19) == '\0') {
            puVar12 = puVar14;
            do {
              if (*(int *)((longlong)puVar12 + 0x1c) < (int)*puVar1) {
                puVar14 = (undefined8 *)puVar12[2];
              }
              else {
                puVar14 = (undefined8 *)*puVar12;
                puVar16 = puVar12;
              }
              puVar12 = puVar14;
            } while (*(char *)((longlong)puVar14 + 0x19) == '\0');
          }
          if ((puVar16 == puVar5) ||
             (puVar14 = (undefined8 *)(ulonglong)*(uint *)((longlong)puVar16 + 0x1c),
             (int)*puVar1 < (int)*(uint *)((longlong)puVar16 + 0x1c))) {
            local_80 = puVar5;
            ppuVar11 = &local_80;
          }
          else {
            local_78 = puVar16;
            ppuVar11 = &local_78;
          }
          if (*ppuVar11 == puVar5) {
            puVar16 = puVar5;
            if (*(char *)((longlong)puVar5[1] + 0x19) == '\0') {
              puVar14 = (undefined8 *)(ulonglong)*puVar1;
              puVar12 = (undefined8 *)puVar5[1];
              do {
                if (*(int *)((longlong)puVar12 + 0x1c) < (int)*puVar1) {
                  puVar13 = (undefined8 *)puVar12[2];
                }
                else {
                  puVar13 = (undefined8 *)*puVar12;
                  puVar16 = puVar12;
                }
                puVar12 = puVar13;
              } while (*(char *)((longlong)puVar13 + 0x19) == '\0');
            }
            if ((puVar16 == puVar5) || ((int)*puVar1 < *(int *)((longlong)puVar16 + 0x1c))) {
              local_90 = puVar1;
              local_c8 = FUN_1800728c0(param_1 + 0x70,puVar14,&local_90);
              FUN_180072900(param_1 + 0x70,&local_88,puVar16,local_c8 + 0x1c);
              puVar16 = local_88;
            }
            *(int *)(puVar16 + 4) = (int)plVar15[2];
            plVar17 = local_a8;
          }
          if (*(char *)((longlong)plVar10 + 0x19) == '\0') {
            plVar6 = (longlong *)plVar10[2];
            if (*(char *)((longlong)plVar6 + 0x19) == '\0') {
              cVar3 = *(char *)(*plVar6 + 0x19);
              plVar10 = plVar6;
              plVar6 = (longlong *)*plVar6;
              while (cVar3 == '\0') {
                cVar3 = *(char *)(*plVar6 + 0x19);
                plVar10 = plVar6;
                plVar6 = (longlong *)*plVar6;
              }
            }
            else {
              cVar3 = *(char *)(plVar10[1] + 0x19);
              plVar8 = (longlong *)plVar10[1];
              plVar6 = plVar10;
              while ((plVar10 = plVar8, cVar3 == '\0' && (plVar6 == (longlong *)plVar10[2]))) {
                cVar3 = *(char *)(plVar10[1] + 0x19);
                plVar8 = (longlong *)plVar10[1];
                plVar6 = plVar10;
              }
            }
          }
        } while (plVar10 != plVar17);
      }
      cVar3 = *(char *)(plVar17[1] + 0x19);
      plVar10 = (longlong *)plVar17[1];
      while (cVar3 == '\0') {
        FUN_18003c700(&local_a8,plVar10[2]);
        plVar17 = (longlong *)*plVar10;
        operator_delete(plVar10);
        cVar3 = *(char *)((longlong)plVar17 + 0x19);
        plVar10 = plVar17;
        plVar17 = local_a8;
      }
      plVar17[1] = (longlong)plVar17;
      *local_a8 = (longlong)local_a8;
      local_a8[2] = (longlong)local_a8;
      local_a0 = 0;
      operator_delete(local_a8);
      plVar15 = (longlong *)*plVar15;
    } while (plVar15 != (longlong *)*param_3);
  }
  return;
}

