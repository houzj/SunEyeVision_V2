
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_1801175c0(undefined8 param_1,longlong *param_2)

{
  longlong *plVar1;
  int *piVar2;
  longlong *plVar3;
  ulonglong *puVar4;
  ulonglong *puVar5;
  char cVar6;
  int iVar7;
  wchar_t *pwVar8;
  undefined8 uVar9;
  ulonglong *puVar10;
  wchar_t *pwVar11;
  ulonglong *puVar12;
  longlong lVar13;
  undefined4 uVar14;
  undefined1 auStack_548 [32];
  undefined2 *local_528;
  wchar_t *local_520;
  ulonglong *local_518;
  ulonglong *local_508;
  ulonglong *puStack_500;
  undefined8 local_4f8;
  longlong *local_4f0;
  undefined8 local_4e8;
  undefined2 local_4e0;
  undefined6 uStack_4de;
  undefined8 local_4d0;
  ulonglong local_4c8;
  undefined2 local_4c0;
  undefined6 uStack_4be;
  undefined8 local_4b0;
  ulonglong local_4a8;
  undefined2 local_4a0;
  undefined6 uStack_49e;
  undefined8 local_490;
  ulonglong local_488;
  void *local_480 [3];
  ulonglong local_468;
  void *local_460 [3];
  ulonglong local_448;
  wchar_t local_438;
  undefined1 local_436 [1022];
  ulonglong local_38;
  
  local_4e8 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_548;
  local_4f0 = param_2;
  if (*param_2 == 0) {
    plVar3 = (longlong *)param_2[1];
    if (plVar3 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar3 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar3)(plVar3);
        LOCK();
        piVar2 = (int *)((longlong)plVar3 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar3 + 8))(plVar3);
        }
      }
    }
    iVar7 = -0x1fffffff;
  }
  else {
    local_4a8 = 7;
    lVar13 = 0;
    local_4b0 = 0;
    local_4c0 = 0;
    FUN_18003f2e0(&local_4c0,L"IMVSLoopControl",0xf);
    if ((DAT_1802b3fd8 & 1) == 0) {
      DAT_1802b3fd8 = DAT_1802b3fd8 | 1;
      FUN_1800c2e00();
      atexit((_func_5014 *)&LAB_180203390);
    }
    FUN_1800c4210(&DAT_1802b3fe0,&local_4e0,&local_4c0);
    if (7 < local_4a8) {
      operator_delete((void *)CONCAT62(uStack_4be,local_4c0));
    }
    local_438 = L'\0';
    memset(local_436,0,0x3fe);
    local_528 = &local_4e0;
    if (7 < local_4c8) {
      local_528 = (undefined2 *)CONCAT62(uStack_4de,local_4e0);
    }
    local_520 = L"IMVSLoopControlAlgorithm";
    _snwprintf_s(&local_438,0x200,0xffffffffffffffff,L"%s/%s.xml");
    local_508 = (ulonglong *)0x0;
    puStack_500 = (ulonglong *)0x0;
    local_4f8 = 0;
    local_488 = 7;
    local_490 = 0;
    local_4a0 = 0;
    if (local_438 != L'\0') {
      lVar13 = -1;
      do {
        lVar13 = lVar13 + 1;
      } while (*(short *)(local_436 + lVar13 * 2 + -2) != 0);
    }
    uVar14 = FUN_18003f2e0(&local_4a0,&local_438,lVar13);
    iVar7 = FUN_1800e6040(uVar14,&local_4a0,&local_508);
    if (7 < local_488) {
      operator_delete((void *)CONCAT62(uStack_49e,local_4a0));
    }
    puVar5 = puStack_500;
    puVar4 = local_508;
    if (iVar7 == 0) {
      if (local_508 != puStack_500) {
        puVar12 = local_508 + 4;
        do {
          puVar10 = puVar12;
          if (0xf < puVar12[3]) {
            puVar10 = (ulonglong *)*puVar12;
          }
          pwVar8 = (wchar_t *)(puVar12 + -4);
          pwVar11 = pwVar8;
          if (0xf < puVar12[-1]) {
            pwVar11 = *(wchar_t **)pwVar8;
          }
          iVar7 = FUN_1800ad890(*param_2,pwVar11,puVar10,(int)puVar12[2]);
          if (iVar7 == 0) {
            cVar6 = FUN_18001dbc0(1);
            if (cVar6 != '\0') {
              puVar10 = puVar12;
              if (0xf < puVar12[3]) {
                puVar10 = (ulonglong *)*puVar12;
              }
              if (0xf < puVar12[-1]) {
                pwVar8 = *(wchar_t **)pwVar8;
              }
              uVar9 = FUN_18001db50();
              local_528 = (undefined2 *)CONCAT44(local_528._4_4_,0xb83);
              local_520 = pwVar8;
              local_518 = puVar10;
              FUN_180015b40(uVar9,1,"[%s@%d] Set %s = %s","CTopoDataMgr::InitLoopDefaultParam");
            }
          }
          else {
            cVar6 = FUN_18001dbc0(4);
            if (cVar6 != '\0') {
              puVar10 = (ulonglong *)FUN_18008f870(local_460,iVar7);
              if (0xf < puVar10[3]) {
                puVar10 = (ulonglong *)*puVar10;
              }
              if (0xf < puVar12[-1]) {
                pwVar8 = *(wchar_t **)pwVar8;
              }
              uVar9 = FUN_18001db50();
              local_528 = (undefined2 *)CONCAT44(local_528._4_4_,0xb7f);
              local_520 = pwVar8;
              local_518 = puVar10;
              FUN_180015b40(uVar9,4,"[%s@%d] SetParam failed, param name=%s, error code=%s",
                            "CTopoDataMgr::InitLoopDefaultParam");
              if (0xf < local_448) {
                operator_delete(local_460[0]);
              }
            }
          }
          puVar10 = puVar12 + 4;
          puVar12 = puVar12 + 8;
        } while (puVar10 != puVar5);
      }
      if (puVar4 != (ulonglong *)0x0) {
        if (puVar4 != puVar5) {
          puVar12 = puVar4 + 7;
          do {
            if (0xf < *puVar12) {
              operator_delete((void *)puVar12[-3]);
            }
            *puVar12 = 0xf;
            puVar12[-1] = 0;
            *(undefined1 *)(puVar12 + -3) = 0;
            if (0xf < puVar12[-4]) {
              operator_delete((void *)puVar12[-7]);
            }
            puVar12[-4] = 0xf;
            puVar12[-5] = 0;
            *(undefined1 *)(puVar12 + -7) = 0;
            puVar10 = puVar12 + 1;
            puVar12 = puVar12 + 8;
          } while (puVar10 != puVar5);
        }
        operator_delete(puVar4);
      }
      if (7 < local_4c8) {
        operator_delete((void *)CONCAT62(uStack_4de,local_4e0));
      }
      local_4c8 = 7;
      local_4d0 = 0;
      local_4e0 = 0;
      plVar3 = (longlong *)param_2[1];
      if (plVar3 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar3 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar3)(plVar3);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar3 + 8))(plVar3);
          }
        }
      }
      iVar7 = 0;
    }
    else {
      cVar6 = FUN_18001dbc0(4);
      if (cVar6 != '\0') {
        pwVar8 = (wchar_t *)FUN_18008f870(local_480,iVar7);
        if (0xf < *(ulonglong *)(pwVar8 + 0xc)) {
          pwVar8 = *(wchar_t **)pwVar8;
        }
        uVar9 = FUN_18001db50();
        local_528 = (undefined2 *)CONCAT44(local_528._4_4_,0xb76);
        local_520 = pwVar8;
        FUN_180015b40(uVar9,4,"[%s@%d] Read loop default parameters failed, error code=%s",
                      "CTopoDataMgr::InitLoopDefaultParam");
        if (0xf < local_468) {
          operator_delete(local_480[0]);
        }
      }
      puVar5 = puStack_500;
      puVar4 = local_508;
      if (local_508 != (ulonglong *)0x0) {
        if (local_508 != puStack_500) {
          puVar12 = local_508 + 7;
          do {
            if (0xf < *puVar12) {
              operator_delete((void *)puVar12[-3]);
            }
            *puVar12 = 0xf;
            puVar12[-1] = 0;
            *(undefined1 *)(puVar12 + -3) = 0;
            if (0xf < puVar12[-4]) {
              operator_delete((void *)puVar12[-7]);
            }
            puVar12[-4] = 0xf;
            puVar12[-5] = 0;
            *(undefined1 *)(puVar12 + -7) = 0;
            puVar10 = puVar12 + 1;
            puVar12 = puVar12 + 8;
          } while (puVar10 != puVar5);
        }
        operator_delete(puVar4);
      }
      if (7 < local_4c8) {
        operator_delete((void *)CONCAT62(uStack_4de,local_4e0));
      }
      local_4c8 = 7;
      local_4d0 = 0;
      local_4e0 = 0;
      plVar3 = (longlong *)param_2[1];
      if (plVar3 != (longlong *)0x0) {
        LOCK();
        plVar1 = plVar3 + 1;
        *(int *)plVar1 = (int)*plVar1 + -1;
        UNLOCK();
        if ((int)*plVar1 == 0) {
          (**(code **)*plVar3)(plVar3);
          LOCK();
          piVar2 = (int *)((longlong)plVar3 + 0xc);
          *piVar2 = *piVar2 + -1;
          UNLOCK();
          if (*piVar2 == 0) {
            (**(code **)(*plVar3 + 8))(plVar3);
          }
        }
      }
    }
  }
  return iVar7;
}

