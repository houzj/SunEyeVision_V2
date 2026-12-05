
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

ulonglong FUN_1800f5210(longlong param_1,undefined8 param_2,undefined4 param_3,void *param_4,
                       int param_5)

{
  int *piVar1;
  longlong *plVar2;
  longlong lVar3;
  int iVar4;
  ulonglong uVar5;
  LPCSTR pCVar6;
  ulonglong *puVar7;
  code *pcVar8;
  char cVar9;
  int iVar10;
  uint uVar11;
  BOOL BVar12;
  longlong lVar13;
  undefined8 uVar14;
  void *pvVar15;
  longlong lVar16;
  longlong *plVar17;
  longlong lVar18;
  longlong extraout_RAX;
  undefined1 *puVar19;
  undefined8 *puVar20;
  HANDLE pvVar21;
  LPVOID pvVar22;
  longlong *plVar23;
  longlong lVar24;
  ulonglong uVar25;
  DWORD DVar26;
  undefined8 *_Buf1;
  LPCSTR lpName;
  undefined8 *puVar27;
  undefined8 *puVar28;
  ulonglong uVar29;
  char *pcVar30;
  undefined1 *puVar31;
  undefined8 extraout_XMM0_Qa;
  undefined8 extraout_XMM0_Qa_00;
  undefined8 extraout_XMM0_Qa_01;
  undefined1 auStackY_418 [32];
  longlong local_378;
  longlong *plStack_370;
  longlong local_368;
  longlong *local_360;
  longlong local_358;
  longlong local_350;
  undefined1 *local_348;
  undefined8 *local_340;
  LPCSTR local_338;
  longlong *local_330;
  longlong *local_320;
  undefined1 local_318 [16];
  undefined8 local_308;
  undefined8 local_300;
  undefined8 local_2f8;
  undefined1 local_2f0;
  undefined7 uStack_2ef;
  ulonglong local_2e0;
  ulonglong local_2d8;
  void *local_2d0 [3];
  ulonglong local_2b8;
  char local_2a8 [512];
  undefined1 local_a8 [128];
  ulonglong local_28;
  
  local_2f8 = 0xfffffffffffffffe;
  local_28 = DAT_1802a6230 ^ (ulonglong)auStackY_418;
  if ((param_4 == (void *)0x0) || (param_5 < 1)) {
    return 0xe0000001;
  }
  FUN_1800f7ef0(param_1,&local_368,param_2);
  if (local_368 == 0) {
    if (local_360 != (longlong *)0x0) {
      LOCK();
      plVar23 = local_360 + 1;
      *(int *)plVar23 = (int)*plVar23 + -1;
      UNLOCK();
      if ((int)*plVar23 == 0) {
        (**(code **)*local_360)(local_360);
        LOCK();
        piVar1 = (int *)((longlong)local_360 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*local_360 + 8))(local_360);
        }
      }
    }
    return 0xe0000003;
  }
  lVar3 = param_1 + 0xf8;
  iVar10 = _Mtx_lock();
  if (iVar10 != 0) {
    std::_Throw_C_error(iVar10);
  }
  if (DAT_1802b22a0 == 1) {
    FUN_18009af70(local_a8,0x80,"%d_%p",param_5);
    uVar11 = FUN_1800f4570(local_368,param_3,local_a8);
    uVar25 = (ulonglong)uVar11;
    iVar10 = _Mtx_unlock(lVar3);
    if (iVar10 != 0) {
      std::_Throw_C_error(iVar10);
    }
    if (local_360 == (longlong *)0x0) {
      return uVar25;
    }
    LOCK();
    plVar23 = local_360 + 1;
    *(int *)plVar23 = (int)*plVar23 + -1;
    UNLOCK();
    if ((int)*plVar23 != 0) {
      return uVar25;
    }
    (**(code **)*local_360)(local_360);
    LOCK();
    piVar1 = (int *)((longlong)local_360 + 0xc);
    *piVar1 = *piVar1 + -1;
    UNLOCK();
    if (*piVar1 != 0) {
      return uVar25;
    }
    (**(code **)(*local_360 + 8))(local_360);
    return uVar25;
  }
  plVar23 = (longlong *)(param_1 + 0xa0);
  lVar13 = FUN_1800202d0(plVar23);
  if ((lVar13 == *plVar23) || (iVar10 = FUN_180020a60(param_2), iVar10 < 0)) {
    local_358 = *plVar23;
    plVar17 = &local_358;
  }
  else {
    local_350 = lVar13;
    plVar17 = &local_350;
  }
  if ((*plVar17 == *plVar23) || (*(longlong *)(*plVar17 + 0x48) == 0)) {
    FUN_18008fa00(local_2d0);
    local_2a8[0] = '\0';
    memset(local_2a8 + 1,0,0x1ff);
    iVar10 = 0;
    while( true ) {
      lVar13 = 0;
      lVar24 = -1;
      if (0 < iVar10) break;
      memset(local_2a8,0,0x200);
      if (DAT_1802a66c0 == '\0') {
        GetCurrentProcessId();
        pcVar30 = "pointset-%d-%s-%d-%llu-%llu";
      }
      else {
        GetCurrentProcessId();
        pcVar30 = "Global\\pointset-%d-%s-%d-%llu-%llu";
      }
      _snprintf_s(local_2a8,0x200,0xffffffffffffffff,pcVar30);
      cVar9 = FUN_18001dbc0(2);
      if (cVar9 != '\0') {
        uVar14 = FUN_18001db50();
        FUN_180015b40(uVar14,2,"[%s@%d] Point set mapping name: %s","CSingleModuleRst::SetPointset")
        ;
      }
      pvVar15 = operator_new(0x40);
      lVar16 = lVar13;
      if (pvVar15 != (void *)0x0) {
        lVar16 = FUN_1800f47b0(pvVar15);
      }
      local_378 = 0;
      plStack_370 = (longlong *)0x0;
      FUN_1800fa340(&local_378,lVar16);
      lVar18 = local_378;
      lVar16 = lVar24;
      cVar9 = local_2a8[0];
      while (cVar9 != '\0') {
        lVar13 = lVar16 + 1;
        cVar9 = local_2a8[lVar16 + 1];
        lVar16 = lVar13;
      }
      FUN_180006300(local_378,local_2a8,lVar13);
      *(undefined8 *)(lVar18 + 0x20) = 0;
      *(undefined8 *)(lVar18 + 0x28) = 0;
      *(undefined8 *)(lVar18 + 0x30) = 0;
      plVar17 = (longlong *)FUN_1800f9ed0(plVar23,param_2);
      lVar13 = *plVar17;
      lVar18 = FUN_18001f260(extraout_XMM0_Qa,lVar13,*(undefined8 *)(lVar13 + 8),&local_378);
      lVar16 = plVar17[1];
      if (lVar16 == 0x7fffffffffffffe) {
        std::_Xlength_error("list<T> too long");
        lVar16 = extraout_RAX;
      }
      plVar17[1] = lVar16 + 1;
      *(longlong *)(lVar13 + 8) = lVar18;
      **(longlong **)(lVar18 + 8) = lVar18;
      local_2d8 = 0xf;
      local_2e0 = 0;
      local_2f0 = 0;
      if (local_2a8[0] == '\0') {
        lVar16 = 0;
      }
      else {
        do {
          lVar16 = lVar24 + 1;
          lVar13 = lVar24 + 1;
          lVar24 = lVar16;
        } while (local_2a8[lVar13] != '\0');
      }
      FUN_180006300(&local_2f0,local_2a8,lVar16);
      puVar20 = *(undefined8 **)(param_1 + 0xd0);
      puVar31 = (undefined1 *)CONCAT71(uStack_2ef,local_2f0);
      puVar27 = puVar20;
      puVar28 = (undefined8 *)puVar20[1];
      uVar25 = local_2e0;
      while (*(char *)((longlong)puVar28 + 0x19) == '\0') {
        _Buf1 = puVar28 + 4;
        puVar19 = &local_2f0;
        if (0xf < local_2d8) {
          puVar19 = puVar31;
        }
        uVar5 = puVar28[6];
        if (0xf < (ulonglong)puVar28[7]) {
          _Buf1 = (undefined8 *)*_Buf1;
        }
        uVar29 = uVar25;
        if (uVar5 < uVar25) {
          uVar29 = uVar5;
        }
        if (uVar29 == 0) {
          uVar11 = 0;
        }
        else {
          uVar11 = memcmp(_Buf1,puVar19,uVar29);
          puVar31 = (undefined1 *)CONCAT71(uStack_2ef,local_2f0);
          uVar25 = local_2e0;
        }
        if (uVar11 == 0) {
          if (uVar25 <= uVar5) {
            uVar11 = (uint)(uVar5 != uVar25);
            goto LAB_1800f56e1;
          }
LAB_1800f56f0:
          puVar28 = (undefined8 *)puVar28[2];
        }
        else {
LAB_1800f56e1:
          if ((int)uVar11 < 0) goto LAB_1800f56f0;
          puVar27 = puVar28;
          puVar28 = (undefined8 *)*puVar28;
        }
      }
      if (puVar27 == puVar20) {
LAB_1800f575e:
        local_348 = &local_2f0;
        FUN_1800fa9d0(param_1 + 0xd0);
        FUN_1800d9dd0(param_1 + 0xd0,&local_340,puVar27);
        puVar27 = local_340;
      }
      else {
        puVar20 = puVar27 + 4;
        uVar5 = puVar27[6];
        if (0xf < (ulonglong)puVar27[7]) {
          puVar20 = (undefined8 *)*puVar20;
        }
        puVar19 = &local_2f0;
        if (0xf < local_2d8) {
          puVar19 = puVar31;
        }
        uVar29 = uVar5;
        if (uVar25 < uVar5) {
          uVar29 = uVar25;
        }
        if (uVar29 == 0) {
          uVar11 = 0;
        }
        else {
          uVar11 = memcmp(puVar19,puVar20,uVar29);
          uVar25 = local_2e0;
        }
        if (uVar11 == 0) {
          if (uVar25 < uVar5) {
            uVar11 = 0xffffffff;
          }
          else {
            uVar11 = (uint)(uVar25 != uVar5);
          }
        }
        if ((int)uVar11 < 0) goto LAB_1800f575e;
      }
      if (plStack_370 != (longlong *)0x0) {
        LOCK();
        *(int *)(plStack_370 + 1) = (int)plStack_370[1] + 1;
        UNLOCK();
      }
      plVar17 = (longlong *)puVar27[9];
      puVar27[9] = plStack_370;
      puVar27[8] = local_378;
      local_320 = plVar17;
      if (plVar17 != (longlong *)0x0) {
        LOCK();
        plVar2 = plVar17 + 1;
        *(int *)plVar2 = (int)*plVar2 + -1;
        UNLOCK();
        if ((int)*plVar2 == 0) {
          (**(code **)*plVar17)(plVar17);
          LOCK();
          piVar1 = (int *)((longlong)plVar17 + 0xc);
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (*piVar1 == 0) {
            (**(code **)(*local_320 + 8))();
          }
        }
      }
      plVar17 = plStack_370;
      if (0xf < local_2d8) {
        operator_delete((void *)CONCAT71(uStack_2ef,local_2f0));
      }
      plVar2 = plStack_370;
      if (plVar17 != (longlong *)0x0) {
        LOCK();
        plVar17 = plVar17 + 1;
        lVar13 = *plVar17;
        *(int *)plVar17 = (int)*plVar17 + -1;
        UNLOCK();
        if ((int)lVar13 == 1) {
          (**(code **)*plStack_370)(plStack_370);
          LOCK();
          piVar1 = (int *)((longlong)plVar2 + 0xc);
          iVar4 = *piVar1;
          *piVar1 = *piVar1 + -1;
          UNLOCK();
          if (iVar4 == 1) {
            (**(code **)(*plStack_370 + 8))();
          }
        }
      }
      iVar10 = iVar10 + 1;
    }
    if (0xf < local_2b8) {
      operator_delete(local_2d0[0]);
    }
  }
  puVar20 = (undefined8 *)FUN_1800f9ed0(plVar23,param_2);
  plVar17 = *(longlong **)(*(longlong *)*puVar20 + 0x18);
  pCVar6 = *(LPCSTR *)(*(longlong *)*puVar20 + 0x10);
  if (plVar17 != (longlong *)0x0) {
    LOCK();
    *(int *)(plVar17 + 1) = (int)plVar17[1] + 1;
    UNLOCK();
  }
  plVar2 = (longlong *)(pCVar6 + 0x20);
  local_338 = pCVar6;
  local_330 = plVar17;
  if (*plVar2 == 0) {
    DVar26 = 0x10 - (int)((double)param_5 * _DAT_18023a788);
    lpName = pCVar6;
    if (0xf < *(ulonglong *)(pCVar6 + 0x18)) {
      lpName = *(LPCSTR *)pCVar6;
    }
    pvVar21 = CreateFileMappingA((HANDLE)0xffffffffffffffff,(LPSECURITY_ATTRIBUTES)0x0,4,
                                 (int)DVar26 >> 0x1f,DVar26,lpName);
    GetLastError();
    *plVar2 = (longlong)pvVar21;
    *(longlong *)(pCVar6 + 0x28) = (longlong)(int)DVar26;
    cVar9 = FUN_18001dbc0(2);
    if (cVar9 != '\0') {
      uVar14 = FUN_18001db50();
      FUN_180015b40(uVar14,2,"[%s@%d] Create file mapping, name=%s, size=%d",
                    "CSingleModuleRst::SetPointset");
    }
  }
  if ((HANDLE)*plVar2 == (HANDLE)0x0) {
    cVar9 = FUN_18001dbc0(4);
    if (cVar9 != '\0') {
      uVar14 = FUN_18001db50();
      pcVar30 = "[%s@%d] Create file mapping failed, name=%s, sys error=%d";
LAB_1800f5b51:
      FUN_180015b40(uVar14,4,pcVar30,"CSingleModuleRst::SetPointset");
    }
LAB_1800f5b62:
    uVar11 = 0xe0000015;
  }
  else {
    uVar25 = (ulonglong)param_5;
    if (uVar25 <= *(SIZE_T *)(pCVar6 + 0x28) - 0x10) {
      if (*(longlong *)(pCVar6 + 0x30) == 0) {
        pvVar22 = MapViewOfFile((HANDLE)*plVar2,0xf001f,0,0,*(SIZE_T *)(pCVar6 + 0x28));
        GetLastError();
        *(LPVOID *)(pCVar6 + 0x30) = pvVar22;
        cVar9 = FUN_18001dbc0(2);
        if (cVar9 != '\0') {
          uVar14 = FUN_18001db50();
          FUN_180015b40(uVar14,2,"[%s@%d] Map view of file, name=%s","CSingleModuleRst::SetPointset"
                       );
        }
      }
      puVar7 = *(ulonglong **)(pCVar6 + 0x30);
      if (puVar7 != (ulonglong *)0x0) {
        *puVar7 = uVar25;
        memcpy(puVar7 + 2,param_4,uVar25);
        lVar13 = FUN_1800f9ed0(plVar23,param_2);
        if (*(longlong *)(lVar13 + 8) == 0) {
          cVar9 = FUN_18001dbc0(4);
          if (cVar9 != '\0') {
            uVar14 = FUN_18001db50();
            FUN_180015b40(uVar14,4,"[%s@%d] Pointset mapping pool for \'%s\' should not be empty",
                          "CSingleModuleRst::SetPointset");
          }
        }
        else {
          uVar14 = FUN_1800f9ed0(plVar23,param_2);
          FUN_1800fa000(uVar14);
          plVar23 = (longlong *)FUN_1800f9ed0(plVar23,param_2);
          lVar13 = *plVar23;
          lVar24 = FUN_18001f260(extraout_XMM0_Qa_01,lVar13,*(undefined8 *)(lVar13 + 8),&local_338);
          if (plVar23[1] == 0x7fffffffffffffe) {
            std::_Xlength_error("list<T> too long");
            pcVar8 = (code *)swi(3);
            uVar25 = (*pcVar8)();
            return uVar25;
          }
          plVar23[1] = plVar23[1] + 1;
          *(longlong *)(lVar13 + 8) = lVar24;
          **(longlong **)(lVar24 + 8) = lVar24;
        }
        local_300 = 0xf;
        local_308 = 0;
        local_318[0] = 0;
        FUN_180006470(local_318,pCVar6,0,0xffffffffffffffff);
        uVar11 = FUN_18000ffe0(local_368,param_3,local_318);
        goto LAB_1800f5fa5;
      }
      cVar9 = FUN_18001dbc0(4);
      if (cVar9 != '\0') {
        uVar14 = FUN_18001db50();
        pcVar30 = "[%s@%d] Map view of file failed, name=%s, sys error=%d";
        goto LAB_1800f5b51;
      }
      goto LAB_1800f5b62;
    }
    cVar9 = FUN_18001dbc0(2);
    if (cVar9 != '\0') {
      uVar14 = FUN_18001db50();
      FUN_180015b40(uVar14,2,
                    "[%s@%d] Point set data size(%d) is is bigger than current mapping size(%d)",
                    "CSingleModuleRst::SetPointset");
    }
    uVar11 = 0xe0000012;
  }
  if (*(LPCVOID *)(pCVar6 + 0x30) == (LPCVOID)0x0) {
LAB_1800f5bea:
    if ((HANDLE)*plVar2 != (HANDLE)0x0) {
      BVar12 = CloseHandle((HANDLE)*plVar2);
      if ((BVar12 == 0) && (DVar26 = GetLastError(), DVar26 != 0)) {
        cVar9 = FUN_18001dbc0(4);
        if (cVar9 != '\0') {
          uVar14 = FUN_18001db50();
          FUN_180015b40(uVar14,4,"[%s@%d] Close file mapping failed, name=%s, sys error=%d",
                        "CSingleModuleRst::SetPointset");
        }
      }
      else {
        *plVar2 = 0;
        pCVar6[0x28] = '\0';
        pCVar6[0x29] = '\0';
        pCVar6[0x2a] = '\0';
        pCVar6[0x2b] = '\0';
        pCVar6[0x2c] = '\0';
        pCVar6[0x2d] = '\0';
        pCVar6[0x2e] = '\0';
        pCVar6[0x2f] = '\0';
      }
    }
  }
  else {
    BVar12 = UnmapViewOfFile(*(LPCVOID *)(pCVar6 + 0x30));
    if ((BVar12 != 0) || (DVar26 = GetLastError(), DVar26 == 0)) {
      pCVar6[0x30] = '\0';
      pCVar6[0x31] = '\0';
      pCVar6[0x32] = '\0';
      pCVar6[0x33] = '\0';
      pCVar6[0x34] = '\0';
      pCVar6[0x35] = '\0';
      pCVar6[0x36] = '\0';
      pCVar6[0x37] = '\0';
      goto LAB_1800f5bea;
    }
    cVar9 = FUN_18001dbc0(4);
    if (cVar9 != '\0') {
      uVar14 = FUN_18001db50();
      FUN_180015b40(uVar14,4,"[%s@%d] Unmap view of file failed, name=%s, sys error=%d",
                    "CSingleModuleRst::SetPointset");
    }
  }
  if (uVar11 != 0xe0000012) {
    if (plVar17 != (longlong *)0x0) {
      LOCK();
      plVar23 = plVar17 + 1;
      *(int *)plVar23 = (int)*plVar23 + -1;
      UNLOCK();
      if ((int)*plVar23 == 0) {
        (**(code **)*plVar17)(plVar17);
        LOCK();
        piVar1 = (int *)((longlong)plVar17 + 0xc);
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (*piVar1 == 0) {
          (**(code **)(*plVar17 + 8))(plVar17);
        }
      }
    }
    iVar10 = _Mtx_unlock(lVar3);
    if (iVar10 != 0) {
      std::_Throw_C_error(iVar10);
    }
    if (local_360 != (longlong *)0x0) {
      LOCK();
      plVar23 = local_360 + 1;
      lVar3 = *plVar23;
      *(int *)plVar23 = (int)*plVar23 + -1;
      UNLOCK();
      if ((int)lVar3 == 1) {
        (**(code **)*local_360)(local_360);
        LOCK();
        piVar1 = (int *)((longlong)local_360 + 0xc);
        iVar10 = *piVar1;
        *piVar1 = *piVar1 + -1;
        UNLOCK();
        if (iVar10 == 1) {
          (**(code **)(*local_360 + 8))(local_360);
        }
      }
    }
    return (ulonglong)uVar11;
  }
  if (*plVar2 != 0) {
    lVar13 = FUN_1800f9ed0(plVar23,param_2);
    if (*(longlong *)(lVar13 + 8) == 0) {
      cVar9 = FUN_18001dbc0(4);
      if (cVar9 != '\0') {
        uVar14 = FUN_18001db50();
        FUN_180015b40(uVar14,4,"[%s@%d] Pointset mapping pool for \'%s\' should not be empty",
                      "CSingleModuleRst::SetPointset");
      }
    }
    else {
      uVar14 = FUN_1800f9ed0(plVar23,param_2);
      FUN_1800fa000(uVar14);
      plVar23 = (longlong *)FUN_1800f9ed0(plVar23,param_2);
      lVar13 = *plVar23;
      lVar24 = FUN_18001f260(extraout_XMM0_Qa_00,lVar13,*(undefined8 *)(lVar13 + 8),&local_338);
      if (plVar23[1] == 0x7fffffffffffffe) {
        std::_Xlength_error("list<T> too long");
        pcVar8 = (code *)swi(3);
        uVar25 = (*pcVar8)();
        return uVar25;
      }
      plVar23[1] = plVar23[1] + 1;
      *(longlong *)(lVar13 + 8) = lVar24;
      **(longlong **)(lVar24 + 8) = lVar24;
    }
  }
  cVar9 = FUN_18001dbc0(2);
  if (cVar9 != '\0') {
    uVar14 = FUN_18001db50();
    FUN_180015b40(uVar14,2,"[%s@%d] Current mapping buffer too small, sdk will try again",
                  "CSingleModuleRst::SetPointset");
  }
  uVar11 = FUN_1800f5210(param_1,param_2,param_3,param_4);
LAB_1800f5fa5:
  if (plVar17 != (longlong *)0x0) {
    LOCK();
    plVar23 = plVar17 + 1;
    *(int *)plVar23 = (int)*plVar23 + -1;
    UNLOCK();
    if ((int)*plVar23 == 0) {
      (**(code **)*plVar17)(plVar17);
      LOCK();
      piVar1 = (int *)((longlong)plVar17 + 0xc);
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (*piVar1 == 0) {
        (**(code **)(*plVar17 + 8))(plVar17);
      }
    }
  }
  iVar10 = _Mtx_unlock(lVar3);
  if (iVar10 != 0) {
    std::_Throw_C_error(iVar10);
  }
  if (local_360 != (longlong *)0x0) {
    LOCK();
    plVar23 = local_360 + 1;
    lVar3 = *plVar23;
    *(int *)plVar23 = (int)*plVar23 + -1;
    UNLOCK();
    if ((int)lVar3 == 1) {
      (**(code **)*local_360)(local_360);
      LOCK();
      piVar1 = (int *)((longlong)local_360 + 0xc);
      iVar10 = *piVar1;
      *piVar1 = *piVar1 + -1;
      UNLOCK();
      if (iVar10 == 1) {
        (**(code **)(*local_360 + 8))(local_360);
      }
    }
  }
  return (ulonglong)uVar11;
}

