
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x00018005cffc) */
/* WARNING: Removing unreachable block (ram,0x00018005d002) */
/* WARNING: Removing unreachable block (ram,0x00018005d010) */

undefined4
FUN_18005cf40(undefined8 param_1,longlong *param_2,undefined8 param_3,longlong param_4,
             longlong *******param_5,longlong *******param_6,undefined4 param_7)

{
  longlong *plVar1;
  int *piVar2;
  longlong lVar3;
  longlong ******pppppplVar4;
  longlong *****ppppplVar5;
  longlong *plVar6;
  longlong ******pppppplVar7;
  ulonglong uVar8;
  char cVar9;
  uint uVar10;
  uint uVar11;
  errno_t eVar12;
  undefined8 uVar13;
  longlong *******ppppppplVar14;
  longlong *******ppppppplVar15;
  longlong ******pppppplVar16;
  longlong ******pppppplVar17;
  longlong *******ppppppplVar18;
  longlong lVar19;
  longlong *****ppppplVar20;
  undefined4 extraout_XMM0_Da;
  undefined4 uVar21;
  undefined1 auStack_5a8 [32];
  longlong ******local_588;
  longlong ******local_580;
  longlong ******local_578;
  longlong ******local_568;
  undefined4 local_560 [2];
  longlong ******local_558;
  longlong local_550;
  longlong local_548;
  longlong lStack_540;
  longlong *****local_538;
  longlong *local_530;
  undefined8 local_528;
  longlong *****local_520;
  undefined8 local_518;
  longlong *local_510;
  longlong *****local_508;
  longlong ******local_500 [2];
  longlong ****local_4f0;
  ulonglong local_4e8;
  undefined2 local_4e0;
  undefined6 uStack_4de;
  undefined8 local_4d0;
  ulonglong local_4c8;
  undefined2 local_4c0;
  undefined6 uStack_4be;
  undefined8 local_4b0;
  ulonglong local_4a8;
  void *local_4a0 [3];
  ulonglong local_488;
  void *local_480 [3];
  ulonglong local_468;
  wchar_t local_458;
  undefined1 local_456 [1022];
  ulonglong local_58;
  
  local_518 = 0xfffffffffffffffe;
  local_58 = DAT_1802a6230 ^ (ulonglong)auStack_5a8;
  local_568 = (longlong ******)param_5;
  local_558 = (longlong ******)param_6;
  lVar3 = *param_2;
  local_550 = param_4;
  local_530 = param_2;
  local_528 = param_3;
  local_510 = param_2;
  if ((lVar3 == 0) || (param_4 == 0)) {
    plVar6 = (longlong *)param_2[1];
    if (plVar6 != (longlong *)0x0) {
      LOCK();
      plVar1 = plVar6 + 1;
      *(int *)plVar1 = (int)*plVar1 + -1;
      UNLOCK();
      if ((int)*plVar1 == 0) {
        (**(code **)*plVar6)(plVar6);
        LOCK();
        piVar2 = (int *)((longlong)plVar6 + 0xc);
        *piVar2 = *piVar2 + -1;
        UNLOCK();
        if (*piVar2 == 0) {
          (**(code **)(*plVar6 + 8))(plVar6);
        }
      }
    }
    return 0xe0000001;
  }
  lVar19 = 0;
  local_458 = L'\0';
  memset(local_456,0,0x3fe);
  pppppplVar4 = local_558;
  lStack_540 = param_2[1];
  if (lStack_540 != 0) {
    LOCK();
    *(int *)(lStack_540 + 8) = *(int *)(lStack_540 + 8) + 1;
    UNLOCK();
  }
  local_588 = (longlong ******)CONCAT44(local_588._4_4_,param_7);
  local_548 = lVar3;
  FUN_18004e6a0(param_1,&local_4c0,&local_548,*(undefined4 *)local_558);
  FUN_1800dab80(local_500);
  if (7 < local_4a8) {
    operator_delete((void *)CONCAT62(uStack_4be,local_4c0));
  }
  local_4a8 = 7;
  local_4b0 = 0;
  local_4c0 = 0;
  pppppplVar4 = (longlong ******)pppppplVar4[1];
  uVar11 = 0;
  cVar9 = *(char *)((longlong)pppppplVar4[1] + 0x19);
  pppppplVar7 = pppppplVar4;
  pppppplVar17 = (longlong ******)pppppplVar4[1];
  uVar8 = local_4e8;
  while (local_4e8 = uVar8, cVar9 == '\0') {
    pppppplVar16 = pppppplVar17 + 4;
    ppppppplVar15 = local_500;
    if (0xf < uVar8) {
      ppppppplVar15 = (longlong *******)local_500[0];
    }
    ppppplVar5 = pppppplVar17[6];
    if ((longlong *****)0xf < pppppplVar17[7]) {
      pppppplVar16 = (longlong ******)*pppppplVar16;
    }
    ppppplVar20 = (longlong *****)local_4f0;
    if (ppppplVar5 < local_4f0) {
      ppppplVar20 = ppppplVar5;
    }
    uVar10 = uVar11;
    if (ppppplVar20 != (longlong *****)0x0) {
      uVar10 = memcmp(pppppplVar16,ppppppplVar15,(size_t)ppppplVar20);
    }
    if (uVar10 == 0) {
      if (ppppplVar5 < local_4f0) {
        uVar10 = 0xffffffff;
      }
      else {
        uVar10 = (uint)(ppppplVar5 != (longlong *****)local_4f0);
      }
    }
    if ((int)uVar10 < 0) {
      pppppplVar16 = (longlong ******)pppppplVar17[2];
      pppppplVar17 = pppppplVar7;
    }
    else {
      pppppplVar16 = (longlong ******)*pppppplVar17;
    }
    pppppplVar7 = pppppplVar17;
    pppppplVar17 = pppppplVar16;
    uVar8 = local_4e8;
    cVar9 = *(char *)((longlong)pppppplVar16 + 0x19);
  }
  if (pppppplVar7 != pppppplVar4) {
    pppppplVar17 = pppppplVar7 + 4;
    ppppplVar5 = pppppplVar7[6];
    if ((longlong *****)0xf < pppppplVar7[7]) {
      pppppplVar17 = (longlong ******)*pppppplVar17;
    }
    ppppppplVar15 = local_500;
    if (0xf < uVar8) {
      ppppppplVar15 = (longlong *******)local_500[0];
    }
    ppppplVar20 = ppppplVar5;
    if (local_4f0 < ppppplVar5) {
      ppppplVar20 = (longlong *****)local_4f0;
    }
    if (ppppplVar20 != (longlong *****)0x0) {
      uVar11 = memcmp(ppppppplVar15,pppppplVar17,(size_t)ppppplVar20);
    }
    if (uVar11 == 0) {
      if (local_4f0 < ppppplVar5) {
        uVar11 = 0xffffffff;
      }
      else {
        uVar11 = (uint)((longlong *****)local_4f0 != ppppplVar5);
      }
    }
    if (-1 < (int)uVar11) {
      local_538 = (longlong *****)pppppplVar7;
      local_508 = (longlong *****)&local_538;
      goto LAB_18005d179;
    }
  }
  local_520 = (longlong *****)pppppplVar4;
  local_508 = (longlong *****)&local_520;
LAB_18005d179:
  pppppplVar4 = local_558;
  local_508 = (longlong *****)*local_508;
  if (local_508 == local_558[1]) {
    memset(&local_458,0,0x400);
    local_580 = (longlong ******)local_500;
    if (0xf < uVar8) {
      local_580 = local_500[0];
    }
    local_588 = (longlong ******)FUN_18003ee00(local_528);
    _snwprintf_s(&local_458,0x200,0xffffffffffffffff,L"%s/%s");
    cVar9 = FUN_18001dbc0(2);
    ppppppplVar15 = (longlong *******)local_568;
    if (cVar9 != '\0') {
      local_578 = (longlong ******)FUN_1800dab80(local_4a0,&local_458);
      ppppppplVar15 = (longlong *******)local_568;
      if ((longlong ******)0xf < local_578[3]) {
        local_578 = (longlong ******)*local_578;
      }
      ppppppplVar14 = (longlong *******)FUN_180006450(local_568);
      uVar13 = FUN_18001db50();
      local_588 = (longlong ******)CONCAT44(local_588._4_4_,0x152f);
      local_580 = (longlong ******)ppppppplVar14;
      FUN_180015b40(uVar13,2,"[%s@%d] %s try to read from previous formats: %s",
                    "CControlDelegate::PrepareGroupData");
      if (0xf < local_488) {
        operator_delete(local_4a0[0]);
      }
    }
    eVar12 = _waccess_s(&local_458,0);
    if (eVar12 == 0) {
      cVar9 = FUN_18001dbc0(2);
      if (cVar9 != '\0') {
        ppppppplVar14 = (longlong *******)FUN_1800dab80(local_480,&local_458);
        if ((longlong ******)0xf < ppppppplVar14[3]) {
          ppppppplVar14 = (longlong *******)*ppppppplVar14;
        }
        ppppppplVar18 = ppppppplVar15;
        if ((longlong ******)0xf < ppppppplVar15[3]) {
          ppppppplVar18 = (longlong *******)*ppppppplVar15;
        }
        uVar13 = FUN_18001db50();
        local_588 = (longlong ******)CONCAT44(local_588._4_4_,0x1532);
        local_580 = (longlong ******)ppppppplVar18;
        local_578 = (longlong ******)ppppppplVar14;
        FUN_180015b40(uVar13,2,"[%s@%d] %s Load module data, file path=%s",
                      "CControlDelegate::PrepareGroupData");
        if (0xf < local_468) {
          operator_delete(local_480[0]);
        }
      }
      local_560[0] = 0;
      local_4c8 = 7;
      local_4d0 = 0;
      local_4e0 = 0;
      if (local_458 != L'\0') {
        lVar19 = -1;
        do {
          lVar19 = lVar19 + 1;
        } while (*(short *)(local_456 + lVar19 * 2 + -2) != 0);
      }
      uVar21 = FUN_18003f2e0(&local_4e0,&local_458,lVar19);
      local_588 = (longlong ******)ppppppplVar15;
      uVar21 = FUN_180056090(uVar21,&local_4e0,local_550,local_560);
      if (7 < local_4c8) {
        operator_delete((void *)CONCAT62(uStack_4de,local_4e0));
      }
    }
    else {
      cVar9 = FUN_18001dbc0(4);
      if (cVar9 != '\0') {
        ppppppplVar15 = (longlong *******)FUN_180006450(ppppppplVar15);
        uVar13 = FUN_18001db50();
        local_588 = (longlong ******)CONCAT44(local_588._4_4_,0x1538);
        local_580 = (longlong ******)ppppppplVar15;
        FUN_180015b40(uVar13,4,"[%s@%d] %s there is none solution file for this module",
                      "CControlDelegate::PrepareGroupData");
      }
      uVar21 = 0xe0000203;
    }
  }
  else {
    cVar9 = FUN_18001dbc0(2);
    uVar21 = extraout_XMM0_Da;
    if (cVar9 != '\0') {
      ppppppplVar15 = local_500;
      if (0xf < local_4e8) {
        ppppppplVar15 = (longlong *******)local_500[0];
      }
      ppppppplVar14 = (longlong *******)local_568;
      if ((longlong ******)0xf < local_568[3]) {
        ppppppplVar14 = (longlong *******)*local_568;
      }
      uVar13 = FUN_18001db50();
      local_588 = (longlong ******)CONCAT44(local_588._4_4_,0x1527);
      local_580 = (longlong ******)ppppppplVar14;
      local_578 = (longlong ******)ppppppplVar15;
      uVar21 = FUN_180015b40(uVar13,2,"[%s@%d] %s Load module data, file path=%s",
                             "CControlDelegate::PrepareGroupData");
    }
    local_588 = pppppplVar4;
    uVar21 = FUN_180051260(uVar21,local_500,local_550,local_568);
  }
  if (0xf < local_4e8) {
    operator_delete(local_500[0]);
  }
  plVar6 = (longlong *)local_530[1];
  if (plVar6 != (longlong *)0x0) {
    LOCK();
    plVar1 = plVar6 + 1;
    *(int *)plVar1 = (int)*plVar1 + -1;
    UNLOCK();
    if ((int)*plVar1 == 0) {
      (**(code **)*plVar6)(plVar6);
      LOCK();
      piVar2 = (int *)((longlong)plVar6 + 0xc);
      *piVar2 = *piVar2 + -1;
      UNLOCK();
      if (*piVar2 == 0) {
        (**(code **)(*plVar6 + 8))(plVar6);
      }
    }
  }
  return uVar21;
}

