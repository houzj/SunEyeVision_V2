
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x000180054dcf) */
/* WARNING: Removing unreachable block (ram,0x000180054dd5) */
/* WARNING: Removing unreachable block (ram,0x000180054de3) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

int FUN_180054c80(undefined8 param_1,longlong *param_2,undefined8 param_3,int *param_4,
                 longlong *******param_5,longlong *******param_6,undefined4 param_7)

{
  longlong *plVar1;
  longlong ******pppppplVar2;
  longlong *****ppppplVar3;
  longlong *plVar4;
  longlong ******pppppplVar5;
  ulonglong uVar6;
  char cVar7;
  uint uVar8;
  int iVar9;
  errno_t eVar10;
  undefined8 uVar11;
  longlong *******ppppppplVar12;
  undefined8 uVar13;
  longlong *******ppppppplVar14;
  longlong ******pppppplVar15;
  void *pvVar16;
  longlong ******pppppplVar17;
  int *_DstBuf;
  int iVar18;
  longlong *****ppppplVar19;
  longlong lVar20;
  int *piVar21;
  undefined4 extraout_XMM0_Da;
  undefined4 uVar22;
  undefined1 auStack_708 [32];
  longlong ******local_6e8;
  longlong ******local_6e0;
  longlong ******local_6d8;
  longlong ******local_6d0;
  int local_6c8 [2];
  int *local_6c0;
  longlong ******local_6b8;
  longlong *local_6b0;
  longlong local_6a8;
  longlong lStack_6a0;
  undefined8 local_698;
  longlong ******local_690;
  longlong *****local_688;
  longlong *****local_680;
  undefined2 local_678 [8];
  undefined8 local_668;
  undefined8 local_660;
  undefined2 local_658 [8];
  undefined8 local_648;
  undefined8 local_640;
  longlong *****local_638;
  longlong *local_630;
  undefined8 local_628;
  undefined1 local_620 [32];
  longlong ******local_600 [2];
  longlong ****local_5f0;
  ulonglong local_5e8;
  undefined1 local_5e0;
  undefined7 uStack_5df;
  undefined8 local_5d0;
  ulonglong local_5c8;
  undefined1 local_5c0;
  undefined7 uStack_5bf;
  undefined8 local_5b0;
  ulonglong local_5a8;
  undefined2 local_5a0;
  undefined6 uStack_59e;
  undefined8 local_590;
  ulonglong local_588;
  undefined2 local_580;
  undefined6 uStack_57e;
  undefined8 local_570;
  ulonglong local_568;
  undefined2 local_560;
  undefined6 uStack_55e;
  undefined8 local_550;
  ulonglong local_548;
  undefined2 local_540;
  undefined6 uStack_53e;
  undefined8 local_530;
  ulonglong local_528;
  void *local_520 [3];
  ulonglong local_508;
  void *local_500 [3];
  ulonglong local_4e8;
  void *local_4e0 [3];
  ulonglong local_4c8;
  void *local_4c0 [3];
  ulonglong local_4a8;
  void *local_4a0 [3];
  ulonglong local_488;
  void *local_480 [3];
  ulonglong local_468;
  wchar_t local_458;
  undefined1 local_456 [1022];
  ulonglong local_58;
  
  local_628 = 0xfffffffffffffffe;
  local_58 = DAT_1802a6230 ^ (ulonglong)auStack_708;
  local_690 = (longlong ******)param_5;
  local_6b8 = (longlong ******)param_6;
  local_6c0 = param_4;
  local_6b0 = param_2;
  local_698 = param_3;
  local_630 = param_2;
  if ((*param_2 == 0) || (param_4 == (int *)0x0)) {
    plVar4 = (longlong *)param_2[1];
    if (plVar4 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar4 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar4)(plVar4);
        LOCK();
        piVar21 = (int *)((longlong)plVar4 + 0xc);
        *piVar21 = *piVar21 + -1;
        UNLOCK();
        if (*piVar21 == 0) {
          (**(code **)(*plVar4 + 8))(plVar4);
        }
      }
    }
    return -0x1fffffff;
  }
  local_458 = L'\0';
  memset(local_456,0,0x3fe);
  local_6c8[0] = 0;
  cVar7 = FUN_18001dbc0(2);
  if (cVar7 != '\0') {
    if ((DAT_1802b2218 & 1) == 0) {
      DAT_1802b2218 = DAT_1802b2218 | 1;
      _DAT_1802b2230 = 1;
      DAT_1802b2238 = 0;
      DAT_1802b2240 = 0;
      uRam00000001802b2248 = 0;
      DAT_1802b2250 = 0;
      uRam00000001802b2258 = 0;
      DAT_1802b2260 = 0;
      uRam00000001802b2268 = 0;
      _DAT_1802b2270 = 0;
      atexit(thunk_FUN_18001da80);
    }
    local_6e8 = (longlong ******)CONCAT44(local_6e8._4_4_,0xf89);
    FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] Start FormatCompatibleDataFileName ",
                  "CControlDelegate::PrepareModuleData");
  }
  pppppplVar2 = local_6b8;
  lStack_6a0 = param_2[1];
  local_6a8 = *param_2;
  if (lStack_6a0 != 0) {
    LOCK();
    *(int *)(lStack_6a0 + 8) = *(int *)(lStack_6a0 + 8) + 1;
    UNLOCK();
  }
  local_6e8 = (longlong ******)CONCAT44(local_6e8._4_4_,param_7);
  FUN_18004e6a0(param_1,&local_540,&local_6a8,*(undefined4 *)local_6b8);
  FUN_1800dab80(local_600);
  if (7 < local_528) {
    operator_delete((void *)CONCAT62(uStack_53e,local_540));
  }
  local_528 = 7;
  local_530 = 0;
  local_540 = 0;
  cVar7 = FUN_18001dbc0(2);
  if (cVar7 != '\0') {
    if ((DAT_1802b2218 & 1) == 0) {
      DAT_1802b2218 = DAT_1802b2218 | 1;
      _DAT_1802b2230 = 1;
      DAT_1802b2238 = 0;
      DAT_1802b2240 = 0;
      uRam00000001802b2248 = 0;
      DAT_1802b2250 = 0;
      uRam00000001802b2258 = 0;
      DAT_1802b2260 = 0;
      uRam00000001802b2268 = 0;
      _DAT_1802b2270 = 0;
      atexit(thunk_FUN_18001da80);
    }
    local_6e8 = (longlong ******)CONCAT44(local_6e8._4_4_,0xf8b);
    FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] End FormatCompatibleDataFileName ",
                  "CControlDelegate::PrepareModuleData");
  }
  pppppplVar2 = (longlong ******)pppppplVar2[1];
  cVar7 = *(char *)((longlong)pppppplVar2[1] + 0x19);
  pppppplVar5 = pppppplVar2;
  pppppplVar17 = (longlong ******)pppppplVar2[1];
  uVar6 = local_5e8;
  while (local_5e8 = uVar6, cVar7 == '\0') {
    pppppplVar15 = pppppplVar17 + 4;
    ppppppplVar12 = local_600;
    if (0xf < uVar6) {
      ppppppplVar12 = (longlong *******)local_600[0];
    }
    ppppplVar3 = pppppplVar17[6];
    if ((longlong *****)0xf < pppppplVar17[7]) {
      pppppplVar15 = (longlong ******)*pppppplVar15;
    }
    ppppplVar19 = (longlong *****)local_5f0;
    if (ppppplVar3 < local_5f0) {
      ppppplVar19 = ppppplVar3;
    }
    if (ppppplVar19 == (longlong *****)0x0) {
      uVar8 = 0;
    }
    else {
      uVar8 = memcmp(pppppplVar15,ppppppplVar12,(size_t)ppppplVar19);
    }
    if (uVar8 == 0) {
      if (ppppplVar3 < local_5f0) {
        uVar8 = 0xffffffff;
      }
      else {
        uVar8 = (uint)(ppppplVar3 != (longlong *****)local_5f0);
      }
    }
    if ((int)uVar8 < 0) {
      pppppplVar15 = (longlong ******)pppppplVar17[2];
      pppppplVar17 = pppppplVar5;
    }
    else {
      pppppplVar15 = (longlong ******)*pppppplVar17;
    }
    pppppplVar5 = pppppplVar17;
    pppppplVar17 = pppppplVar15;
    uVar6 = local_5e8;
    param_5 = (longlong *******)local_690;
    cVar7 = *(char *)((longlong)pppppplVar15 + 0x19);
  }
  if (pppppplVar5 == pppppplVar2) {
LAB_180054ff0:
    local_680 = (longlong *****)pppppplVar2;
    local_638 = (longlong *****)&local_680;
  }
  else {
    pppppplVar17 = pppppplVar5 + 4;
    ppppplVar3 = pppppplVar5[6];
    if ((longlong *****)0xf < pppppplVar5[7]) {
      pppppplVar17 = (longlong ******)*pppppplVar17;
    }
    ppppppplVar12 = local_600;
    if (0xf < uVar6) {
      ppppppplVar12 = (longlong *******)local_600[0];
    }
    ppppplVar19 = ppppplVar3;
    if (local_5f0 < ppppplVar3) {
      ppppplVar19 = (longlong *****)local_5f0;
    }
    if (ppppplVar19 == (longlong *****)0x0) {
      uVar8 = 0;
    }
    else {
      uVar8 = memcmp(ppppppplVar12,pppppplVar17,(size_t)ppppplVar19);
    }
    if (uVar8 == 0) {
      if (local_5f0 < ppppplVar3) {
        uVar8 = 0xffffffff;
      }
      else {
        uVar8 = (uint)((longlong *****)local_5f0 != ppppplVar3);
      }
    }
    if ((int)uVar8 < 0) goto LAB_180054ff0;
    local_688 = (longlong *****)pppppplVar5;
    local_638 = (longlong *****)&local_688;
  }
  pppppplVar2 = local_6b8;
  local_638 = (longlong *****)*local_638;
  if (local_638 == local_6b8[1]) {
    memset(&local_458,0,0x400);
    uVar11 = local_698;
    local_6e0 = (longlong ******)local_600;
    if (0xf < uVar6) {
      local_6e0 = local_600[0];
    }
    local_6e8 = (longlong ******)FUN_18003ee00(local_698);
    _snwprintf_s(&local_458,0x200,0xffffffffffffffff,L"%s/%s");
    cVar7 = FUN_18001dbc0(2);
    if (cVar7 != '\0') {
      ppppppplVar12 = (longlong *******)FUN_1800dab80(local_500,&local_458);
      ppppppplVar14 = local_600;
      if (0xf < local_5e8) {
        ppppppplVar14 = (longlong *******)local_600[0];
      }
      if ((longlong ******)0xf < ppppppplVar12[3]) {
        ppppppplVar12 = (longlong *******)*ppppppplVar12;
      }
      if ((DAT_1802b2218 & 1) == 0) {
        DAT_1802b2218 = DAT_1802b2218 | 1;
        _DAT_1802b2230 = 1;
        DAT_1802b2238 = 0;
        DAT_1802b2240 = 0;
        uRam00000001802b2248 = 0;
        DAT_1802b2250 = 0;
        uRam00000001802b2258 = 0;
        DAT_1802b2260 = 0;
        uRam00000001802b2268 = 0;
        _DAT_1802b2270 = 0;
        atexit(thunk_FUN_18001da80);
      }
      local_6e0 = (longlong ******)FUN_180006450(param_5);
      local_6e8 = (longlong ******)CONCAT44(local_6e8._4_4_,0xf9c);
      local_6d8 = (longlong ******)ppppppplVar12;
      local_6d0 = (longlong ******)ppppppplVar14;
      FUN_180015b40(&DAT_1802b2230,2,
                    "[%s@%d] %s try to read from previous formats: %s, strModuleData[%s]",
                    "CControlDelegate::PrepareModuleData");
      if (0xf < local_4e8) {
        operator_delete(local_500[0]);
      }
    }
    eVar10 = _waccess_s(&local_458,0);
    if (eVar10 == 0) {
      cVar7 = FUN_18001dbc0(2);
      if (cVar7 != '\0') {
        ppppppplVar12 = (longlong *******)FUN_1800dab80(local_4a0,&local_458);
        if ((longlong ******)0xf < ppppppplVar12[3]) {
          ppppppplVar12 = (longlong *******)*ppppppplVar12;
        }
        ppppppplVar14 = param_5;
        if ((longlong ******)0xf < param_5[3]) {
          ppppppplVar14 = (longlong *******)*param_5;
        }
        uVar11 = FUN_18001db50();
        local_6e8 = (longlong ******)CONCAT44(local_6e8._4_4_,3999);
        local_6e0 = (longlong ******)ppppppplVar14;
        local_6d8 = (longlong ******)ppppppplVar12;
        FUN_180015b40(uVar11,2,"[%s@%d] %s Load module data, file path=%s",
                      "CControlDelegate::PrepareModuleData");
        if (0xf < local_488) {
          operator_delete(local_4a0[0]);
        }
      }
      local_588 = 7;
      lVar20 = 0;
      local_590 = 0;
      local_5a0 = 0;
      if (local_458 != L'\0') {
        lVar20 = -1;
        do {
          lVar20 = lVar20 + 1;
        } while (*(short *)(local_456 + lVar20 * 2 + -2) != 0);
      }
      uVar22 = FUN_18003f2e0(&local_5a0,&local_458,lVar20);
      piVar21 = local_6c0;
      local_6e8 = (longlong ******)param_5;
      iVar9 = FUN_180056090(uVar22,&local_5a0,local_6c0,local_6c8);
      if (7 < local_588) {
        pvVar16 = (void *)CONCAT62(uStack_59e,local_5a0);
LAB_18005556a:
        operator_delete(pvVar16);
      }
    }
    else {
      memset(&local_458,0,0x400);
      plVar4 = local_6b0;
      uVar13 = FUN_18001ec50(*local_6b0,local_620);
      ppppppplVar12 = (longlong *******)FUN_1800daaf0(local_4c0,uVar13,DAT_1802a66c4 == 1);
      uVar22 = *(undefined4 *)(*plVar4 + 0x2c);
      if ((longlong ******)0x7 < ppppppplVar12[3]) {
        ppppppplVar12 = (longlong *******)*ppppppplVar12;
      }
      local_6e8 = (longlong ******)FUN_18003ee00(uVar11);
      local_6d8 = (longlong ******)CONCAT44(local_6d8._4_4_,uVar22);
      local_6e0 = (longlong ******)ppppppplVar12;
      _snwprintf_s(&local_458,0x200,0xffffffffffffffff,L"%s/%s_%d");
      if (7 < local_4a8) {
        operator_delete(local_4c0[0]);
      }
      cVar7 = FUN_18001dbc0(2);
      if (cVar7 != '\0') {
        ppppppplVar12 = (longlong *******)FUN_1800dab80(local_480,&local_458);
        if ((longlong ******)0xf < ppppppplVar12[3]) {
          ppppppplVar12 = (longlong *******)*ppppppplVar12;
        }
        ppppppplVar14 = (longlong *******)FUN_180006450(param_5);
        uVar11 = FUN_18001db50();
        local_6e8 = (longlong ******)CONCAT44(local_6e8._4_4_,0xfa8);
        local_6e0 = (longlong ******)ppppppplVar14;
        local_6d8 = (longlong ******)ppppppplVar12;
        FUN_180015b40(uVar11,2,"[%s@%d] %s try to find previous compatible solution file: %s",
                      "CControlDelegate::PrepareModuleData");
        if (0xf < local_468) {
          operator_delete(local_480[0]);
        }
      }
      eVar10 = _waccess_s(&local_458,0);
      if (eVar10 != 0) {
        cVar7 = FUN_18001dbc0(4);
        if (cVar7 != '\0') {
          ppppppplVar12 = (longlong *******)FUN_180006450(param_5);
          uVar11 = FUN_18001db50();
          local_6e8 = (longlong ******)CONCAT44(local_6e8._4_4_,0xfb0);
          local_6e0 = (longlong ******)ppppppplVar12;
          FUN_180015b40(uVar11,4,"[%s@%d] %s there is none solution file for this module",
                        "CControlDelegate::PrepareModuleData");
        }
        iVar9 = -0x1ffffdfd;
        if (0xf < local_5e8) {
          operator_delete(local_600[0]);
        }
        goto LAB_180055816;
      }
      cVar7 = FUN_18001dbc0(2);
      if (cVar7 != '\0') {
        ppppppplVar12 = (longlong *******)FUN_1800dab80(local_4e0,&local_458);
        if ((longlong ******)0xf < ppppppplVar12[3]) {
          ppppppplVar12 = (longlong *******)*ppppppplVar12;
        }
        ppppppplVar14 = param_5;
        if ((longlong ******)0xf < param_5[3]) {
          ppppppplVar14 = (longlong *******)*param_5;
        }
        uVar11 = FUN_18001db50();
        local_6e8 = (longlong ******)CONCAT44(local_6e8._4_4_,0xfab);
        local_6e0 = (longlong ******)ppppppplVar14;
        local_6d8 = (longlong ******)ppppppplVar12;
        FUN_180015b40(uVar11,2,"[%s@%d] %s Load module data, file path=%s",
                      "CControlDelegate::PrepareModuleData");
        if (0xf < local_4c8) {
          operator_delete(local_4e0[0]);
        }
      }
      local_548 = 7;
      lVar20 = 0;
      local_550 = 0;
      local_560 = 0;
      if (local_458 != L'\0') {
        lVar20 = -1;
        do {
          lVar20 = lVar20 + 1;
        } while (*(short *)(local_456 + lVar20 * 2 + -2) != 0);
      }
      uVar22 = FUN_18003f2e0(&local_560,&local_458,lVar20);
      piVar21 = local_6c0;
      iVar9 = FUN_180056cc0(uVar22,&local_560,local_6c0,param_5);
      if (7 < local_548) {
        pvVar16 = (void *)CONCAT62(uStack_55e,local_560);
        goto LAB_18005556a;
      }
    }
  }
  else {
    cVar7 = FUN_18001dbc0(2);
    uVar22 = extraout_XMM0_Da;
    if (cVar7 != '\0') {
      ppppppplVar12 = local_600;
      if (0xf < local_5e8) {
        ppppppplVar12 = (longlong *******)local_600[0];
      }
      ppppppplVar14 = param_5;
      if ((longlong ******)0xf < param_5[3]) {
        ppppppplVar14 = (longlong *******)*param_5;
      }
      uVar11 = FUN_18001db50();
      local_6e8 = (longlong ******)CONCAT44(local_6e8._4_4_,0xf91);
      local_6e0 = (longlong ******)ppppppplVar14;
      local_6d8 = (longlong ******)ppppppplVar12;
      uVar22 = FUN_180015b40(uVar11,2,"[%s@%d] %s Load module data, file path=%s",
                             "CControlDelegate::PrepareModuleData");
    }
    piVar21 = local_6c0;
    local_6c8[0] = *(int *)pppppplVar2;
    local_6e8 = pppppplVar2;
    iVar9 = FUN_180051260(uVar22,local_600,local_6c0,param_5);
    cVar7 = FUN_18001dbc0(2);
    if (cVar7 != '\0') {
      uVar11 = FUN_18001db50();
      local_6e8 = (longlong ******)CONCAT44(local_6e8._4_4_,0xf94);
      FUN_180015b40(uVar11,2,"[%s@%d] End ReadModuleDataFromCache ",
                    "CControlDelegate::PrepareModuleData");
    }
  }
  if (0xf < local_5e8) {
    operator_delete(local_600[0]);
  }
  if (((iVar9 == 0) && (local_6c8[0] < 1)) && (DAT_1802a66c4 == 1)) {
    cVar7 = FUN_18001dbc0(2);
    if (cVar7 != '\0') {
      if ((longlong ******)0xf < param_5[3]) {
        param_5 = (longlong *******)*param_5;
      }
      uVar11 = FUN_18001db50();
      local_6e8 = (longlong ******)CONCAT44(local_6e8._4_4_,0xfbc);
      local_6e0 = (longlong ******)param_5;
      FUN_180015b40(uVar11,2,
                    "[%s@%d] %s Use previous version of module data(v3.1 or before), convert to utf8 encoding"
                    ,"CControlDelegate::PrepareModuleData");
    }
    iVar18 = 0;
    if (0 < *piVar21) {
      do {
        if (0xff < iVar18) break;
        _DstBuf = piVar21 + (longlong)iVar18 * 0x161 + 1;
        FUN_1800daac0(local_520,_DstBuf,0);
        FUN_1800daac0(&local_580,_DstBuf + 0x41,0);
        local_640 = 7;
        local_648 = 0;
        local_658[0] = 0;
        FUN_18003efa0(local_658,local_520,0,0xffffffffffffffff);
        FUN_1800dabb0(&local_5e0,local_658,1);
        local_660 = 7;
        local_668 = 0;
        local_678[0] = 0;
        FUN_18003efa0(local_678,&local_580,0,0xffffffffffffffff);
        FUN_1800dabb0(&local_5c0,local_678,1);
        memset(_DstBuf,0,0x584);
        local_6e8 = (longlong ******)&local_5e0;
        if (0xf < local_5c8) {
          local_6e8 = (longlong ******)CONCAT71(uStack_5df,local_5e0);
        }
        _snprintf_s((char *)_DstBuf,0x104,0xffffffffffffffff,"%s");
        local_6e8 = (longlong ******)&local_5c0;
        if (0xf < local_5a8) {
          local_6e8 = (longlong ******)CONCAT71(uStack_5bf,local_5c0);
        }
        _snprintf_s((char *)(_DstBuf + 0x41),0x400,0xffffffffffffffff,"%s");
        if (0xf < local_5a8) {
          operator_delete((void *)CONCAT71(uStack_5bf,local_5c0));
        }
        local_5a8 = 0xf;
        local_5b0 = 0;
        local_5c0 = 0;
        if (0xf < local_5c8) {
          operator_delete((void *)CONCAT71(uStack_5df,local_5e0));
        }
        local_5c8 = 0xf;
        local_5d0 = 0;
        local_5e0 = 0;
        if (7 < local_568) {
          operator_delete((void *)CONCAT62(uStack_57e,local_580));
        }
        local_568 = 7;
        local_570 = 0;
        local_580 = 0;
        if (7 < local_508) {
          operator_delete(local_520[0]);
        }
        iVar18 = iVar18 + 1;
      } while (iVar18 < *piVar21);
    }
  }
LAB_180055816:
  plVar4 = (longlong *)local_6b0[1];
  if (plVar4 != (longlong *)0x0) {
    LOCK();
    plVar1 = plVar4 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plVar4)(plVar4);
      LOCK();
      piVar21 = (int *)((longlong)plVar4 + 0xc);
      *piVar21 = *piVar21 + -1;
      UNLOCK();
      if (*piVar21 == 0) {
        (**(code **)(*plVar4 + 8))(plVar4);
      }
    }
  }
  return iVar9;
}

