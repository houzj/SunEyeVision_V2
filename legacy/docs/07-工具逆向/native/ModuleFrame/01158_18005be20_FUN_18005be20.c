
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_18005be20(undefined8 param_1,longlong *param_2,undefined8 param_3,HANDLE param_4,
                 HANDLE param_5,int *param_6,int param_7,int *param_8,char param_9,
                 undefined4 param_10)

{
  longlong *plVar1;
  int *piVar2;
  int iVar3;
  longlong *plVar4;
  longlong lVar5;
  char cVar6;
  DWORD DVar7;
  int iVar8;
  BOOL BVar9;
  undefined8 uVar10;
  void *_Dst;
  wchar_t *pwVar11;
  void *pvVar12;
  char *pcVar13;
  HANDLE hEvent;
  longlong lVar14;
  longlong lVar15;
  undefined4 extraout_XMM0_Da;
  undefined4 extraout_XMM0_Da_00;
  undefined4 uVar16;
  undefined4 extraout_XMM0_Da_01;
  undefined1 auStack_a08 [32];
  undefined8 *local_9e8;
  char *local_9e0;
  wchar_t *local_9d8;
  HANDLE local_9c8;
  undefined4 local_9c0 [2];
  int *local_9b8;
  undefined8 local_9b0;
  void *local_9a8;
  int *local_9a0;
  longlong *local_998;
  HANDLE local_990;
  undefined8 local_988;
  HANDLE local_980;
  undefined8 local_978;
  char local_970;
  undefined7 uStack_96f;
  undefined8 local_960;
  ulonglong local_958;
  undefined1 local_950;
  undefined7 uStack_94f;
  undefined8 local_940;
  ulonglong local_938;
  undefined1 local_930;
  undefined7 uStack_92f;
  undefined8 local_920;
  ulonglong local_918;
  undefined2 local_910;
  undefined6 uStack_90e;
  undefined8 local_900;
  ulonglong local_8f8;
  undefined1 local_8f0;
  undefined7 uStack_8ef;
  undefined8 local_8e0;
  ulonglong local_8d8;
  void *local_8d0 [3];
  ulonglong local_8b8;
  void *local_8b0 [3];
  ulonglong local_898;
  void *local_890 [3];
  ulonglong local_878;
  void *local_870 [3];
  ulonglong local_858;
  char local_848 [1024];
  wchar_t local_448;
  undefined1 local_446 [1022];
  ulonglong local_48;
  
  local_978 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_a08;
  local_980 = param_5;
  local_9b8 = param_6;
  local_9a0 = param_8;
  local_848[0] = '\0';
  local_9c8 = param_4;
  local_9b0 = param_1;
  local_998 = param_2;
  local_990 = param_4;
  local_988 = param_1;
  memset(local_848 + 1,0,0x3ff);
  local_9e8 = (undefined8 *)FUN_18001ec90(*param_2,local_8d0);
  if (0xf < (ulonglong)local_9e8[3]) {
    local_9e8 = (undefined8 *)*local_9e8;
  }
  sprintf_s(local_848,0x400,"[Group(%d, %s)]: ");
  if (0xf < local_8b8) {
    operator_delete(local_8d0[0]);
  }
  *param_8 = 0;
  local_9a8 = (void *)0x0;
  if (((param_4 == (HANDLE)0x0) || (param_5 == (HANDLE)0x0)) || (param_6 == (int *)0x0)) {
    cVar6 = FUN_18001dbc0(4);
    if (cVar6 != '\0') {
      uVar10 = FUN_18001db50();
      local_9e0 = local_848;
      local_9e8 = (undefined8 *)CONCAT44(local_9e8._4_4_,0x145d);
      FUN_180015b40(uVar10,4,"[%s@%d] %s Invalid parameters","CControlDelegate::SaveGroupData");
    }
    *param_8 = -0x1fffffff;
    hEvent = local_9c8;
  }
  else {
    DVar7 = WaitForSingleObject(param_5,0);
    if (((DVar7 & 0xffffff7f) == 0) ||
       ((uVar16 = extraout_XMM0_Da, DVar7 != 0x102 &&
        (DVar7 = GetLastError(), uVar16 = extraout_XMM0_Da_00, DVar7 == 0)))) {
      cVar6 = FUN_18001dbc0(2);
      hEvent = local_9c8;
      if (cVar6 != '\0') {
        uVar10 = FUN_18001db50();
        local_9e0 = local_848;
        local_9e8 = (undefined8 *)CONCAT44(local_9e8._4_4_,0x1464);
        FUN_180015b40(uVar10,2,"[%s@%d] %s Detect save error, break save loop data operation",
                      "CControlDelegate::SaveGroupData");
        hEvent = local_9c8;
      }
    }
    else {
      local_9c0[0] = 0xffffffff;
      cVar6 = FUN_180069b00(uVar16,*(undefined4 *)(*param_2 + 0x2c),local_9c0);
      if (cVar6 == '\0') {
        cVar6 = FUN_18001dbc0(4);
        if (cVar6 != '\0') {
          uVar10 = FUN_18001db50();
          local_9d8 = (wchar_t *)CONCAT44(local_9d8._4_4_,local_9c0[0]);
          local_9e0 = local_848;
          local_9e8 = (undefined8 *)CONCAT44(local_9e8._4_4_,0x146c);
          FUN_180015b40(uVar10,4,
                        "[%s@%d] %s Subscrible module[%d], but the connection does not exist",
                        "CControlDelegate::SaveGroupData");
        }
        *param_8 = -0x1ffffcd3;
        hEvent = local_9c8;
        goto LAB_18005c770;
      }
      _Dst = operator_new(0x611a8);
      local_9a8 = _Dst;
      memset(_Dst,0,0x611a8);
      iVar8 = FUN_1800a38a0(*param_2,_Dst);
      *param_8 = iVar8;
      if (iVar8 == 0) {
        local_9e8 = (undefined8 *)FUN_18001ecd0(*param_2,&local_8f0);
        local_9d8 = (wchar_t *)CONCAT44(local_9d8._4_4_,DAT_1802a66bc);
        local_9e0 = (char *)CONCAT44(local_9e0._4_4_,param_10);
        FUN_18004e580(DAT_1802a66bc,&local_970,*(undefined4 *)(*param_2 + 0x28),
                      *(undefined4 *)(*param_2 + 0x2c));
        if (0xf < local_8d8) {
          operator_delete((void *)CONCAT71(uStack_8ef,local_8f0));
        }
        local_8d8 = 0xf;
        local_8e0 = 0;
        local_8f0 = 0;
        if (param_9 == '\0') {
          local_448 = L'\0';
          memset(local_446,0,0x3fe);
          pcVar13 = &local_970;
          if (0xf < local_958) {
            pcVar13 = (char *)CONCAT71(uStack_96f,local_970);
          }
          local_9e8 = (undefined8 *)FUN_18003ee00(param_3);
          local_9e0 = pcVar13;
          _snwprintf_s(&local_448,0x200,0xffffffffffffffff,L"%s/%s");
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
          lVar14 = DAT_1802b2238;
          if (DAT_1802b2240 != (longlong *)0x0) {
            LOCK();
            *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
            UNLOCK();
          }
          if (lVar14 == 0) {
            if (plVar4 != (longlong *)0x0) {
              LOCK();
              plVar1 = plVar4 + 1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)*plVar1 == 0) {
                (**(code **)*plVar4)(plVar4);
                LOCK();
                piVar2 = (int *)((longlong)plVar4 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (*piVar2 == 0) {
                  (**(code **)(*plVar4 + 8))(plVar4);
                }
              }
            }
          }
          else {
            iVar8 = *(int *)(lVar14 + 0x40);
            if (plVar4 != (longlong *)0x0) {
              LOCK();
              plVar1 = plVar4 + 1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)*plVar1 == 0) {
                (**(code **)*plVar4)(plVar4);
                LOCK();
                piVar2 = (int *)((longlong)plVar4 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (*piVar2 == 0) {
                  (**(code **)(*plVar4 + 8))(plVar4);
                }
              }
            }
            if (iVar8 < 3) {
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
              local_9d8 = &local_448;
              local_9e0 = local_848;
              local_9e8 = (undefined8 *)CONCAT44(local_9e8._4_4_,0x1492);
              FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] %s Save Loop data, file path=%s",
                            "CControlDelegate::SaveGroupData");
            }
          }
          local_8f8 = 7;
          lVar15 = 0;
          local_900 = 0;
          local_910 = 0;
          lVar14 = lVar15;
          if (local_448 != L'\0') {
            lVar14 = -1;
            do {
              lVar14 = lVar14 + 1;
            } while (*(short *)(local_446 + lVar14 * 2 + -2) != 0);
          }
          FUN_18003f2e0(&local_910,&local_448,lVar14);
          local_938 = 0xf;
          local_940 = 0;
          local_950 = 0;
          if (local_848[0] != '\0') {
            lVar14 = -1;
            do {
              lVar15 = lVar14 + 1;
              lVar5 = lVar14 + 1;
              lVar14 = lVar15;
            } while (local_848[lVar5] != '\0');
          }
          FUN_180006300(&local_950,local_848,lVar15);
          if (_Dst == (void *)0x0) {
            iVar8 = -0x1fffffff;
          }
          else {
            iVar8 = FUN_18004f320(_Dst,&local_910,&local_950);
          }
          *param_8 = iVar8;
          if (0xf < local_938) {
            operator_delete((void *)CONCAT71(uStack_94f,local_950));
          }
          local_938 = 0xf;
          local_940 = 0;
          local_950 = 0;
          if (7 < local_8f8) {
            pvVar12 = (void *)CONCAT62(uStack_90e,local_910);
            goto LAB_18005c4c4;
          }
        }
        else {
          local_918 = 0xf;
          lVar14 = 0;
          local_920 = 0;
          local_930 = 0;
          if (local_848[0] != '\0') {
            lVar15 = -1;
            do {
              lVar14 = lVar15 + 1;
              lVar5 = lVar15 + 1;
              lVar15 = lVar14;
            } while (local_848[lVar5] != '\0');
          }
          FUN_180006300(&local_930,local_848,lVar14);
          local_9e8 = (undefined8 *)FUN_1800615c0(local_9b0,param_10);
          iVar8 = FUN_180050360(extraout_XMM0_Da_01,_Dst,&local_970,&local_930);
          *param_8 = iVar8;
          if (0xf < local_918) {
            pvVar12 = (void *)CONCAT71(uStack_92f,local_930);
LAB_18005c4c4:
            operator_delete(pvVar12);
          }
        }
        if (*(longlong *)((longlong)_Dst + 0x61118) != 0) {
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
          lVar14 = DAT_1802b2238;
          if (DAT_1802b2240 != (longlong *)0x0) {
            LOCK();
            *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
            UNLOCK();
          }
          if (lVar14 == 0) {
            if (plVar4 != (longlong *)0x0) {
              LOCK();
              plVar1 = plVar4 + 1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)*plVar1 == 0) {
                (**(code **)*plVar4)(plVar4);
                LOCK();
                piVar2 = (int *)((longlong)plVar4 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (*piVar2 == 0) {
                  (**(code **)(*plVar4 + 8))(plVar4);
                }
              }
            }
          }
          else {
            iVar8 = *(int *)(lVar14 + 0x40);
            if (plVar4 != (longlong *)0x0) {
              LOCK();
              plVar1 = plVar4 + 1;
              *(int *)plVar1 = (int)*plVar1 + -1;
              UNLOCK();
              if ((int)*plVar1 == 0) {
                (**(code **)*plVar4)(plVar4);
                LOCK();
                piVar2 = (int *)((longlong)plVar4 + 0xc);
                *piVar2 = *piVar2 + -1;
                UNLOCK();
                if (*piVar2 == 0) {
                  (**(code **)(*plVar4 + 8))(plVar4);
                }
              }
            }
            if (iVar8 < 3) {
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
              local_9e0 = local_848;
              local_9e8 = (undefined8 *)CONCAT44(local_9e8._4_4_,0x149d);
              FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] %s Notify saving module data has finished",
                            "CControlDelegate::SaveGroupData");
            }
          }
          (**(code **)((longlong)_Dst + 0x61118))(*(undefined8 *)((longlong)_Dst + 0x61120));
        }
        if (0xf < local_958) {
          operator_delete((void *)CONCAT71(uStack_96f,local_970));
        }
        local_958 = 0xf;
        local_960 = 0;
        local_970 = '\0';
      }
      else {
        cVar6 = FUN_18001dbc0(4);
        if (cVar6 != '\0') {
          local_9d8 = (wchar_t *)FUN_18008f870(local_890,*param_8);
          if (0xf < *(ulonglong *)(local_9d8 + 0xc)) {
            local_9d8 = *(wchar_t **)local_9d8;
          }
          uVar10 = FUN_18001db50();
          local_9e0 = local_848;
          local_9e8 = (undefined8 *)CONCAT44(local_9e8._4_4_,0x1481);
          FUN_180015b40(uVar10,4,"[%s@%d] %s Call #SaveModuleData# failed, error code=%s",
                        "CControlDelegate::SaveGroupData");
          if (0xf < local_878) {
            operator_delete(local_890[0]);
          }
        }
      }
      hEvent = local_9c8;
      param_6 = local_9b8;
      if (_Dst != (void *)0x0) {
        operator_delete(_Dst);
        param_6 = local_9b8;
      }
    }
    if (*param_8 == 0) goto LAB_18005c783;
  }
LAB_18005c770:
  BVar9 = SetEvent(param_5);
  if (BVar9 == 0) {
    GetLastError();
  }
LAB_18005c783:
  LOCK();
  iVar8 = *param_6;
  *param_6 = *param_6 + 1;
  UNLOCK();
  if ((iVar8 + 1 == param_7) && (BVar9 = SetEvent(hEvent), BVar9 == 0)) {
    GetLastError();
  }
  cVar6 = FUN_18001dbc0(2);
  if (cVar6 != '\0') {
    pwVar11 = (wchar_t *)FUN_18008f870(local_870,*param_8);
    if (0xf < *(ulonglong *)(pwVar11 + 0xc)) {
      pwVar11 = *(wchar_t **)pwVar11;
    }
    uVar10 = FUN_18001db50();
    local_9e0 = local_848;
    local_9e8 = (undefined8 *)CONCAT44(local_9e8._4_4_,0x14b7);
    local_9d8 = pwVar11;
    FUN_180015b40(uVar10,2,"[%s@%d] %s Save module data finished, error code=%s",
                  "CControlDelegate::SaveGroupData");
    if (0xf < local_858) {
      operator_delete(local_870[0]);
    }
  }
  uVar10 = FUN_1800dab80(local_8b0,&DAT_1802228f8);
  FUN_18004ee90(local_9b0,uVar10,*(undefined4 *)(*param_2 + 0x2c),*param_8);
  if (0xf < local_898) {
    operator_delete(local_8b0[0]);
  }
  iVar8 = *param_8;
  plVar4 = (longlong *)param_2[1];
  if (plVar4 != (longlong *)0x0) {
    LOCK();
    plVar1 = plVar4 + 1;
    lVar14 = *plVar1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)lVar14 == 1) {
      (**(code **)*plVar4)(plVar4);
      LOCK();
      piVar2 = (int *)((longlong)plVar4 + 0xc);
      iVar3 = *piVar2;
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (iVar3 == 1) {
        (**(code **)(*plVar4 + 8))(plVar4);
      }
    }
  }
  return iVar8;
}

