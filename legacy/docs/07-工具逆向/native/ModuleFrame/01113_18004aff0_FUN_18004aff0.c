
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_18004aff0(longlong param_1,longlong *param_2,undefined8 param_3,LARGE_INTEGER param_4,
                 HANDLE param_5,int *param_6,int param_7,int *param_8,char param_9,
                 undefined4 param_10)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  double dVar4;
  int *piVar5;
  longlong lVar6;
  char cVar7;
  BOOL BVar8;
  DWORD DVar9;
  uint uVar10;
  int iVar11;
  undefined8 uVar12;
  void *_Dst;
  longlong *plVar13;
  char *pcVar14;
  undefined8 *puVar15;
  undefined8 *puVar16;
  ulonglong uVar17;
  ulonglong uVar18;
  ulonglong uVar19;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  undefined4 uVar20;
  undefined4 extraout_XMM0_Da_01;
  undefined1 auStack_ae8 [32];
  undefined8 *local_ac8;
  char *local_ac0;
  undefined8 *local_ab8;
  undefined8 *local_ab0;
  double local_aa8;
  int *local_a98;
  longlong *local_a90;
  undefined4 local_a88 [2];
  int *local_a80;
  LARGE_INTEGER local_a78;
  LARGE_INTEGER local_a70;
  undefined4 local_a64;
  longlong local_a60;
  LARGE_INTEGER local_a58;
  void *local_a50;
  HANDLE local_a48;
  int *local_a40;
  LARGE_INTEGER local_a38;
  LARGE_INTEGER local_a30;
  longlong local_a28;
  undefined8 local_a20;
  longlong *local_a18;
  undefined8 local_a10;
  char local_a08;
  undefined7 uStack_a07;
  undefined8 local_9f8;
  ulonglong local_9f0;
  undefined1 local_9e8;
  undefined7 uStack_9e7;
  undefined8 local_9d8;
  ulonglong local_9d0;
  undefined2 local_9c8;
  undefined6 uStack_9c6;
  undefined8 local_9b8;
  ulonglong local_9b0;
  undefined1 local_9a8;
  undefined7 uStack_9a7;
  undefined8 local_998;
  ulonglong local_990;
  undefined1 local_988;
  undefined7 uStack_987;
  undefined8 local_978;
  ulonglong local_970;
  undefined1 local_968;
  undefined7 uStack_967;
  undefined8 local_958;
  ulonglong local_950;
  undefined1 local_948;
  undefined7 uStack_947;
  undefined8 local_938;
  ulonglong local_930;
  void *local_928 [3];
  ulonglong local_910;
  void *local_908 [3];
  ulonglong local_8f0;
  void *local_8e8 [3];
  ulonglong local_8d0;
  void *local_8c8 [3];
  ulonglong local_8b0;
  void *local_8a8 [3];
  ulonglong local_890;
  void *local_888 [3];
  ulonglong local_870;
  char local_868 [1024];
  wchar_t local_468;
  undefined1 local_466 [1022];
  ulonglong local_68;
  
  local_a10 = 0xfffffffffffffffe;
  local_68 = DAT_1802a6230 ^ (ulonglong)auStack_ae8;
  local_a48 = param_5;
  local_a70.QuadPart = (LONGLONG)param_5;
  local_a40 = param_6;
  local_a98 = param_8;
  local_a64 = param_10;
  local_868[0] = '\0';
  local_a90 = param_2;
  local_a78 = param_4;
  local_a60 = param_1;
  local_a58 = param_4;
  local_a28 = param_1;
  local_a20 = param_3;
  local_a18 = param_2;
  memset(local_868 + 1,0,0x3ff);
  local_ac8 = (undefined8 *)FUN_18001ec50(*param_2,local_928);
  if (0xf < (ulonglong)local_ac8[3]) {
    local_ac8 = (undefined8 *)*local_ac8;
  }
  sprintf_s(local_868,0x400,"[Module(%d, %s)]: ");
  if (0xf < local_910) {
    operator_delete(local_928[0]);
  }
  uVar17 = 0;
  *param_8 = 0;
  uVar19 = 0;
  local_a50 = (void *)0x0;
  local_a80 = (int *)0x0;
  BVar8 = QueryPerformanceFrequency(&local_a30);
  piVar5 = (int *)0x0;
  if ((BVar8 != 0) && (BVar8 = QueryPerformanceCounter(&local_a38), piVar5 = (int *)0x0, BVar8 != 0)
     ) {
    piVar5 = (int *)(((double)local_a38.QuadPart / (double)local_a30.QuadPart) * DAT_18023a738);
    local_a80 = piVar5;
  }
  if ((((HANDLE)local_a58.QuadPart == (HANDLE)0x0) || (param_5 == (HANDLE)0x0)) ||
     (param_6 == (int *)0x0)) {
    cVar7 = FUN_18001dbc0(4);
    if (cVar7 != '\0') {
      uVar12 = FUN_18001db50();
      local_ac0 = local_868;
      local_ac8 = (undefined8 *)CONCAT44(local_ac8._4_4_,0x99a);
      FUN_180015b40(uVar12,4,"[%s@%d] %s Invalid parameters","CControlDelegate::SaveModuleData");
    }
    *param_8 = -0x1fffffff;
    uVar19 = uVar17;
  }
  else {
    DVar9 = WaitForSingleObject(param_5,0);
    if (((DVar9 & 0xffffff7f) == 0) ||
       ((uVar20 = extraout_XMM0_Da, DVar9 != 0x102 &&
        (DVar9 = GetLastError(), uVar20 = extraout_XMM0_Da_00, DVar9 == 0)))) {
      cVar7 = FUN_18001dbc0(2);
      uVar19 = uVar17;
      if (cVar7 != '\0') {
        uVar12 = FUN_18001db50();
        local_ac0 = local_868;
        local_ac8 = (undefined8 *)CONCAT44(local_ac8._4_4_,0x9a1);
        FUN_180015b40(uVar12,2,"[%s@%d] %s Detect save error, break save module data operation",
                      "CControlDelegate::SaveModuleData");
      }
    }
    else {
      local_a88[0] = 0xffffffff;
      cVar7 = FUN_180069b00(uVar20,*(undefined4 *)(*param_2 + 0x2c),local_a88);
      if (cVar7 == '\0') {
        cVar7 = FUN_18001dbc0(4);
        if (cVar7 != '\0') {
          uVar12 = FUN_18001db50();
          local_ab8 = (undefined8 *)CONCAT44(local_ab8._4_4_,local_a88[0]);
          local_ac0 = local_868;
          local_ac8 = (undefined8 *)CONCAT44(local_ac8._4_4_,0x9a9);
          FUN_180015b40(uVar12,4,
                        "[%s@%d] %s Subscrible module[%d], but the connection does not exist",
                        "CControlDelegate::SaveModuleData");
        }
        *param_8 = -0x1ffffcd3;
        uVar19 = 0xe000032d;
        goto LAB_18004bd2a;
      }
      _Dst = operator_new(0x611a8);
      local_a50 = _Dst;
      memset(_Dst,0,0x611a8);
      if (*(longlong *)(param_1 + 0x38) != 0) {
        plVar13 = (longlong *)(param_1 + 0x28);
        if (0xf < *(ulonglong *)(param_1 + 0x40)) {
          plVar13 = (longlong *)*plVar13;
        }
        *(longlong **)((longlong)_Dst + 0x610d8) = plVar13;
      }
      lVar6 = *local_a90;
      if (*(longlong *)(lVar6 + 0x128) == 0) {
        FUN_1800b9530(lVar6,_Dst);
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
        plVar13 = DAT_1802b2240;
        lVar6 = DAT_1802b2238;
        if (DAT_1802b2240 != (longlong *)0x0) {
          LOCK();
          *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
          UNLOCK();
        }
        if (lVar6 == 0) {
          if (plVar13 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar13 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*plVar13)(plVar13);
              LOCK();
              piVar2 = (int *)((longlong)plVar13 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar13 + 8))(plVar13);
                uVar19 = uVar17;
              }
            }
          }
        }
        else {
          iVar11 = *(int *)(lVar6 + 0x40);
          if (plVar13 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar13 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*plVar13)(plVar13);
              LOCK();
              piVar2 = (int *)((longlong)plVar13 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar13 + 8))(plVar13);
              }
            }
          }
          if (iVar11 < 4) {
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
            local_ac0 = local_868;
            local_ac8 = (undefined8 *)CONCAT44(local_ac8._4_4_,0x9c4);
            FUN_180015b40(&DAT_1802b2230,3,
                          "[%s@%d] %s User implemented module is null, get cache data",
                          "CControlDelegate::SaveModuleData");
          }
        }
      }
      else {
        plVar13 = *(longlong **)(lVar6 + 0x128);
        if (plVar13 == (longlong *)0x0) {
          uVar19 = 0xe0000318;
        }
        else {
          local_a80 = (int *)(lVar6 + 0x140);
          LOCK();
          *local_a80 = *local_a80 + 1;
          UNLOCK();
          uVar10 = (**(code **)(*plVar13 + 0x28))(plVar13,_Dst);
          uVar19 = (ulonglong)uVar10;
          LOCK();
          *local_a80 = *local_a80 + -1;
          UNLOCK();
        }
        if ((((int)uVar19 != 0) && ((int)uVar19 != -0x1fffffe7)) &&
           (cVar7 = FUN_18001dbc0(4), cVar7 != '\0')) {
          local_ab8 = (undefined8 *)FUN_18008f870(local_8e8,uVar19);
          if (0xf < (ulonglong)local_ab8[3]) {
            local_ab8 = (undefined8 *)*local_ab8;
          }
          uVar12 = FUN_18001db50();
          local_ac0 = local_868;
          local_ac8 = (undefined8 *)CONCAT44(local_ac8._4_4_,0x9ce);
          FUN_180015b40(uVar12,4,
                        "[%s@%d] %s Call #SaveModuleData# data interface in user module, but it returns error, code=%s"
                        ,"CControlDelegate::SaveModuleData");
          if (0xf < local_8d0) {
            operator_delete(local_8e8[0]);
          }
        }
      }
      plVar13 = local_a90;
      pcVar14 = (char *)FUN_18001ecd0(*local_a90,&local_968);
      local_ac8 = (undefined8 *)FUN_18001ec50(*plVar13,&local_988);
      uVar20 = local_a64;
      lVar6 = *plVar13;
      local_ab0 = (undefined8 *)CONCAT44(local_ab0._4_4_,DAT_1802a66bc);
      local_ab8 = (undefined8 *)CONCAT44(local_ab8._4_4_,local_a64);
      local_ac0 = pcVar14;
      FUN_18004e300(DAT_1802a66bc,&local_a08,*(undefined4 *)(lVar6 + 0x28),
                    *(undefined4 *)(lVar6 + 0x2c));
      if (0xf < local_970) {
        operator_delete((void *)CONCAT71(uStack_987,local_988));
      }
      local_970 = 0xf;
      local_978 = 0;
      local_988 = 0;
      if (0xf < local_950) {
        operator_delete((void *)CONCAT71(uStack_967,local_968));
      }
      local_950 = 0xf;
      local_958 = 0;
      local_968 = 0;
      if (param_9 == '\0') {
        local_468 = L'\0';
        memset(local_466,0,0x3fe);
        pcVar14 = &local_a08;
        if (0xf < local_9f0) {
          pcVar14 = (char *)CONCAT71(uStack_a07,local_a08);
        }
        local_ac8 = (undefined8 *)FUN_18003ee00(local_a20);
        local_ac0 = pcVar14;
        _snwprintf_s(&local_468,0x200,0xffffffffffffffff,L"%s/%s");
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
        plVar13 = DAT_1802b2240;
        lVar6 = DAT_1802b2238;
        if (DAT_1802b2240 != (longlong *)0x0) {
          LOCK();
          *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
          UNLOCK();
        }
        if (lVar6 == 0) {
          if (plVar13 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar13 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*plVar13)(plVar13);
              LOCK();
              piVar2 = (int *)((longlong)plVar13 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar13 + 8))(plVar13);
              }
            }
          }
        }
        else {
          iVar11 = *(int *)(lVar6 + 0x40);
          if (plVar13 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar13 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*plVar13)(plVar13);
              LOCK();
              piVar2 = (int *)((longlong)plVar13 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar13 + 8))(plVar13);
              }
            }
          }
          if (iVar11 < 3) {
            puVar15 = (undefined8 *)FUN_1800dab80(local_8a8,&local_468);
            if (0xf < (ulonglong)puVar15[3]) {
              puVar15 = (undefined8 *)*puVar15;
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
            local_ac0 = local_868;
            local_ac8 = (undefined8 *)CONCAT44(local_ac8._4_4_,0x9e4);
            local_ab8 = puVar15;
            FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] %s Save module data, file path=%s",
                          "CControlDelegate::SaveModuleData");
            if (0xf < local_890) {
              operator_delete(local_8a8[0]);
            }
          }
        }
        local_9b0 = 7;
        local_9b8 = 0;
        local_9c8 = 0;
        uVar18 = uVar17;
        if (local_468 != L'\0') {
          uVar18 = 0xffffffffffffffff;
          do {
            uVar18 = uVar18 + 1;
          } while (*(short *)(local_466 + uVar18 * 2 + -2) != 0);
        }
        FUN_18003f2e0(&local_9c8,&local_468,uVar18);
        local_9d0 = 0xf;
        local_9d8 = 0;
        local_9e8 = 0;
        if (local_868[0] != '\0') {
          uVar18 = 0xffffffffffffffff;
          do {
            uVar17 = uVar18 + 1;
            lVar6 = uVar18 + 1;
            uVar18 = uVar17;
          } while (local_868[lVar6] != '\0');
        }
        FUN_180006300(&local_9e8,local_868,uVar17);
        if (_Dst == (void *)0x0) {
          iVar11 = -0x1fffffff;
        }
        else {
          iVar11 = FUN_18004f320(_Dst,&local_9c8,&local_9e8);
        }
        param_8 = local_a98;
        *local_a98 = iVar11;
        if (0xf < local_9d0) {
          operator_delete((void *)CONCAT71(uStack_9e7,local_9e8));
        }
        local_9d0 = 0xf;
        local_9d8 = 0;
        local_9e8 = 0;
        if (7 < local_9b0) {
          operator_delete((void *)CONCAT62(uStack_9c6,local_9c8));
        }
      }
      else {
        local_990 = 0xf;
        local_998 = 0;
        local_9a8 = 0;
        if (local_868[0] != '\0') {
          uVar18 = 0xffffffffffffffff;
          do {
            uVar17 = uVar18 + 1;
            lVar6 = uVar18 + 1;
            uVar18 = uVar17;
          } while (local_868[lVar6] != '\0');
        }
        FUN_180006300(&local_9a8,local_868,uVar17);
        local_ac8 = (undefined8 *)FUN_1800615c0(local_a60,uVar20);
        uVar10 = FUN_180050360(extraout_XMM0_Da_01,_Dst,&local_a08,&local_9a8);
        if (0xf < local_990) {
          operator_delete((void *)CONCAT71(uStack_9a7,local_9a8));
        }
        param_8 = local_a98;
        if (uVar10 != 0) {
          cVar7 = FUN_18001dbc0(4);
          if (cVar7 != '\0') {
            puVar15 = (undefined8 *)FUN_18008f870(local_888,uVar10);
            if (0xf < (ulonglong)puVar15[3]) {
              puVar15 = (undefined8 *)*puVar15;
            }
            uVar12 = FUN_18001db50();
            local_ac0 = local_868;
            local_ac8 = (undefined8 *)CONCAT44(local_ac8._4_4_,0x9da);
            local_ab8 = puVar15;
            FUN_180015b40(uVar12,4,"[%s@%d] %s WriteModuleDataToCache fail, returns error, code=%s",
                          "CControlDelegate::SaveModuleData");
            if (0xf < local_870) {
              operator_delete(local_888[0]);
            }
          }
          param_8 = local_a98;
          if ((int)uVar19 == 0) {
            uVar19 = (ulonglong)uVar10;
          }
        }
      }
      if ((*param_8 == 0) && (*(longlong *)((longlong)_Dst + 0x61118) != 0)) {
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
        plVar13 = DAT_1802b2240;
        lVar6 = DAT_1802b2238;
        if (DAT_1802b2240 != (longlong *)0x0) {
          LOCK();
          *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
          UNLOCK();
        }
        if (lVar6 == 0) {
          if (plVar13 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar13 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*plVar13)(plVar13);
              LOCK();
              piVar2 = (int *)((longlong)plVar13 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar13 + 8))(plVar13);
              }
            }
          }
        }
        else {
          iVar11 = *(int *)(lVar6 + 0x40);
          if (plVar13 != (longlong *)0x0) {
            LOCK();
            plVar1 = plVar13 + 1;
            *(int *)plVar1 = (int)*plVar1 + -1;
            UNLOCK();
            if ((int)*plVar1 == 0) {
              (**(code **)*plVar13)(plVar13);
              LOCK();
              piVar2 = (int *)((longlong)plVar13 + 0xc);
              *piVar2 = *piVar2 + -1;
              UNLOCK();
              if (*piVar2 == 0) {
                (**(code **)(*plVar13 + 8))(plVar13);
              }
            }
          }
          param_8 = local_a98;
          if (iVar11 < 3) {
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
            local_ac0 = local_868;
            local_ac8 = (undefined8 *)CONCAT44(local_ac8._4_4_,0x9f4);
            FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] %s Notify saving module data has finished",
                          "CControlDelegate::SaveModuleData");
            param_8 = local_a98;
          }
        }
        (**(code **)((longlong)_Dst + 0x61118))(*(undefined8 *)((longlong)_Dst + 0x61120));
      }
      if (0xf < local_9f0) {
        operator_delete((void *)CONCAT71(uStack_a07,local_a08));
      }
      param_5 = local_a48;
      local_9f0 = 0xf;
      local_9f8 = 0;
      local_a08 = '\0';
      param_2 = local_a90;
      if (_Dst != (void *)0x0) {
        operator_delete(_Dst);
        param_2 = local_a90;
      }
    }
    if ((*param_8 == 0) || (*param_8 == -0x1fffffe7)) goto LAB_18004bd3d;
  }
LAB_18004bd2a:
  BVar8 = SetEvent(param_5);
  if (BVar8 == 0) {
    GetLastError();
  }
LAB_18004bd3d:
  LOCK();
  iVar11 = *local_a40;
  *local_a40 = *local_a40 + 1;
  UNLOCK();
  if ((iVar11 + 1 == param_7) && (BVar8 = SetEvent((HANDLE)local_a58), BVar8 == 0)) {
    GetLastError();
  }
  cVar7 = FUN_18001dbc0(2);
  if (cVar7 != '\0') {
    puVar15 = (undefined8 *)FUN_18008f870(local_908,uVar19);
    puVar16 = (undefined8 *)FUN_18008f870(&local_948,*param_8);
    BVar8 = QueryPerformanceFrequency(&local_a78);
    dVar4 = 0.0;
    if ((BVar8 != 0) && (BVar8 = QueryPerformanceCounter(&local_a70), dVar4 = 0.0, BVar8 != 0)) {
      dVar4 = ((double)local_a70.QuadPart / (double)local_a78.QuadPart) * DAT_18023a738;
    }
    if (0xf < (ulonglong)puVar15[3]) {
      puVar15 = (undefined8 *)*puVar15;
    }
    if (0xf < (ulonglong)puVar16[3]) {
      puVar16 = (undefined8 *)*puVar16;
    }
    uVar12 = FUN_18001db50();
    local_ac0 = local_868;
    local_ac8 = (undefined8 *)CONCAT44(local_ac8._4_4_,0xa09);
    local_ab8 = puVar16;
    local_ab0 = puVar15;
    local_aa8 = dVar4 - (double)piVar5;
    FUN_180015b40(uVar12,2,
                  "[%s@%d] %s Save module data finished, error code=[frame=%s, module=%s], use time[%.3fms]"
                  ,"CControlDelegate::SaveModuleData");
    if (0xf < local_930) {
      operator_delete((void *)CONCAT71(uStack_947,local_948));
    }
    local_930 = 0xf;
    local_938 = 0;
    local_948 = 0;
    param_8 = local_a98;
    if (0xf < local_8f0) {
      operator_delete(local_908[0]);
      param_8 = local_a98;
    }
  }
  uVar12 = FUN_18001ec90(*param_2,local_8c8);
  FUN_18004ee90(local_a60,uVar12,*(undefined4 *)(*param_2 + 0x2c),uVar19);
  if (0xf < local_8b0) {
    operator_delete(local_8c8[0]);
  }
  iVar11 = *param_8;
  plVar13 = (longlong *)param_2[1];
  if (plVar13 != (longlong *)0x0) {
    LOCK();
    plVar1 = plVar13 + 1;
    lVar6 = *plVar1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)lVar6 == 1) {
      (**(code **)*plVar13)(plVar13);
      LOCK();
      piVar5 = (int *)((longlong)plVar13 + 0xc);
      iVar3 = *piVar5;
      *piVar5 = *piVar5 + -1;
      UNLOCK();
      if (iVar3 == 1) {
        (**(code **)(*plVar13 + 8))(plVar13);
      }
    }
  }
  return iVar11;
}

