
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_18004cbc0(undefined8 param_1,longlong *param_2,undefined8 param_3,HANDLE param_4,
                 HANDLE param_5,int *param_6,int param_7,int *param_8,char param_9,
                 undefined4 param_10)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  longlong *plVar4;
  char cVar5;
  DWORD DVar6;
  int iVar7;
  BOOL BVar8;
  void *_Dst;
  undefined8 uVar9;
  wchar_t *pwVar10;
  undefined8 uVar11;
  longlong lVar12;
  char *pcVar13;
  longlong lVar14;
  undefined4 extraout_XMM0_Da;
  undefined1 auStack_9e8 [32];
  undefined8 local_9c8;
  char *local_9c0;
  wchar_t *local_9b8;
  undefined8 local_9a8;
  longlong *local_9a0;
  HANDLE local_998;
  int *local_990;
  void *local_988;
  undefined8 local_980;
  longlong *local_978;
  HANDLE local_970;
  HANDLE local_968;
  int *local_960;
  undefined8 local_958;
  char local_950;
  undefined7 uStack_94f;
  undefined8 local_940;
  ulonglong local_938;
  undefined1 local_930;
  undefined7 uStack_92f;
  undefined8 local_920;
  ulonglong local_918;
  undefined1 local_910;
  undefined7 uStack_90f;
  undefined8 local_900;
  ulonglong local_8f8;
  undefined2 local_8f0;
  undefined6 uStack_8ee;
  undefined8 local_8e0;
  ulonglong local_8d8;
  undefined1 local_8d0;
  undefined7 uStack_8cf;
  undefined8 local_8c0;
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
  
  local_958 = 0xfffffffffffffffe;
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_9e8;
  local_970 = param_5;
  local_960 = param_6;
  local_990 = param_8;
  local_848[0] = '\0';
  local_9a8 = param_1;
  local_9a0 = param_2;
  local_998 = param_4;
  local_980 = param_1;
  local_978 = param_2;
  local_968 = param_4;
  memset(local_848 + 1,0,0x3ff);
  sprintf_s(local_848,0x400,"[Loop(%d)]: ");
  *param_8 = 0;
  local_988 = (void *)0x0;
  if (((param_4 == (HANDLE)0x0) || (param_5 == (HANDLE)0x0)) || (param_6 == (int *)0x0)) {
    cVar5 = FUN_18001dbc0(4);
    if (cVar5 != '\0') {
      uVar9 = FUN_18001db50();
      local_9c0 = local_848;
      local_9c8 = CONCAT44(local_9c8._4_4_,0xa93);
      FUN_180015b40(uVar9,4,"[%s@%d] %s Invalid parameters","CControlDelegate::SaveLoopsData");
    }
    *param_8 = -0x1fffffff;
    uVar9 = local_9a8;
  }
  else {
    DVar6 = WaitForSingleObject(param_5,0);
    if (((DVar6 & 0xffffff7f) == 0) || ((DVar6 != 0x102 && (DVar6 = GetLastError(), DVar6 == 0)))) {
      cVar5 = FUN_18001dbc0(2);
      uVar9 = local_9a8;
      if (cVar5 != '\0') {
        uVar9 = FUN_18001db50();
        local_9c0 = local_848;
        local_9c8 = CONCAT44(local_9c8._4_4_,0xa9a);
        FUN_180015b40(uVar9,2,"[%s@%d] %s Detect save error, break save loop data operation",
                      "CControlDelegate::SaveLoopsData");
        uVar9 = local_9a8;
      }
    }
    else {
      _Dst = operator_new(0x611a8);
      local_988 = _Dst;
      memset(_Dst,0,0x611a8);
      if (_Dst == (void *)0x0) {
        *param_8 = -0x1fffffff;
LAB_18004cd20:
        cVar5 = FUN_18001dbc0(4);
        uVar9 = local_9a8;
        if (cVar5 != '\0') {
          local_9b8 = (wchar_t *)FUN_18008f870(local_890,*param_8);
          if (0xf < *(ulonglong *)(local_9b8 + 0xc)) {
            local_9b8 = *(wchar_t **)local_9b8;
          }
          uVar9 = FUN_18001db50();
          local_9c0 = local_848;
          local_9c8 = CONCAT44(local_9c8._4_4_,0xaae);
          FUN_180015b40(uVar9,4,"[%s@%d] %s Call #SaveModuleData# failed, error code=%s",
                        "CControlDelegate::SaveLoopsData");
          uVar9 = local_9a8;
          if (0xf < local_878) {
            operator_delete(local_890[0]);
            uVar9 = local_9a8;
          }
        }
      }
      else {
        iVar7 = FUN_1800ad9f0(*param_2,_Dst);
        *param_8 = iVar7;
        if (iVar7 != 0) goto LAB_18004cd20;
        local_9c8 = FUN_18001ecd0(*param_2,&local_8d0);
        local_9b8 = (wchar_t *)CONCAT44(local_9b8._4_4_,DAT_1802a66bc);
        local_9c0 = (char *)CONCAT44(local_9c0._4_4_,param_10);
        FUN_18004e460(local_9c8,&local_950,*(undefined4 *)(*param_2 + 0x28),
                      *(undefined4 *)(*param_2 + 0x2c));
        if (0xf < local_8b8) {
          operator_delete((void *)CONCAT71(uStack_8cf,local_8d0));
        }
        local_8b8 = 0xf;
        local_8c0 = 0;
        local_8d0 = 0;
        if (param_9 == '\0') {
          local_448 = L'\0';
          memset(local_446,0,0x3fe);
          pcVar13 = &local_950;
          if (0xf < local_938) {
            pcVar13 = (char *)CONCAT71(uStack_94f,local_950);
          }
          local_9c8 = FUN_18003ee00(param_3);
          local_9c0 = pcVar13;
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
          lVar12 = DAT_1802b2238;
          if (DAT_1802b2240 != (longlong *)0x0) {
            LOCK();
            *(int *)(DAT_1802b2240 + 1) = (int)DAT_1802b2240[1] + 1;
            UNLOCK();
          }
          if (lVar12 == 0) {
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
            iVar7 = *(int *)(lVar12 + 0x40);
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
            if (iVar7 < 3) {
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
              local_9b8 = &local_448;
              local_9c0 = local_848;
              local_9c8 = CONCAT44(local_9c8._4_4_,0xabf);
              FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] %s Save Loop data, file path=%s",
                            "CControlDelegate::SaveLoopsData");
            }
          }
          local_8d8 = 7;
          lVar12 = 0;
          local_8e0 = 0;
          local_8f0 = 0;
          lVar14 = lVar12;
          if (local_448 != L'\0') {
            lVar14 = -1;
            do {
              lVar14 = lVar14 + 1;
            } while (*(short *)(local_446 + lVar14 * 2 + -2) != 0);
          }
          FUN_18003f2e0(&local_8f0,&local_448,lVar14);
          local_918 = 0xf;
          local_920 = 0;
          local_930 = 0;
          lVar14 = -1;
          cVar5 = local_848[0];
          while (cVar5 != '\0') {
            lVar12 = lVar14 + 1;
            cVar5 = local_848[lVar14 + 1];
            lVar14 = lVar12;
          }
          FUN_180006300(&local_930,local_848,lVar12);
          iVar7 = FUN_18004f320(_Dst,&local_8f0,&local_930);
          *param_8 = iVar7;
          if (0xf < local_918) {
            operator_delete((void *)CONCAT71(uStack_92f,local_930));
          }
          local_918 = 0xf;
          local_920 = 0;
          local_930 = 0;
          uVar9 = local_9a8;
          if (7 < local_8d8) {
            operator_delete((void *)CONCAT62(uStack_8ee,local_8f0));
            uVar9 = local_9a8;
          }
        }
        else {
          local_8f8 = 0xf;
          lVar12 = 0;
          local_900 = 0;
          local_910 = 0;
          if (local_848[0] != '\0') {
            lVar14 = -1;
            do {
              lVar12 = lVar14 + 1;
              lVar3 = lVar14 + 1;
              lVar14 = lVar12;
            } while (local_848[lVar3] != '\0');
          }
          FUN_180006300(&local_910,local_848,lVar12);
          uVar9 = local_9a8;
          local_9c8 = FUN_1800615c0(local_9a8,param_10);
          iVar7 = FUN_180050360(extraout_XMM0_Da,_Dst,&local_950,&local_910);
          *param_8 = iVar7;
          if (0xf < local_8f8) {
            operator_delete((void *)CONCAT71(uStack_90f,local_910));
          }
        }
        if (0xf < local_938) {
          operator_delete((void *)CONCAT71(uStack_94f,local_950));
        }
        local_938 = 0xf;
        local_940 = 0;
        local_950 = '\0';
      }
      param_2 = local_9a0;
      param_4 = local_998;
      if (_Dst != (void *)0x0) {
        operator_delete(_Dst);
        param_4 = local_998;
      }
    }
    if (*param_8 == 0) goto LAB_18004d309;
  }
  BVar8 = SetEvent(param_5);
  if (BVar8 == 0) {
    GetLastError();
  }
LAB_18004d309:
  LOCK();
  iVar7 = *param_6;
  *param_6 = *param_6 + 1;
  UNLOCK();
  if ((iVar7 + 1 == param_7) && (BVar8 = SetEvent(param_4), BVar8 == 0)) {
    GetLastError();
  }
  cVar5 = FUN_18001dbc0(2);
  if (cVar5 != '\0') {
    pwVar10 = (wchar_t *)FUN_18008f870(local_870,*param_8);
    if (0xf < *(ulonglong *)(pwVar10 + 0xc)) {
      pwVar10 = *(wchar_t **)pwVar10;
    }
    uVar11 = FUN_18001db50();
    local_9c0 = local_848;
    local_9c8 = CONCAT44(local_9c8._4_4_,0xadd);
    local_9b8 = pwVar10;
    FUN_180015b40(uVar11,2,"[%s@%d] %s Save module data finished, error code=%s",
                  "CControlDelegate::SaveLoopsData");
    if (0xf < local_858) {
      operator_delete(local_870[0]);
    }
  }
  uVar11 = FUN_1800dab80(local_8b0,L"IMVSLoopControl");
  FUN_18004ee90(uVar9,uVar11,*(undefined4 *)(*param_2 + 0x2c),*param_8);
  if (0xf < local_898) {
    operator_delete(local_8b0[0]);
  }
  return *param_8;
}

