
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1800d5750(longlong param_1,int param_2,ulonglong param_3)

{
  longlong *plVar1;
  longlong *plVar2;
  int *piVar3;
  char cVar4;
  int iVar5;
  undefined8 *puVar6;
  undefined8 *puVar7;
  DWORD DVar8;
  longlong lVar9;
  undefined8 **ppuVar10;
  undefined8 *puVar11;
  undefined8 *puVar12;
  undefined8 *local_res18;
  undefined8 *local_res20;
  undefined8 *local_68;
  int *local_60;
  undefined8 *local_58;
  undefined8 local_50;
  longlong local_48;
  int local_40 [2];
  ulonglong local_38;
  
  local_50 = 0xfffffffffffffffe;
  local_48 = param_1;
  local_40[0] = param_2;
  local_38 = param_3;
  do {
    FUN_1801e56b0(param_1);
    puVar6 = *(undefined8 **)(param_1 + 0x60);
    cVar4 = *(char *)((longlong)puVar6[1] + 0x19);
    puVar12 = puVar6;
    puVar7 = (undefined8 *)puVar6[1];
    while (cVar4 == '\0') {
      if ((*(int *)(puVar7 + 4) < local_40[0]) ||
         ((*(int *)(puVar7 + 4) <= local_40[0] && ((ulonglong)puVar7[5] < local_38)))) {
        puVar11 = (undefined8 *)puVar7[2];
      }
      else {
        puVar11 = (undefined8 *)*puVar7;
        puVar12 = puVar7;
      }
      puVar7 = puVar11;
      cVar4 = *(char *)((longlong)puVar11 + 0x19);
    }
    if (((puVar12 == puVar6) || (local_40[0] < *(int *)(puVar12 + 4))) ||
       ((local_40[0] <= *(int *)(puVar12 + 4) && (local_38 < (ulonglong)puVar12[5])))) {
      lVar9 = FUN_1800d7790(param_1 + 0x60);
      FUN_1800d74e0(param_1 + 0x60,&local_res18,puVar12,lVar9 + 0x20,lVar9);
      puVar12 = local_res18;
    }
    if (puVar12[7] == 0) {
      puVar6 = *(undefined8 **)(param_1 + 0x90);
      cVar4 = *(char *)((longlong)puVar6[1] + 0x19);
      puVar12 = puVar6;
      puVar7 = (undefined8 *)puVar6[1];
      while (cVar4 == '\0') {
        if ((*(int *)(puVar7 + 4) < local_40[0]) ||
           ((*(int *)(puVar7 + 4) <= local_40[0] && ((ulonglong)puVar7[5] < local_38)))) {
          puVar11 = (undefined8 *)puVar7[2];
        }
        else {
          puVar11 = (undefined8 *)*puVar7;
          puVar12 = puVar7;
        }
        puVar7 = puVar11;
        cVar4 = *(char *)((longlong)puVar11 + 0x19);
      }
      if (((puVar12 == puVar6) || (local_40[0] < *(int *)(puVar12 + 4))) ||
         ((local_40[0] <= *(int *)(puVar12 + 4) && (local_38 < (ulonglong)puVar12[5])))) {
        local_68 = puVar6;
        ppuVar10 = &local_68;
      }
      else {
        ppuVar10 = &local_res20;
        local_res20 = puVar12;
      }
      if (*ppuVar10 == puVar6) {
        FUN_1801e5770(param_1);
        return;
      }
    }
    FUN_1801e5770(param_1);
    plVar1 = (longlong *)(param_1 + 0x30);
    puVar6 = (undefined8 *)*plVar1;
    cVar4 = *(char *)((longlong)puVar6[1] + 0x19);
    puVar12 = puVar6;
    puVar7 = (undefined8 *)puVar6[1];
    while (cVar4 == '\0') {
      if ((*(int *)(puVar7 + 4) < local_40[0]) ||
         ((*(int *)(puVar7 + 4) <= local_40[0] && ((ulonglong)puVar7[5] < local_38)))) {
        puVar11 = (undefined8 *)puVar7[2];
      }
      else {
        puVar11 = (undefined8 *)*puVar7;
        puVar12 = puVar7;
      }
      puVar7 = puVar11;
      cVar4 = *(char *)((longlong)puVar11 + 0x19);
    }
    if (((puVar12 == puVar6) || (local_40[0] < *(int *)(puVar12 + 4))) ||
       ((local_40[0] <= *(int *)(puVar12 + 4) && (local_38 < (ulonglong)puVar12[5])))) {
      local_60 = local_40;
      lVar9 = FUN_1800d7140(plVar1,local_40[0],&local_60);
      FUN_1800d7180(plVar1,&local_58,puVar12,lVar9 + 0x20,lVar9);
      puVar12 = local_58;
    }
    DVar8 = WaitForSingleObject((HANDLE)puVar12[6],0x32);
    if (((DVar8 & 0xffffff7f) != 0) && ((DVar8 == 0x102 || (DVar8 = GetLastError(), DVar8 != 0)))) {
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
      plVar1 = DAT_1802b2240;
      lVar9 = DAT_1802b2238;
      if (DAT_1802b2240 != (longlong *)0x0) {
        LOCK();
        *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
        UNLOCK();
      }
      if (lVar9 == 0) {
        if (plVar1 != (longlong *)0x0) {
          LOCK();
          plVar2 = plVar1 + 1;
          *(int *)plVar2 = (int)*plVar2 + -1;
          UNLOCK();
          if ((int)*plVar2 == 0) {
            (**(code **)*plVar1)(plVar1);
            LOCK();
            piVar3 = (int *)((longlong)plVar1 + 0xc);
            *piVar3 = *piVar3 + -1;
            UNLOCK();
            if (*piVar3 == 0) {
              (**(code **)(*plVar1 + 8))(plVar1);
            }
          }
        }
      }
      else {
        iVar5 = *(int *)(lVar9 + 0x40);
        if (plVar1 != (longlong *)0x0) {
          LOCK();
          plVar2 = plVar1 + 1;
          *(int *)plVar2 = (int)*plVar2 + -1;
          UNLOCK();
          if ((int)*plVar2 == 0) {
            (**(code **)*plVar1)(plVar1);
            LOCK();
            piVar3 = (int *)((longlong)plVar1 + 0xc);
            *piVar3 = *piVar3 + -1;
            UNLOCK();
            if (*piVar3 == 0) {
              (**(code **)(*plVar1 + 8))(plVar1);
            }
          }
        }
        if (iVar5 < 4) {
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
          FUN_180015b40(&DAT_1802b2230,3,"[%s@%d] Procedure [%d] send result not completed",
                        "CModuleRstDispatcher::WaitProcedureFree",0x1e3,param_2);
        }
      }
    }
  } while( true );
}

