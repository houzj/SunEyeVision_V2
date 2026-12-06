
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x000180055960) */
/* WARNING: Removing unreachable block (ram,0x000180055966) */
/* WARNING: Removing unreachable block (ram,0x000180055974) */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

undefined4
FUN_1800558a0(undefined8 param_1,longlong *param_2,undefined8 param_3,longlong param_4,
             longlong *******param_5,longlong *******param_6,undefined4 param_7)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  longlong ******pppppplVar4;
  longlong *****ppppplVar5;
  ulonglong uVar6;
  char cVar7;
  uint uVar8;
  uint uVar9;
  errno_t eVar10;
  undefined8 uVar11;
  longlong *******ppppppplVar12;
  longlong *******ppppppplVar13;
  longlong ******pppppplVar14;
  longlong ******pppppplVar15;
  longlong lVar16;
  longlong *****ppppplVar17;
  longlong ******pppppplVar18;
  longlong *plVar19;
  undefined4 extraout_XMM0_Da;
  undefined4 uVar20;
  undefined1 auStack_608 [32];
  longlong ******local_5e8;
  longlong ******local_5e0;
  longlong ******local_5d8;
  longlong *local_5c8;
  longlong *****local_5c0;
  undefined4 local_5b8 [2];
  longlong local_5b0;
  longlong ******local_5a8;
  longlong local_5a0;
  longlong lStack_598;
  longlong *****local_590;
  undefined8 local_588;
  longlong *****local_580;
  longlong *****local_578;
  undefined8 local_570;
  longlong *local_568;
  longlong ******local_560 [2];
  longlong ****local_550;
  ulonglong local_548;
  undefined2 local_540;
  undefined6 uStack_53e;
  undefined8 local_530;
  ulonglong local_528;
  undefined2 local_520;
  undefined6 uStack_51e;
  undefined8 local_510;
  ulonglong local_508;
  undefined2 local_500;
  undefined6 uStack_4fe;
  undefined8 local_4f0;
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
  
  local_570 = 0xfffffffffffffffe;
  local_58 = DAT_1802a6230 ^ (ulonglong)auStack_608;
  local_5a8 = (longlong ******)param_6;
  local_5c0 = (longlong *****)CONCAT44(local_5c0._4_4_,param_7);
  lVar3 = *param_2;
  local_5c8 = param_2;
  local_5b0 = param_4;
  local_588 = param_3;
  local_568 = param_2;
  if ((lVar3 == 0) || (param_4 == 0)) {
    plVar19 = (longlong *)param_2[1];
    if (plVar19 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar19 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar19)(plVar19);
        LOCK();
        piVar2 = (int *)((longlong)plVar19 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar19 + 8))(plVar19);
        }
      }
    }
    return 0xe0000001;
  }
  lVar16 = 0;
  local_458 = L'\0';
  memset(local_456,0,0x3fe);
  pppppplVar4 = local_5a8;
  lStack_598 = param_2[1];
  if (lStack_598 != 0) {
    LOCK();
    *(int *)(lStack_598 + 8) = *(int *)(lStack_598 + 8) + 1;
    UNLOCK();
  }
  local_5e8 = (longlong ******)CONCAT44(local_5e8._4_4_,local_5c0._0_4_);
  local_5a0 = lVar3;
  FUN_18004e6a0(param_1,&local_500,&local_5a0,*(undefined4 *)local_5a8);
  FUN_1800dab80(local_560);
  if (7 < local_4e8) {
    operator_delete((void *)CONCAT62(uStack_4fe,local_500));
  }
  local_4e8 = 7;
  local_4f0 = 0;
  local_500 = 0;
  pppppplVar4 = (longlong ******)pppppplVar4[1];
  uVar9 = 0;
  cVar7 = *(char *)((longlong)pppppplVar4[1] + 0x19);
  pppppplVar18 = pppppplVar4;
  local_5c0 = (longlong *****)pppppplVar4;
  pppppplVar15 = (longlong ******)pppppplVar4[1];
  uVar6 = local_548;
  while (local_548 = uVar6, cVar7 == '\0') {
    pppppplVar14 = pppppplVar15 + 4;
    ppppppplVar12 = local_560;
    if (0xf < uVar6) {
      ppppppplVar12 = (longlong *******)local_560[0];
    }
    ppppplVar5 = pppppplVar15[6];
    if ((longlong *****)0xf < pppppplVar15[7]) {
      pppppplVar14 = (longlong ******)*pppppplVar14;
    }
    ppppplVar17 = (longlong *****)local_550;
    if (ppppplVar5 < local_550) {
      ppppplVar17 = ppppplVar5;
    }
    uVar8 = uVar9;
    if (ppppplVar17 != (longlong *****)0x0) {
      uVar8 = memcmp(pppppplVar14,ppppppplVar12,(size_t)ppppplVar17);
      pppppplVar18 = (longlong ******)local_5c0;
    }
    if (uVar8 == 0) {
      if (ppppplVar5 < local_550) {
        uVar8 = 0xffffffff;
      }
      else {
        uVar8 = (uint)(ppppplVar5 != (longlong *****)local_550);
      }
    }
    if ((int)uVar8 < 0) {
      pppppplVar14 = (longlong ******)pppppplVar15[2];
      pppppplVar15 = pppppplVar18;
    }
    else {
      pppppplVar14 = (longlong ******)*pppppplVar15;
      local_5c0 = (longlong *****)pppppplVar15;
    }
    pppppplVar18 = pppppplVar15;
    pppppplVar15 = pppppplVar14;
    uVar6 = local_548;
    cVar7 = *(char *)((longlong)pppppplVar14 + 0x19);
  }
  if (pppppplVar18 == pppppplVar4) {
LAB_180055aee:
    local_590 = (longlong *****)pppppplVar4;
    local_578 = (longlong *****)&local_590;
  }
  else {
    pppppplVar15 = pppppplVar18 + 4;
    ppppplVar5 = pppppplVar18[6];
    if ((longlong *****)0xf < pppppplVar18[7]) {
      pppppplVar15 = (longlong ******)*pppppplVar15;
    }
    ppppppplVar12 = local_560;
    if (0xf < uVar6) {
      ppppppplVar12 = (longlong *******)local_560[0];
    }
    ppppplVar17 = ppppplVar5;
    if (local_550 < ppppplVar5) {
      ppppplVar17 = (longlong *****)local_550;
    }
    if (ppppplVar17 != (longlong *****)0x0) {
      uVar9 = memcmp(ppppppplVar12,pppppplVar15,(size_t)ppppplVar17);
      pppppplVar18 = (longlong ******)local_5c0;
    }
    if (uVar9 == 0) {
      if (local_550 < ppppplVar5) {
        uVar9 = 0xffffffff;
      }
      else {
        uVar9 = (uint)((longlong *****)local_550 != ppppplVar5);
      }
    }
    if ((int)uVar9 < 0) goto LAB_180055aee;
    local_580 = (longlong *****)pppppplVar18;
    local_578 = (longlong *****)&local_580;
  }
  pppppplVar4 = local_5a8;
  local_578 = (longlong *****)*local_578;
  if (local_578 == local_5a8[1]) {
    memset(&local_458,0,0x400);
    uVar11 = local_588;
    local_5e0 = (longlong ******)local_560;
    if (0xf < uVar6) {
      local_5e0 = local_560[0];
    }
    local_5e8 = (longlong ******)FUN_18003ee00(local_588);
    _snwprintf_s(&local_458,0x200,0xffffffffffffffff,L"%s/%s");
    cVar7 = FUN_18001dbc0(2);
    if (cVar7 != '\0') {
      ppppppplVar12 = (longlong *******)FUN_1800dab80(local_4c0,&local_458);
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
      local_5e0 = (longlong ******)FUN_180006450(param_5);
      local_5e8 = (longlong ******)CONCAT44(local_5e8._4_4_,0xfee);
      local_5d8 = (longlong ******)ppppppplVar12;
      FUN_180015b40(&DAT_1802b2230,2,"[%s@%d] %s try to read from previous formats: %s",
                    "CControlDelegate::PrepareLoopData");
      if (0xf < local_4a8) {
        operator_delete(local_4c0[0]);
      }
    }
    eVar10 = _waccess_s(&local_458,0);
    if (eVar10 != 0) {
      memset(&local_458,0,0x400);
      plVar19 = local_5c8;
      uVar20 = *(undefined4 *)(*local_5c8 + 0x2c);
      local_5e8 = (longlong ******)FUN_18003ee00(uVar11);
      local_5d8 = (longlong ******)CONCAT44(local_5d8._4_4_,uVar20);
      local_5e0 = (longlong ******)0x180220ee0;
      _snwprintf_s(&local_458,0x200,0xffffffffffffffff,L"%s/%s_%d");
      cVar7 = FUN_18001dbc0(2);
      if (cVar7 != '\0') {
        ppppppplVar12 = (longlong *******)FUN_1800dab80(local_4e0,&local_458);
        if ((longlong ******)0xf < ppppppplVar12[3]) {
          ppppppplVar12 = (longlong *******)*ppppppplVar12;
        }
        ppppppplVar13 = (longlong *******)FUN_180006450(param_5);
        uVar11 = FUN_18001db50();
        local_5e8 = (longlong ******)CONCAT44(local_5e8._4_4_,0xffc);
        local_5e0 = (longlong ******)ppppppplVar13;
        local_5d8 = (longlong ******)ppppppplVar12;
        FUN_180015b40(uVar11,2,"[%s@%d] %s try to find previous compatible solution file: %s",
                      "CControlDelegate::PrepareLoopData");
        if (0xf < local_4c8) {
          operator_delete(local_4e0[0]);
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
          ppppppplVar13 = param_5;
          if ((longlong ******)0xf < param_5[3]) {
            ppppppplVar13 = (longlong *******)*param_5;
          }
          uVar11 = FUN_18001db50();
          local_5e8 = (longlong ******)CONCAT44(local_5e8._4_4_,0xfff);
          local_5e0 = (longlong ******)ppppppplVar13;
          local_5d8 = (longlong ******)ppppppplVar12;
          FUN_180015b40(uVar11,2,"[%s@%d] %s Load module data, file path=%s",
                        "CControlDelegate::PrepareLoopData");
          if (0xf < local_488) {
            operator_delete(local_4a0[0]);
          }
        }
        local_508 = 7;
        local_510 = 0;
        local_520 = 0;
        if (local_458 != L'\0') {
          lVar16 = -1;
          do {
            lVar16 = lVar16 + 1;
          } while (*(short *)(local_456 + lVar16 * 2 + -2) != 0);
        }
        uVar20 = FUN_18003f2e0(&local_520,&local_458,lVar16);
        uVar20 = FUN_180056cc0(uVar20,&local_520,local_5b0,param_5);
        if (7 < local_508) {
          operator_delete((void *)CONCAT62(uStack_51e,local_520));
        }
      }
      else {
        cVar7 = FUN_18001dbc0(4);
        if (cVar7 != '\0') {
          ppppppplVar12 = (longlong *******)FUN_180006450(param_5);
          uVar11 = FUN_18001db50();
          local_5e8 = (longlong ******)CONCAT44(local_5e8._4_4_,0x1004);
          local_5e0 = (longlong ******)ppppppplVar12;
          FUN_180015b40(uVar11,4,"[%s@%d] %s there is none solution file for this module",
                        "CControlDelegate::PrepareLoopData");
        }
        uVar20 = 0xe0000203;
      }
      if (0xf < local_548) {
        operator_delete(local_560[0]);
      }
      goto LAB_18005600b;
    }
    cVar7 = FUN_18001dbc0(2);
    if (cVar7 != '\0') {
      ppppppplVar12 = (longlong *******)FUN_1800dab80(local_480,&local_458);
      if ((longlong ******)0xf < ppppppplVar12[3]) {
        ppppppplVar12 = (longlong *******)*ppppppplVar12;
      }
      ppppppplVar13 = param_5;
      if ((longlong ******)0xf < param_5[3]) {
        ppppppplVar13 = (longlong *******)*param_5;
      }
      uVar11 = FUN_18001db50();
      local_5e8 = (longlong ******)CONCAT44(local_5e8._4_4_,0xff1);
      local_5e0 = (longlong ******)ppppppplVar13;
      local_5d8 = (longlong ******)ppppppplVar12;
      FUN_180015b40(uVar11,2,"[%s@%d] %s Load module data, file path=%s",
                    "CControlDelegate::PrepareLoopData");
      if (0xf < local_468) {
        operator_delete(local_480[0]);
      }
    }
    local_5b8[0] = 0;
    local_528 = 7;
    local_530 = 0;
    local_540 = 0;
    if (local_458 != L'\0') {
      lVar16 = -1;
      do {
        lVar16 = lVar16 + 1;
      } while (*(short *)(local_456 + lVar16 * 2 + -2) != 0);
    }
    uVar20 = FUN_18003f2e0(&local_540,&local_458,lVar16);
    local_5e8 = (longlong ******)param_5;
    uVar20 = FUN_180056090(uVar20,&local_540,local_5b0,local_5b8);
    if (7 < local_528) {
      operator_delete((void *)CONCAT62(uStack_53e,local_540));
    }
  }
  else {
    cVar7 = FUN_18001dbc0(2);
    uVar20 = extraout_XMM0_Da;
    if (cVar7 != '\0') {
      ppppppplVar12 = local_560;
      if (0xf < local_548) {
        ppppppplVar12 = (longlong *******)local_560[0];
      }
      ppppppplVar13 = param_5;
      if ((longlong ******)0xf < param_5[3]) {
        ppppppplVar13 = (longlong *******)*param_5;
      }
      uVar11 = FUN_18001db50();
      local_5e8 = (longlong ******)CONCAT44(local_5e8._4_4_,0xfe6);
      local_5e0 = (longlong ******)ppppppplVar13;
      local_5d8 = (longlong ******)ppppppplVar12;
      uVar20 = FUN_180015b40(uVar11,2,"[%s@%d] %s Load module data, file path=%s",
                             "CControlDelegate::PrepareLoopData");
    }
    local_5e8 = pppppplVar4;
    uVar20 = FUN_180051260(uVar20,local_560,local_5b0,param_5);
  }
  plVar19 = local_5c8;
  if (0xf < local_548) {
    operator_delete(local_560[0]);
    plVar19 = local_5c8;
  }
LAB_18005600b:
  plVar19 = (longlong *)plVar19[1];
  if (plVar19 != (longlong *)0x0) {
    LOCK();
    plVar1 = plVar19 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plVar19)(plVar19);
      LOCK();
      piVar2 = (int *)((longlong)plVar19 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plVar19 + 8))(plVar19);
      }
    }
  }
  return uVar20;
}

