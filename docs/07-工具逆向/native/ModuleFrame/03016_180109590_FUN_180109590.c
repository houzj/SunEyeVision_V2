
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180109590(longlong *param_1)

{
  int *piVar1;
  longlong *plVar2;
  undefined4 uVar3;
  longlong *plVar4;
  longlong lVar5;
  longlong *plVar6;
  bool bVar7;
  longlong lVar8;
  char cVar9;
  DWORD DVar10;
  int iVar11;
  undefined8 *puVar12;
  undefined8 uVar13;
  longlong *plVar14;
  undefined1 auStack_138 [32];
  undefined4 local_118;
  undefined4 local_110;
  undefined8 *local_108;
  longlong local_f8;
  longlong *local_f0;
  undefined8 local_e8;
  longlong local_e0;
  longlong *local_d8;
  undefined1 local_d0 [8];
  undefined1 local_c8 [8];
  undefined1 local_c0 [8];
  undefined1 local_b8 [8];
  void *local_b0 [3];
  ulonglong local_98;
  void *local_90 [3];
  ulonglong local_78;
  void *local_70 [3];
  ulonglong local_58;
  void *local_50 [3];
  ulonglong local_38;
  ulonglong local_30;
  
  local_e8 = 0xfffffffffffffffe;
  local_30 = DAT_1802a6230 ^ (ulonglong)auStack_138;
  FUN_180118a60();
  plVar14 = *(longlong **)*param_1;
  if (plVar14 != (longlong *)*param_1) {
    do {
      plVar4 = (longlong *)plVar14[6];
      lVar5 = plVar14[5];
      if (plVar4 != (longlong *)0x0) {
        LOCK();
        *(int *)(plVar4 + 1) = (int)plVar4[1] + 1;
        UNLOCK();
      }
      local_f8 = lVar5;
      local_f0 = plVar4;
      if (lVar5 != 0) {
        cVar9 = FUN_1800dd590(lVar5);
        if ((cVar9 != '\0') || (*(char *)(lVar5 + 0x7c) != '\0')) {
          cVar9 = FUN_18001dbc0(2);
          if (cVar9 != '\0') {
            puVar12 = (undefined8 *)FUN_1800dcef0(lVar5,local_b0);
            if (0xf < (ulonglong)puVar12[3]) {
              puVar12 = (undefined8 *)*puVar12;
            }
            uVar3 = *(undefined4 *)(lVar5 + 0x50);
            uVar13 = FUN_18001db50();
            local_118 = 0xdf;
            local_110 = uVar3;
            local_108 = puVar12;
            FUN_180015b40(uVar13,2,"[%s@%d] Procedure[%d, %s] is running, stop it",
                          "CTopoDataMgr::CleanUp");
            if (0xf < local_98) {
              operator_delete(local_b0[0]);
            }
          }
          FUN_1800dd3c0(lVar5,1);
          cVar9 = FUN_18001dbc0(2);
          if (cVar9 != '\0') {
            puVar12 = (undefined8 *)FUN_1800dcef0(lVar5,local_70);
            if (0xf < (ulonglong)puVar12[3]) {
              puVar12 = (undefined8 *)*puVar12;
            }
            uVar3 = *(undefined4 *)(lVar5 + 0x50);
            uVar13 = FUN_18001db50();
            local_118 = 0xe1;
            local_110 = uVar3;
            local_108 = puVar12;
            FUN_180015b40(uVar13,2,"[%s@%d] Procedure[%d, %s] stopped","CTopoDataMgr::CleanUp");
            if (0xf < local_58) {
              operator_delete(local_70[0]);
            }
          }
        }
        DVar10 = WaitForSingleObject(*(HANDLE *)(lVar5 + 0x98),0xffffffff);
        if ((((DVar10 & 0xffffff7f) == 0) ||
            ((DVar10 != 0x102 && (DVar10 = GetLastError(), DVar10 == 0)))) &&
           (cVar9 = FUN_18001dbc0(2), cVar9 != '\0')) {
          uVar13 = FUN_18001db50();
          local_110 = *(undefined4 *)(lVar5 + 0x50);
          local_118 = 0x8b;
          FUN_180015b40(uVar13,2,"[%s@%d] Procedure %d work finish","CProcedure::WaitDoWorkFinish");
        }
      }
      if (plVar4 != (longlong *)0x0) {
        LOCK();
        plVar6 = plVar4 + 1;
        *(int *)plVar6 = (int)*plVar6 + -1;
        UNLOCK();
        if ((int)*plVar6 == 0) {
          (**(code **)*plVar4)(plVar4);
          LOCK();
          piVar1 = (int *)((longlong)plVar4 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*plVar4 + 8))(plVar4);
          }
        }
      }
      if (*(char *)((longlong)plVar14 + 0x19) == '\0') {
        plVar4 = (longlong *)plVar14[2];
        if (*(char *)((longlong)plVar4 + 0x19) == '\0') {
          cVar9 = *(char *)(*plVar4 + 0x19);
          plVar14 = plVar4;
          plVar4 = (longlong *)*plVar4;
          while (cVar9 == '\0') {
            cVar9 = *(char *)(*plVar4 + 0x19);
            plVar14 = plVar4;
            plVar4 = (longlong *)*plVar4;
          }
        }
        else {
          cVar9 = *(char *)(plVar14[1] + 0x19);
          plVar6 = (longlong *)plVar14[1];
          plVar4 = plVar14;
          while ((plVar14 = plVar6, cVar9 == '\0' && (plVar4 == (longlong *)plVar14[2]))) {
            cVar9 = *(char *)(plVar14[1] + 0x19);
            plVar6 = (longlong *)plVar14[1];
            plVar4 = plVar14;
          }
        }
      }
    } while (plVar14 != (longlong *)*param_1);
  }
  lVar5 = param_1[1];
  while (lVar5 != 0) {
    plVar14 = *(longlong **)(*(longlong *)*param_1 + 0x30);
    lVar5 = *(longlong *)(*(longlong *)*param_1 + 0x28);
    if (plVar14 != (longlong *)0x0) {
      LOCK();
      *(int *)(plVar14 + 1) = (int)plVar14[1] + 1;
      UNLOCK();
    }
    local_e0 = lVar5;
    local_d8 = plVar14;
    if (lVar5 != 0) {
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
      plVar4 = DAT_1802b2240;
      lVar8 = DAT_1802b2238;
      if (DAT_1802b2240 != (longlong *)0x0) {
        LOCK();
        *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
        UNLOCK();
      }
      if (lVar8 == 0) {
        if (plVar4 != (longlong *)0x0) {
          LOCK();
          plVar6 = plVar4 + 1;
          *(int *)plVar6 = (int)*plVar6 + -1;
          UNLOCK();
          if ((int)*plVar6 == 0) {
            (**(code **)*plVar4)(plVar4);
            LOCK();
            piVar1 = (int *)((longlong)plVar4 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*plVar4 + 8))(plVar4);
            }
          }
        }
        bVar7 = false;
      }
      else {
        bVar7 = *(int *)(lVar8 + 0x40) < 3;
        if (plVar4 != (longlong *)0x0) {
          LOCK();
          plVar6 = plVar4 + 1;
          *(int *)plVar6 = (int)*plVar6 + -1;
          UNLOCK();
          if ((int)*plVar6 == 0) {
            (**(code **)*plVar4)(plVar4);
            LOCK();
            piVar1 = (int *)((longlong)plVar4 + 0xc);
            *piVar1 = *piVar1 + -1;
            UNLOCK();
            if (*piVar1 == 0) {
              (**(code **)(*plVar4 + 8))(plVar4);
            }
          }
        }
      }
      if (bVar7) {
        puVar12 = (undefined8 *)FUN_1800dcef0(lVar5,local_90);
        if (0xf < (ulonglong)puVar12[3]) {
          puVar12 = (undefined8 *)*puVar12;
        }
        uVar3 = *(undefined4 *)(lVar5 + 0x50);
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
        local_118 = 0xf2;
        local_110 = uVar3;
        local_108 = puVar12;
        FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] Delete procedure [%d, %s]","CTopoDataMgr::CleanUp");
        if (0xf < local_78) {
          operator_delete(local_90[0]);
        }
      }
      iVar11 = FUN_180108fc0(param_1,*(undefined4 *)(lVar5 + 0x50));
      if (iVar11 != 0) {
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
        plVar4 = DAT_1802b2240;
        lVar8 = DAT_1802b2238;
        if (DAT_1802b2240 != (longlong *)0x0) {
          LOCK();
          *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
          UNLOCK();
        }
        if (lVar8 == 0) {
          if (plVar4 != (longlong *)0x0) {
            LOCK();
            plVar6 = plVar4 + 1;
            *(int *)plVar6 = (int)*plVar6 + -1;
            UNLOCK();
            if ((int)*plVar6 == 0) {
              (**(code **)*plVar4)(plVar4);
              LOCK();
              piVar1 = (int *)((longlong)plVar4 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plVar4 + 8))(plVar4);
              }
            }
          }
          bVar7 = false;
        }
        else {
          bVar7 = *(int *)(lVar8 + 0x40) < 5;
          if (plVar4 != (longlong *)0x0) {
            LOCK();
            plVar6 = plVar4 + 1;
            *(int *)plVar6 = (int)*plVar6 + -1;
            UNLOCK();
            if ((int)*plVar6 == 0) {
              (**(code **)*plVar4)(plVar4);
              LOCK();
              piVar1 = (int *)((longlong)plVar4 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plVar4 + 8))(plVar4);
              }
            }
          }
        }
        if (bVar7) {
          puVar12 = (undefined8 *)FUN_18008f870(local_50,iVar11);
          if (0xf < (ulonglong)puVar12[3]) {
            puVar12 = (undefined8 *)*puVar12;
          }
          uVar3 = *(undefined4 *)(lVar5 + 0x50);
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
          local_118 = 0xf7;
          local_110 = uVar3;
          local_108 = puVar12;
          FUN_180015b40(&DAT_1802b2230,4,"[%s@%d] Delete procedure failed, id=%d, error code=%s",
                        "CTopoDataMgr::CleanUp");
          if (0xf < local_38) {
            operator_delete(local_50[0]);
          }
        }
      }
    }
    if (plVar14 != (longlong *)0x0) {
      LOCK();
      plVar4 = plVar14 + 1;
      *(int *)plVar4 = (int)*plVar4 + -1;
      UNLOCK();
      if ((int)*plVar4 == 0) {
        (**(code **)*plVar14)(plVar14);
        LOCK();
        piVar1 = (int *)((longlong)plVar14 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*plVar14 + 8))(plVar14);
        }
      }
    }
    lVar5 = param_1[1];
  }
  cVar9 = *(char *)((longlong)*(longlong **)(*param_1 + 8) + 0x19);
  plVar14 = *(longlong **)(*param_1 + 8);
  while (cVar9 == '\0') {
    FUN_18006e930(param_1,plVar14[2]);
    plVar4 = (longlong *)*plVar14;
    plVar6 = (longlong *)plVar14[6];
    if (plVar6 != (longlong *)0x0) {
      LOCK();
      plVar2 = plVar6 + 1;
      *(int *)plVar2 = (int)*plVar2 + -1;
      UNLOCK();
      if ((int)*plVar2 == 0) {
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
    operator_delete(plVar14);
    plVar14 = plVar4;
    cVar9 = *(char *)((longlong)plVar4 + 0x19);
  }
  *(longlong *)(*param_1 + 8) = *param_1;
  *(longlong *)*param_1 = *param_1;
  *(longlong *)(*param_1 + 0x10) = *param_1;
  param_1[1] = 0;
  cVar9 = *(char *)((longlong)*(longlong **)(param_1[2] + 8) + 0x19);
  plVar14 = *(longlong **)(param_1[2] + 8);
  while (cVar9 == '\0') {
    FUN_18009e7a0(param_1 + 2,plVar14[2]);
    plVar4 = (longlong *)*plVar14;
    FUN_18006f0c0(plVar14 + 5,local_c8,*(undefined8 *)plVar14[5],(undefined8 *)plVar14[5]);
    operator_delete((void *)plVar14[5]);
    operator_delete(plVar14);
    plVar14 = plVar4;
    cVar9 = *(char *)((longlong)plVar4 + 0x19);
  }
  *(longlong *)(param_1[2] + 8) = param_1[2];
  *(longlong *)param_1[2] = param_1[2];
  *(longlong *)(param_1[2] + 0x10) = param_1[2];
  param_1[3] = 0;
  cVar9 = *(char *)((longlong)*(longlong **)(param_1[4] + 8) + 0x19);
  plVar14 = *(longlong **)(param_1[4] + 8);
  while (cVar9 == '\0') {
    FUN_18009e7a0(param_1 + 4,plVar14[2]);
    plVar4 = (longlong *)*plVar14;
    FUN_18006f0c0(plVar14 + 5,local_d0,*(undefined8 *)plVar14[5],(undefined8 *)plVar14[5]);
    operator_delete((void *)plVar14[5]);
    operator_delete(plVar14);
    plVar14 = plVar4;
    cVar9 = *(char *)((longlong)plVar4 + 0x19);
  }
  *(longlong *)(param_1[4] + 8) = param_1[4];
  *(longlong *)param_1[4] = param_1[4];
  *(longlong *)(param_1[4] + 0x10) = param_1[4];
  param_1[5] = 0;
  cVar9 = *(char *)((longlong)*(longlong **)(param_1[8] + 8) + 0x19);
  plVar14 = *(longlong **)(param_1[8] + 8);
  while (cVar9 == '\0') {
    FUN_18006e930(param_1 + 8,plVar14[2]);
    plVar4 = (longlong *)*plVar14;
    plVar6 = (longlong *)plVar14[6];
    if (plVar6 != (longlong *)0x0) {
      LOCK();
      plVar2 = plVar6 + 1;
      *(int *)plVar2 = (int)*plVar2 + -1;
      UNLOCK();
      if ((int)*plVar2 == 0) {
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
    operator_delete(plVar14);
    plVar14 = plVar4;
    cVar9 = *(char *)((longlong)plVar4 + 0x19);
  }
  *(longlong *)(param_1[8] + 8) = param_1[8];
  *(longlong *)param_1[8] = param_1[8];
  *(longlong *)(param_1[8] + 0x10) = param_1[8];
  param_1[9] = 0;
  cVar9 = *(char *)((longlong)*(longlong **)(param_1[10] + 8) + 0x19);
  plVar14 = *(longlong **)(param_1[10] + 8);
  while (cVar9 == '\0') {
    FUN_18009e7a0(param_1 + 10,plVar14[2]);
    plVar4 = (longlong *)*plVar14;
    FUN_18006f0c0(plVar14 + 5,local_b8,*(undefined8 *)plVar14[5],(undefined8 *)plVar14[5]);
    operator_delete((void *)plVar14[5]);
    operator_delete(plVar14);
    plVar14 = plVar4;
    cVar9 = *(char *)((longlong)plVar4 + 0x19);
  }
  *(longlong *)(param_1[10] + 8) = param_1[10];
  *(longlong *)param_1[10] = param_1[10];
  *(longlong *)(param_1[10] + 0x10) = param_1[10];
  param_1[0xb] = 0;
  cVar9 = *(char *)((longlong)*(longlong **)(param_1[0xc] + 8) + 0x19);
  plVar14 = *(longlong **)(param_1[0xc] + 8);
  while (cVar9 == '\0') {
    FUN_18009e7a0(param_1 + 0xc,plVar14[2]);
    plVar4 = (longlong *)*plVar14;
    FUN_18006f0c0(plVar14 + 5,local_c0,*(undefined8 *)plVar14[5],(undefined8 *)plVar14[5]);
    operator_delete((void *)plVar14[5]);
    operator_delete(plVar14);
    plVar14 = plVar4;
    cVar9 = *(char *)((longlong)plVar4 + 0x19);
  }
  *(longlong *)(param_1[0xc] + 8) = param_1[0xc];
  *(longlong *)param_1[0xc] = param_1[0xc];
  *(longlong *)(param_1[0xc] + 0x10) = param_1[0xc];
  param_1[0xd] = 0;
  plVar14 = param_1 + 0x14;
  FUN_18006e930(plVar14,*(undefined8 *)(*plVar14 + 8));
  *(longlong *)(*plVar14 + 8) = *plVar14;
  *(longlong *)*plVar14 = *plVar14;
  *(longlong *)(*plVar14 + 0x10) = *plVar14;
  param_1[0x15] = 0;
  plVar14 = param_1 + 0x16;
  FUN_18006e930(plVar14,*(undefined8 *)(*plVar14 + 8));
  *(longlong *)(*plVar14 + 8) = *plVar14;
  *(longlong *)*plVar14 = *plVar14;
  *(longlong *)(*plVar14 + 0x10) = *plVar14;
  param_1[0x17] = 0;
  FUN_180070280(param_1 + 0xe);
  FUN_18009e7a0(param_1 + 6,*(undefined8 *)(param_1[6] + 8));
  *(longlong *)(param_1[6] + 8) = param_1[6];
  *(longlong *)param_1[6] = param_1[6];
  *(longlong *)(param_1[6] + 0x10) = param_1[6];
  param_1[7] = 0;
  FUN_180070280(param_1 + 0x10);
  plVar14 = param_1 + 0x18;
  FUN_18006e930(plVar14,*(undefined8 *)(*plVar14 + 8));
  *(longlong *)(*plVar14 + 8) = *plVar14;
  *(longlong *)*plVar14 = *plVar14;
  *(longlong *)(*plVar14 + 0x10) = *plVar14;
  param_1[0x19] = 0;
  plVar14 = param_1 + 0x1a;
  FUN_18009e7a0(plVar14,*(undefined8 *)(*plVar14 + 8));
  *(longlong *)(*plVar14 + 8) = *plVar14;
  *(longlong *)*plVar14 = *plVar14;
  *(longlong *)(*plVar14 + 0x10) = *plVar14;
  param_1[0x1b] = 0;
  return;
}

