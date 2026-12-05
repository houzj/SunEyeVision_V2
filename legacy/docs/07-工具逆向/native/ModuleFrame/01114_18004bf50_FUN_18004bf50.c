
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x00018004c239) */
/* WARNING: Removing unreachable block (ram,0x00018004c244) */
/* WARNING: Removing unreachable block (ram,0x00018004c257) */
/* WARNING: Removing unreachable block (ram,0x00018004ca86) */
/* WARNING: Removing unreachable block (ram,0x00018004ca91) */
/* WARNING: Removing unreachable block (ram,0x00018004caa4) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_18004bf50(LARGE_INTEGER param_1,longlong *param_2,undefined8 param_3,LARGE_INTEGER param_4,
                 HANDLE param_5,int *param_6,int param_7,int *param_8,int param_9)

{
  int iVar1;
  int iVar2;
  longlong *plVar3;
  double dVar4;
  double dVar5;
  longlong lVar6;
  char cVar7;
  int iVar8;
  BOOL BVar9;
  longlong *plVar10;
  LARGE_INTEGER LVar11;
  undefined8 uVar12;
  undefined8 *puVar13;
  undefined8 *puVar14;
  longlong lVar15;
  int *piVar16;
  longlong lVar17;
  longlong lVar18;
  undefined4 extraout_XMM0_Da;
  undefined4 uVar19;
  undefined4 uVar20;
  undefined1 auStack_638 [32];
  longlong *local_618;
  longlong *local_610;
  undefined8 *local_608;
  undefined8 *local_600;
  int local_5f8;
  LARGE_INTEGER local_5f0;
  int *local_5e8;
  int local_5e0;
  LARGE_INTEGER local_5d8;
  LARGE_INTEGER local_5d0;
  LARGE_INTEGER local_5c8;
  int *local_5c0;
  LARGE_INTEGER local_5b8;
  longlong *local_5b0;
  LARGE_INTEGER local_5a8;
  HANDLE local_5a0;
  longlong local_598;
  longlong lStack_590;
  longlong local_588;
  longlong lStack_580;
  int *local_578;
  longlong *local_570;
  undefined8 local_568;
  longlong local_560 [2];
  undefined8 local_550;
  ulonglong local_548;
  undefined1 local_540;
  undefined7 uStack_53f;
  undefined8 local_530;
  ulonglong local_528;
  undefined1 local_520;
  undefined7 uStack_51f;
  undefined8 local_510;
  ulonglong local_508;
  void *local_500 [3];
  ulonglong local_4e8;
  void *local_4e0 [3];
  ulonglong local_4c8;
  void *local_4c0 [3];
  ulonglong local_4a8;
  void *local_4a0 [3];
  ulonglong local_488;
  undefined8 local_478;
  ulonglong local_78;
  
  local_568 = 0xfffffffffffffffe;
  local_78 = DAT_1802a6230 ^ (ulonglong)auStack_638;
  local_5a0 = param_5;
  local_5c0 = param_6;
  local_5e8 = param_8;
  local_5e0 = param_9;
  local_478._0_1_ = '\0';
  local_5f0 = param_1;
  local_5d0 = param_1;
  local_5b8 = param_4;
  local_5b0 = param_2;
  local_5a8 = param_4;
  local_570 = param_2;
  memset((void *)((longlong)&local_478 + 1),0,0x3ff);
  plVar10 = (longlong *)FUN_18001ec90(*param_2,local_4a0);
  local_618 = (longlong *)FUN_18001ec50(*param_2,&local_540);
  if (0xf < (ulonglong)plVar10[3]) {
    plVar10 = (longlong *)*plVar10;
  }
  if (0xf < (ulonglong)local_618[3]) {
    local_618 = (longlong *)*local_618;
  }
  local_610 = plVar10;
  sprintf_s((char *)&local_478,0x400,"[Module(%d, %s, %s)]: ");
  if (0xf < local_528) {
    operator_delete((void *)CONCAT71(uStack_53f,local_540));
  }
  local_528 = 0xf;
  lVar15 = 0;
  local_530 = 0;
  local_540 = 0;
  if (0xf < local_488) {
    operator_delete(local_4a0[0]);
  }
  *param_8 = 0;
  local_5f8 = 0;
  local_5d8.QuadPart = 0;
  if ((((HANDLE)local_5b8.QuadPart == (HANDLE)0x0) || (param_5 == (HANDLE)0x0)) ||
     (local_5c0 == (int *)0x0)) {
    cVar7 = FUN_18001dbc0(4);
    if (cVar7 != '\0') {
      uVar12 = FUN_18001db50();
      local_610 = &local_478;
      local_618 = (longlong *)CONCAT44(local_618._4_4_,0xa20);
      FUN_180015b40(uVar12,4,"[%s@%d] %s Invalid parameters","CControlDelegate::LoadModuleData");
    }
    *param_8 = -0x1fffffff;
  }
  else {
    LVar11 = (LARGE_INTEGER)operator_new(0x61198);
    local_5d8 = LVar11;
    memset((void *)LVar11,0,0x61198);
    if (*(longlong *)(param_1.QuadPart + 0x38) == 0) {
      if ((DAT_1802b4580 & 1) == 0) {
        DAT_1802b4580 = DAT_1802b4580 | 1;
        DAT_1802b45a0 = 0xf;
        _DAT_1802b4598 = 0;
        DAT_1802b4588._0_1_ = 0;
        FUN_180006300(&DAT_1802b4588,&DAT_18021cf35,0);
        atexit(FUN_180203600);
      }
      puVar13 = &DAT_1802b4588;
      if (0xf < DAT_1802b45a0) {
        puVar13 = (undefined8 *)CONCAT71(DAT_1802b4588._1_7_,(undefined1)DAT_1802b4588);
      }
      *(undefined8 **)(LVar11.QuadPart + 0x610d8) = puVar13;
    }
    else {
      plVar10 = (longlong *)(param_1.QuadPart + 0x28);
      if (0xf < *(ulonglong *)(param_1.QuadPart + 0x40)) {
        plVar10 = (longlong *)*plVar10;
      }
      *(longlong **)(LVar11.QuadPart + 0x610d8) = plVar10;
    }
    local_548 = 0xf;
    local_550 = 0;
    local_560[0]._0_1_ = 0;
    lVar18 = lVar15;
    if ((char)local_478 != '\0') {
      lVar17 = -1;
      do {
        lVar6 = lVar17 + 1;
        lVar18 = lVar17 + 1;
        lVar17 = lVar17 + 1;
      } while (*(char *)((longlong)&local_478 + lVar6) != '\0');
    }
    FUN_180006300(local_560,&local_478,lVar18);
    lStack_590 = param_2[1];
    local_598 = *param_2;
    if (lStack_590 != 0) {
      LOCK();
      *(int *)(lStack_590 + 8) = *(int *)(lStack_590 + 8) + 1;
      UNLOCK();
    }
    iVar8 = local_5e0;
    local_610 = (longlong *)FUN_1800615c0(local_5f0.QuadPart);
    local_608 = (undefined8 *)CONCAT44(local_608._4_4_,iVar8);
    local_618 = local_560;
    iVar8 = FUN_180054c80(extraout_XMM0_Da,&local_598,param_3,LVar11.QuadPart);
    piVar16 = local_5e8;
    *local_5e8 = iVar8;
    if (0xf < local_548) {
      operator_delete((void *)CONCAT71(local_560[0]._1_7_,(undefined1)local_560[0]));
    }
    plVar10 = local_5b0;
    if (*piVar16 == 0) {
      if (*(longlong *)(*local_5b0 + 0x128) == 0) {
        FUN_1800b9340(*local_5b0,LVar11.QuadPart);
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
        lVar18 = DAT_1802b2238;
        if (DAT_1802b2240 != (longlong *)0x0) {
          LOCK();
          *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
          UNLOCK();
        }
        if (lVar18 == 0) {
          if (plVar10 != (longlong *)0x0) {
            LOCK();
            plVar3 = plVar10 + 1;
            lVar18 = *plVar3;
            *(int *)plVar3 = (int)*plVar3 + -1;
            UNLOCK();
            if ((int)lVar18 == 1) {
              (**(code **)*plVar10)(plVar10);
              LOCK();
              piVar16 = (int *)((longlong)plVar10 + 0xc);
              iVar8 = *piVar16;
              *piVar16 = *piVar16 + -1;
              UNLOCK();
              if (iVar8 == 1) {
                (**(code **)(*plVar10 + 8))(plVar10);
              }
            }
          }
        }
        else {
          iVar8 = *(int *)(lVar18 + 0x40);
          if (plVar10 != (longlong *)0x0) {
            LOCK();
            plVar3 = plVar10 + 1;
            lVar18 = *plVar3;
            *(int *)plVar3 = (int)*plVar3 + -1;
            UNLOCK();
            if ((int)lVar18 == 1) {
              (**(code **)*plVar10)(plVar10);
              LOCK();
              piVar16 = (int *)((longlong)plVar10 + 0xc);
              iVar2 = *piVar16;
              *piVar16 = *piVar16 + -1;
              UNLOCK();
              if (iVar2 == 1) {
                (**(code **)(*plVar10 + 8))(plVar10);
              }
            }
          }
          if (iVar8 < 4) {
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
            local_610 = &local_478;
            local_618 = (longlong *)CONCAT44(local_618._4_4_,0xa47);
            FUN_180015b40(&DAT_1802b2230,3,
                          "[%s@%d] %s User implemented module is null, cache the data",
                          "CControlDelegate::LoadModuleData");
          }
        }
      }
      else {
        dVar5 = 0.0;
        BVar9 = QueryPerformanceFrequency(&local_5c8);
        if ((BVar9 == 0) || (BVar9 = QueryPerformanceCounter(&local_5d8), BVar9 == 0)) {
          uVar19 = SUB84(DAT_18023a738,0);
          uVar20 = (undefined4)((ulonglong)DAT_18023a738 >> 0x20);
        }
        else {
          uVar19 = SUB84(DAT_18023a738,0);
          uVar20 = (undefined4)((ulonglong)DAT_18023a738 >> 0x20);
          dVar5 = ((double)local_5d8.QuadPart / (double)local_5c8.QuadPart) * DAT_18023a738;
        }
        plVar3 = *(longlong **)(*plVar10 + 0x128);
        if (plVar3 == (longlong *)0x0) {
          local_5f8 = -0x1ffffce8;
        }
        else {
          local_578 = (int *)(*plVar10 + 0x140);
          LOCK();
          *local_578 = *local_578 + 1;
          UNLOCK();
          local_5f8 = (**(code **)(*plVar3 + 0x30))(plVar3,LVar11.QuadPart);
          LOCK();
          *local_578 = *local_578 + -1;
          UNLOCK();
        }
        iVar8 = local_5f8;
        BVar9 = QueryPerformanceFrequency(&local_5d0);
        dVar4 = 0.0;
        if ((BVar9 != 0) && (BVar9 = QueryPerformanceCounter(&local_5a8), dVar4 = 0.0, BVar9 != 0))
        {
          dVar4 = ((double)local_5a8.QuadPart / (double)local_5d0.QuadPart) *
                  (double)CONCAT44(uVar20,uVar19);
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
        plVar10 = DAT_1802b2240;
        lVar18 = DAT_1802b2238;
        if (DAT_1802b2240 != (longlong *)0x0) {
          LOCK();
          *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
          UNLOCK();
        }
        if (lVar18 == 0) {
          if (plVar10 != (longlong *)0x0) {
            LOCK();
            plVar3 = plVar10 + 1;
            lVar18 = *plVar3;
            *(int *)plVar3 = (int)*plVar3 + -1;
            UNLOCK();
            if ((int)lVar18 == 1) {
              (**(code **)*plVar10)(plVar10);
              LOCK();
              piVar16 = (int *)((longlong)plVar10 + 0xc);
              iVar2 = *piVar16;
              *piVar16 = *piVar16 + -1;
              UNLOCK();
              if (iVar2 == 1) {
                (**(code **)(*plVar10 + 8))(plVar10);
              }
            }
          }
        }
        else {
          iVar2 = *(int *)(lVar18 + 0x40);
          if (plVar10 != (longlong *)0x0) {
            LOCK();
            plVar3 = plVar10 + 1;
            lVar18 = *plVar3;
            *(int *)plVar3 = (int)*plVar3 + -1;
            UNLOCK();
            if ((int)lVar18 == 1) {
              (**(code **)*plVar10)(plVar10);
              LOCK();
              piVar16 = (int *)((longlong)plVar10 + 0xc);
              iVar1 = *piVar16;
              *piVar16 = *piVar16 + -1;
              UNLOCK();
              if (iVar1 == 1) {
                (**(code **)(*plVar10 + 8))(plVar10);
              }
            }
          }
          if (iVar2 < 3) {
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
            local_608 = (undefined8 *)(dVar4 - dVar5);
            local_610 = &local_478;
            local_618 = (longlong *)CONCAT44(local_618._4_4_,0xa51);
            FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] %s LoadModuleData used %.3fms",
                          "CControlDelegate::LoadModuleData");
          }
        }
        if (((iVar8 != 0) && (iVar8 != -0x1fffffe7)) && (cVar7 = FUN_18001dbc0(4), cVar7 != '\0')) {
          puVar13 = (undefined8 *)FUN_18008f870(local_500,*local_5e8);
          if (0xf < (ulonglong)puVar13[3]) {
            puVar13 = (undefined8 *)*puVar13;
          }
          uVar12 = FUN_18001db50();
          local_610 = &local_478;
          local_618 = (longlong *)CONCAT44(local_618._4_4_,0xa58);
          local_608 = puVar13;
          FUN_180015b40(uVar12,4,
                        "[%s@%d] %s Call #LoadModuleData# data interface in user module, but it returns error, code=%s"
                        ,"CControlDelegate::LoadModuleData");
          if (0xf < local_4e8) {
            operator_delete(local_500[0]);
          }
        }
      }
    }
    else {
      cVar7 = FUN_18001dbc0(4);
      if (cVar7 != '\0') {
        uVar12 = FUN_18001db50();
        local_610 = &local_478;
        local_618 = (longlong *)CONCAT44(local_618._4_4_,0xa3d);
        FUN_180015b40(uVar12,4,"[%s@%d] %s Prepare module data failed",
                      "CControlDelegate::LoadModuleData");
      }
    }
    if ((void *)LVar11.QuadPart != (void *)0x0) {
      if ((*(int *)(LVar11.QuadPart + 0x58488) == 1) &&
         (iVar8 = *(int *)(LVar11.QuadPart + 0x58490), 0 < (longlong)iVar8)) {
        puVar13 = (undefined8 *)(LVar11.QuadPart + 0x585a0);
        do {
          if (0x7f < lVar15) break;
          operator_delete__((void *)*puVar13);
          lVar15 = lVar15 + 1;
          puVar13 = puVar13 + 0x23;
        } while (lVar15 < iVar8);
      }
      operator_delete((void *)LVar11);
    }
    piVar16 = local_5e8;
    if ((*local_5e8 == 0) || (param_5 = local_5a0, *local_5e8 == -0x1fffffe7)) goto LAB_18004c8df;
  }
  piVar16 = local_5e8;
  BVar9 = SetEvent(param_5);
  if (BVar9 == 0) {
    GetLastError();
  }
LAB_18004c8df:
  cVar7 = FUN_18001dbc0(2);
  iVar8 = local_5f8;
  if (cVar7 != '\0') {
    puVar13 = (undefined8 *)FUN_18008f870(local_4e0,local_5f8);
    puVar14 = (undefined8 *)FUN_18008f870(&local_520,*piVar16);
    if (0xf < (ulonglong)puVar13[3]) {
      puVar13 = (undefined8 *)*puVar13;
    }
    if (0xf < (ulonglong)puVar14[3]) {
      puVar14 = (undefined8 *)*puVar14;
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
    local_610 = &local_478;
    local_618 = (longlong *)CONCAT44(local_618._4_4_,0xa75);
    local_608 = puVar14;
    local_600 = puVar13;
    FUN_180015b40(&DAT_1802b2230,2,
                  "[%s@%d] %s Load module data finished, error code=[frame=%s, module=%s]",
                  "CControlDelegate::LoadModuleData");
    if (0xf < local_508) {
      operator_delete((void *)CONCAT71(uStack_51f,local_520));
    }
    local_508 = 0xf;
    local_510 = 0;
    local_520 = 0;
    if (0xf < local_4c8) {
      operator_delete(local_4e0[0]);
    }
  }
  plVar10 = local_5b0;
  uVar12 = FUN_18001ec90(*local_5b0,local_4c0);
  LVar11 = local_5f0;
  FUN_18004ed40(local_5f0.QuadPart,uVar12,*(undefined4 *)(*plVar10 + 0x2c),iVar8);
  if (0xf < local_4a8) {
    operator_delete(local_4c0[0]);
  }
  lStack_580 = plVar10[1];
  local_588 = *plVar10;
  if (lStack_580 != 0) {
    LOCK();
    *(int *)(lStack_580 + 8) = *(int *)(lStack_580 + 8) + 1;
    UNLOCK();
    LVar11 = local_5f0;
  }
  if ((local_5e0 == 0) || (local_5e0 == 5)) {
    lVar15 = LVar11.QuadPart + 0x60;
  }
  else if ((local_5e0 == 1) || (local_5e0 == 6)) {
    lVar15 = LVar11.QuadPart + 0x428;
  }
  else if ((local_5e0 == 3) || (local_5e0 == 8)) {
    lVar15 = LVar11.QuadPart + 0x560;
  }
  else {
    lVar15 = LVar11.QuadPart + 0x4a8;
  }
  FUN_1800656f0(LVar11.QuadPart,&local_588,lVar15,local_5e0);
  LOCK();
  iVar8 = *local_5c0;
  *local_5c0 = *local_5c0 + 1;
  UNLOCK();
  if ((iVar8 + 1 == param_7) && (BVar9 = SetEvent((HANDLE)local_5b8), BVar9 == 0)) {
    GetLastError();
  }
  iVar8 = *local_5e8;
  plVar10 = (longlong *)plVar10[1];
  if (plVar10 != (longlong *)0x0) {
    LOCK();
    plVar3 = plVar10 + 1;
    lVar15 = *plVar3;
    *(int *)plVar3 = (int)*plVar3 + -1;
    UNLOCK();
    if ((int)lVar15 == 1) {
      (**(code **)*plVar10)(plVar10);
      LOCK();
      piVar16 = (int *)((longlong)plVar10 + 0xc);
      iVar2 = *piVar16;
      *piVar16 = *piVar16 + -1;
      UNLOCK();
      if (iVar2 == 1) {
        (**(code **)(*plVar10 + 8))(plVar10);
      }
    }
  }
  return iVar8;
}

