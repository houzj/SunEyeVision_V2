
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18003bcf0(undefined4 param_1,undefined8 param_2)

{
  int *piVar1;
  int iVar2;
  longlong lVar3;
  code *pcVar4;
  longlong *plVar5;
  double dVar6;
  double dVar7;
  longlong lVar8;
  double dVar9;
  char cVar10;
  BOOL BVar11;
  longlong *plVar12;
  undefined8 uVar13;
  undefined8 *puVar14;
  longlong *plVar15;
  undefined4 extraout_XMM0_Da;
  undefined4 uVar16;
  LARGE_INTEGER local_res18;
  LARGE_INTEGER local_res20;
  LARGE_INTEGER local_a8;
  LARGE_INTEGER local_a0;
  undefined8 local_98;
  undefined *local_90;
  undefined1 local_88 [8];
  undefined1 local_80 [8];
  longlong *local_78;
  
  local_98 = 0xfffffffffffffffe;
  local_90 = &DAT_1802b2178;
  FUN_1801e56b0(&DAT_1802b2178);
  dVar9 = DAT_18023a738;
  plVar15 = (longlong *)*DAT_1802b21a0;
  if (plVar15 != DAT_1802b21a0) {
    do {
      lVar8 = plVar15[4];
      if ((DAT_1802b2888 & 1) == 0) {
        DAT_1802b2888 = DAT_1802b2888 | 1;
        FUN_180108350();
        atexit(thunk_FUN_180108610);
      }
      plVar12 = (longlong *)FUN_18010ab20(&DAT_1802b2890,local_80,(int)lVar8);
      plVar5 = local_78;
      lVar3 = *plVar12;
      uVar16 = extraout_XMM0_Da;
      if (local_78 != (longlong *)0x0) {
        LOCK();
        plVar12 = local_78 + 1;
        *(int *)plVar12 = (int)*plVar12 + -1;
        UNLOCK();
        if ((int)*plVar12 == 0) {
          uVar16 = (**(code **)*local_78)(local_78);
          LOCK();
          piVar1 = (int *)((longlong)plVar5 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            uVar16 = (**(code **)(*plVar5 + 8))(plVar5);
          }
        }
      }
      if (lVar3 == 0) {
        puVar14 = (undefined8 *)FUN_18003c0d0(uVar16,local_88,plVar15);
        plVar15 = (longlong *)*puVar14;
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
        plVar5 = DAT_1802b2240;
        lVar8 = DAT_1802b2238;
        if (DAT_1802b2240 != (longlong *)0x0) {
          LOCK();
          *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
          UNLOCK();
        }
        if (lVar8 == 0) {
          if (plVar5 != (longlong *)0x0) {
            LOCK();
            plVar12 = plVar5 + 1;
            *(int *)plVar12 = (int)*plVar12 + -1;
            UNLOCK();
            if ((int)*plVar12 == 0) {
              (**(code **)*plVar5)(plVar5);
              LOCK();
              piVar1 = (int *)((longlong)plVar5 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plVar5 + 8))(plVar5);
              }
            }
          }
        }
        else {
          iVar2 = *(int *)(lVar8 + 0x40);
          if (plVar5 != (longlong *)0x0) {
            LOCK();
            plVar12 = plVar5 + 1;
            *(int *)plVar12 = (int)*plVar12 + -1;
            UNLOCK();
            if ((int)*plVar12 == 0) {
              (**(code **)*plVar5)(plVar5);
              LOCK();
              piVar1 = (int *)((longlong)plVar5 + 0xc);
              *piVar1 = *piVar1 + -1;
              UNLOCK();
              if (*piVar1 == 0) {
                (**(code **)(*plVar5 + 8))(plVar5);
              }
            }
          }
          if (iVar2 < 2) {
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
            FUN_180015b40(&DAT_1802b2230,1,"[%s@%d] Module does not exist, erase its event callback"
                          ,"CCallbackMgr::ReportNotifyEvent",0x95);
          }
        }
      }
      else {
        pcVar4 = (code *)plVar15[5];
        if (pcVar4 != (code *)0x0) {
          lVar3 = plVar15[6];
          BVar11 = QueryPerformanceFrequency(&local_res20);
          dVar7 = 0.0;
          if ((BVar11 != 0) &&
             (BVar11 = QueryPerformanceCounter(&local_res18), dVar7 = 0.0, BVar11 != 0)) {
            dVar7 = ((double)local_res18.QuadPart / (double)local_res20.QuadPart) * dVar9;
          }
          (*pcVar4)(param_1,param_2,lVar3);
          BVar11 = QueryPerformanceFrequency(&local_a0);
          dVar6 = 0.0;
          if ((BVar11 != 0) &&
             (BVar11 = QueryPerformanceCounter(&local_a8), dVar6 = 0.0, BVar11 != 0)) {
            dVar6 = ((double)local_a8.QuadPart / (double)local_a0.QuadPart) * dVar9;
          }
          cVar10 = FUN_18001dbc0(1);
          if (cVar10 != '\0') {
            uVar13 = FUN_18001db50();
            FUN_180015b40(uVar13,1,"[%s@%d] Notify module %d for event id=%d, used %.3f ms",
                          "CCallbackMgr::ReportNotifyEvent",0x8d,(int)lVar8,param_1,dVar6 - dVar7);
          }
        }
        if (*(char *)((longlong)plVar15 + 0x19) == '\0') {
          plVar5 = (longlong *)plVar15[2];
          if (*(char *)((longlong)plVar5 + 0x19) == '\0') {
            cVar10 = *(char *)(*plVar5 + 0x19);
            plVar15 = plVar5;
            plVar5 = (longlong *)*plVar5;
            while (cVar10 == '\0') {
              cVar10 = *(char *)(*plVar5 + 0x19);
              plVar15 = plVar5;
              plVar5 = (longlong *)*plVar5;
            }
          }
          else {
            cVar10 = *(char *)(plVar15[1] + 0x19);
            plVar12 = (longlong *)plVar15[1];
            plVar5 = plVar15;
            while ((plVar15 = plVar12, cVar10 == '\0' && (plVar5 == (longlong *)plVar15[2]))) {
              cVar10 = *(char *)(plVar15[1] + 0x19);
              plVar12 = (longlong *)plVar15[1];
              plVar5 = plVar15;
            }
          }
        }
      }
    } while (plVar15 != DAT_1802b21a0);
  }
  FUN_1801e5770(&DAT_1802b2178);
  return;
}

