
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_1800c30b0(longlong param_1)

{
  longlong lVar1;
  char cVar2;
  int iVar3;
  BOOL BVar4;
  undefined8 uVar5;
  HANDLE hFindFile;
  undefined2 *puVar6;
  WCHAR *pWVar7;
  HANDLE hFindFile_00;
  undefined8 *puVar8;
  undefined8 *puVar9;
  LPCWSTR pWVar10;
  longlong lVar11;
  longlong lVar12;
  undefined1 auStack_6f8 [32];
  HANDLE *local_6d8;
  undefined8 *local_6d0;
  undefined8 *local_6c8;
  HANDLE local_6b8;
  undefined8 local_6b0;
  undefined1 local_6a8 [8];
  undefined2 local_6a0;
  undefined6 uStack_69e;
  undefined8 local_690;
  ulonglong local_688;
  undefined2 local_680;
  undefined6 uStack_67e;
  undefined8 local_670;
  ulonglong local_668;
  undefined1 local_660;
  undefined1 uStack_65f;
  undefined6 uStack_65e;
  undefined8 local_650;
  ulonglong local_648;
  WCHAR local_640;
  undefined6 uStack_63e;
  undefined8 local_630;
  ulonglong local_628;
  undefined1 local_620;
  undefined1 uStack_61f;
  undefined6 uStack_61e;
  undefined8 local_610;
  ulonglong local_608;
  undefined2 local_600;
  undefined6 uStack_5fe;
  undefined8 local_5f0;
  ulonglong local_5e8;
  undefined2 local_5e0;
  undefined6 uStack_5de;
  undefined8 local_5d0;
  ulonglong local_5c8;
  undefined2 local_5c0;
  undefined6 uStack_5be;
  undefined8 local_5b0;
  ulonglong local_5a8;
  undefined2 local_5a0;
  undefined6 uStack_59e;
  undefined8 local_590;
  ulonglong local_588;
  void *local_580;
  undefined8 uStack_578;
  undefined8 local_570;
  ulonglong local_568;
  undefined2 local_560;
  undefined6 uStack_55e;
  undefined8 local_550;
  ulonglong local_548;
  void *local_540 [3];
  ulonglong local_528;
  void *local_520 [3];
  ulonglong local_508;
  void *local_500 [3];
  ulonglong local_4e8;
  _WIN32_FIND_DATAW local_4d8;
  _WIN32_FIND_DATAW local_288;
  ulonglong local_38;
  
  local_6b0 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_6f8;
  cVar2 = FUN_18001dbc0(2);
  if (cVar2 != '\0') {
    uVar5 = FUN_18001db50();
    local_6d8 = (HANDLE *)CONCAT44(local_6d8._4_4_,0x1a);
    FUN_180015b40(uVar5,2,"[%s@%d] CModulePathResolver Init Begin","CModulePathResolver::Init");
  }
  FUN_1800c5e00(param_1 + 0x10);
  local_6b8 = *(HANDLE *)(param_1 + 0x10);
  uVar5 = *(undefined8 *)(param_1 + 0x20);
  *(undefined8 *)(param_1 + 0x28) = uVar5;
  local_6d8 = &local_6b8;
  FUN_1800705b0((undefined8 *)(param_1 + 0x20),local_6a8,uVar5,0x10);
  *(undefined8 *)(param_1 + 0x38) = 7;
  *(undefined8 *)(param_1 + 0x40) = 8;
  FUN_1800c5ea0(param_1 + 0x50);
  *(longlong *)(*(longlong *)(param_1 + 0x50) + 8) = *(longlong *)(param_1 + 0x50);
  *(undefined8 *)*(undefined8 *)(param_1 + 0x50) = *(undefined8 *)(param_1 + 0x50);
  *(longlong *)(*(longlong *)(param_1 + 0x50) + 0x10) = *(longlong *)(param_1 + 0x50);
  *(undefined8 *)(param_1 + 0x58) = 0;
  FUN_18008f6e0(local_540);
  local_288.dwFileAttributes = 0;
  memset(&local_288.ftCreationTime,0,0x24c);
  local_4d8.dwFileAttributes = 0;
  memset(&local_4d8.ftCreationTime,0,0x24c);
  FUN_18003ece0(&local_640,local_540);
  local_5e8 = 7;
  local_5f0 = 0;
  local_600 = 0;
  FUN_18003f2e0(&local_600,&DAT_18021eee0);
  local_5c8 = 7;
  local_5d0 = 0;
  local_5e0 = 0;
  FUN_18003f2e0(&local_5e0,&DAT_18021eee0);
  local_688 = 7;
  local_690 = 0;
  local_6a0 = 0;
  FUN_18003f2e0(&local_6a0,&DAT_18021eee0);
  local_5a8 = 7;
  local_5b0 = 0;
  local_5c0 = 0;
  FUN_18003f2e0(&local_5c0,&DAT_18021eee0);
  pWVar10 = &local_640;
  if (7 < local_628) {
    pWVar10 = (LPCWSTR)CONCAT62(uStack_63e,local_640);
  }
  hFindFile = FindFirstFileW(pWVar10,&local_288);
  local_6b8 = hFindFile;
  if (hFindFile != (HANDLE)0x0) {
    do {
      lVar11 = 0;
      if ((((local_288.dwFileAttributes & 0x10) != 0) &&
          ((local_288.cFileName[0] != DAT_18021da38 || (local_288.cFileName[1] != DAT_18021da3a))))
         && ((local_288.cFileName[0] != DAT_18021da3c ||
             ((local_288.cFileName[1] != DAT_18021da3e || (local_288.cFileName[2] != DAT_18021da40))
             )))) {
        local_568 = 7;
        local_570 = 0;
        local_580 = (void *)((ulonglong)local_580 & 0xffffffffffff0000);
        if (local_288.cFileName[0] != L'\0') {
          lVar12 = -1;
          do {
            lVar11 = lVar12 + 1;
            lVar1 = lVar12 + 1;
            lVar12 = lVar11;
          } while (local_288.cFileName[lVar1] != L'\0');
        }
        FUN_18003f2e0(&local_580,local_288.cFileName,lVar11);
        uVar5 = FUN_18003ece0(&local_660,local_540,&DAT_18021da10);
        puVar6 = (undefined2 *)FUN_18003e750(&local_680,uVar5,&local_580);
        if (&local_600 != puVar6) {
          if (7 < local_5e8) {
            operator_delete((void *)CONCAT62(uStack_5fe,local_600));
          }
          local_5e8 = 7;
          local_5f0 = 0;
          local_600 = 0;
          FUN_18003ee10(&local_600,puVar6);
        }
        if (7 < local_668) {
          operator_delete((void *)CONCAT62(uStack_67e,local_680));
        }
        local_668 = 7;
        local_670 = 0;
        local_680 = 0;
        if (7 < local_648) {
          operator_delete((void *)CONCAT62(uStack_65e,CONCAT11(uStack_65f,local_660)));
        }
        local_648 = 7;
        local_650 = 0;
        local_660 = 0;
        uStack_65f = 0;
        if (7 < local_568) {
          operator_delete(local_580);
        }
        pWVar7 = (WCHAR *)FUN_18003ece0(&local_5a0,&local_600);
        if (&local_640 != pWVar7) {
          if (7 < local_628) {
            operator_delete((void *)CONCAT62(uStack_63e,local_640));
          }
          local_628 = 7;
          local_630 = 0;
          local_640 = L'\0';
          FUN_18003ee10(&local_640,pWVar7);
        }
        if (7 < local_588) {
          operator_delete((void *)CONCAT62(uStack_59e,local_5a0));
        }
        pWVar10 = &local_640;
        if (7 < local_628) {
          pWVar10 = (LPCWSTR)CONCAT62(uStack_63e,local_640);
        }
        hFindFile_00 = FindFirstFileW(pWVar10,&local_4d8);
        if (hFindFile_00 != (HANDLE)0x0) {
          do {
            if ((((local_4d8.cFileName[0] != DAT_18021da38) ||
                 (local_4d8.cFileName[1] != DAT_18021da3a)) &&
                ((local_4d8.cFileName[0] != DAT_18021da3c ||
                 ((local_4d8.cFileName[1] != DAT_18021da3e ||
                  (local_4d8.cFileName[2] != DAT_18021da40)))))) &&
               ((local_4d8.dwFileAttributes & 0x10) != 0)) {
              local_668 = 7;
              local_670 = 0;
              local_680 = 0;
              lVar11 = 0;
              if (local_4d8.cFileName[0] != L'\0') {
                lVar12 = -1;
                do {
                  lVar1 = lVar12 + 1;
                  lVar11 = lVar12 + 1;
                  lVar12 = lVar12 + 1;
                } while (local_4d8.cFileName[lVar1] != L'\0');
              }
              FUN_18003f2e0(&local_680,local_4d8.cFileName,lVar11);
              if (7 < local_688) {
                operator_delete((void *)CONCAT62(uStack_69e,local_6a0));
              }
              local_688 = 7;
              local_690 = 0;
              local_6a0 = 0;
              FUN_18003ee10(&local_6a0,&local_680);
              if (7 < local_668) {
                operator_delete((void *)CONCAT62(uStack_67e,local_680));
              }
              uVar5 = FUN_18003ece0(&local_5a0,&local_600,&DAT_18021da10);
              uVar5 = FUN_1800ab5d0(&local_620,uVar5,&local_6a0);
              uVar5 = FUN_18003e9c0(&local_560,uVar5,&DAT_18021da10);
              uVar5 = FUN_1800ab5d0(&local_680,uVar5,&local_6a0);
              puVar6 = (undefined2 *)FUN_18003e9c0(&local_660,uVar5,L".dll");
              if (&local_5e0 != puVar6) {
                if (7 < local_5c8) {
                  operator_delete((void *)CONCAT62(uStack_5de,local_5e0));
                }
                local_5c8 = 7;
                local_5d0 = 0;
                local_5e0 = 0;
                FUN_18003ee10(&local_5e0,puVar6);
              }
              if (7 < local_648) {
                operator_delete((void *)CONCAT62(uStack_65e,CONCAT11(uStack_65f,local_660)));
              }
              local_648 = 7;
              local_650 = 0;
              local_660 = 0;
              uStack_65f = 0;
              if (7 < local_668) {
                operator_delete((void *)CONCAT62(uStack_67e,local_680));
              }
              local_668 = 7;
              local_670 = 0;
              local_680 = 0;
              if (7 < local_548) {
                operator_delete((void *)CONCAT62(uStack_55e,local_560));
              }
              local_548 = 7;
              local_550 = 0;
              local_560 = 0;
              if (7 < local_608) {
                operator_delete((void *)CONCAT62(uStack_61e,CONCAT11(uStack_61f,local_620)));
              }
              local_608 = 7;
              local_610 = 0;
              local_620 = 0;
              uStack_61f = 0;
              if (7 < local_588) {
                operator_delete((void *)CONCAT62(uStack_59e,local_5a0));
              }
              uVar5 = FUN_18003ece0(&local_5a0,&local_600,&DAT_18021da10);
              puVar6 = (undefined2 *)FUN_1800ab5d0(&local_620,uVar5,&local_6a0);
              if (&local_5c0 != puVar6) {
                if (7 < local_5a8) {
                  operator_delete((void *)CONCAT62(uStack_5be,local_5c0));
                }
                local_5a8 = 7;
                local_5b0 = 0;
                local_5c0 = 0;
                FUN_18003ee10(&local_5c0,puVar6);
              }
              if (7 < local_608) {
                operator_delete((void *)CONCAT62(uStack_61e,CONCAT11(uStack_61f,local_620)));
              }
              local_608 = 7;
              local_610 = 0;
              local_620 = 0;
              uStack_61f = 0;
              if (7 < local_588) {
                operator_delete((void *)CONCAT62(uStack_59e,local_5a0));
              }
              puVar6 = (undefined2 *)FUN_1800c57a0(param_1 + 0x10,&local_6a0);
              if (puVar6 != &local_5e0) {
                FUN_18003efa0(puVar6,&local_5e0,0,0xffffffffffffffff);
              }
              puVar6 = (undefined2 *)FUN_1800c58b0(param_1 + 0x50,&local_6a0);
              if (puVar6 != &local_5c0) {
                FUN_18003efa0(puVar6,&local_5c0,0,0xffffffffffffffff);
              }
              cVar2 = FUN_18001dbc0(0);
              if (cVar2 != '\0') {
                local_548 = 7;
                local_550 = 0;
                local_560 = 0;
                FUN_18003efa0(&local_560,&local_5e0,0,0xffffffffffffffff);
                puVar8 = (undefined8 *)FUN_1800dabb0(&local_5a0,&local_560,1);
                local_648 = 7;
                local_650 = 0;
                local_660 = 0;
                uStack_65f = 0;
                FUN_18003efa0(&local_660,&local_6a0,0,0xffffffffffffffff);
                puVar9 = (undefined8 *)FUN_1800dabb0(&local_620,&local_660,1);
                if (0xf < (ulonglong)puVar8[3]) {
                  puVar8 = (undefined8 *)*puVar8;
                }
                if (0xf < (ulonglong)puVar9[3]) {
                  puVar9 = (undefined8 *)*puVar9;
                }
                uVar5 = FUN_18001db50();
                local_6d8 = (HANDLE *)CONCAT44(local_6d8._4_4_,0x50);
                local_6d0 = puVar9;
                local_6c8 = puVar8;
                FUN_180015b40(uVar5,0,"[%s@%d] modulename[%s] pathfile[%s]");
                if (0xf < local_608) {
                  operator_delete((void *)CONCAT62(uStack_61e,CONCAT11(uStack_61f,local_620)));
                }
                local_608 = 0xf;
                local_610 = 0;
                local_620 = 0;
                if (0xf < local_588) {
                  operator_delete((void *)CONCAT62(uStack_59e,local_5a0));
                }
              }
              uVar5 = FUN_18003ece0(&local_560,&local_5c0,&DAT_18021da10);
              uVar5 = FUN_1800ab5d0(&local_620,uVar5,&local_6a0);
              FUN_18003e9c0(local_500,uVar5,L"Algorithm.xml");
              if (7 < local_608) {
                operator_delete((void *)CONCAT62(uStack_61e,CONCAT11(uStack_61f,local_620)));
              }
              local_608 = 7;
              local_610 = 0;
              local_620 = 0;
              uStack_61f = 0;
              if (7 < local_548) {
                operator_delete((void *)CONCAT62(uStack_55e,local_560));
              }
              local_548 = 7;
              local_550 = 0;
              local_560 = 0;
              local_580 = (void *)0x0;
              uStack_578 = 0;
              local_570 = 0;
              iVar3 = FUN_1800e6040(0,local_500);
              if (iVar3 == 0) {
                uVar5 = FUN_1800c5940(param_1 + 0x60,&local_6a0);
                FUN_1800c5aa0(uVar5,&local_580);
                cVar2 = FUN_18001dbc0(0);
                if (cVar2 != '\0') {
                  local_668 = 7;
                  local_670 = 0;
                  local_680 = 0;
                  FUN_18003efa0(&local_680,local_500,0,0xffffffffffffffff);
                  puVar8 = (undefined8 *)FUN_1800dabb0(local_520,&local_680,1);
                  local_588 = 7;
                  local_590 = 0;
                  local_5a0 = 0;
                  FUN_18003efa0(&local_5a0,&local_6a0,0,0xffffffffffffffff);
                  puVar9 = (undefined8 *)FUN_1800dabb0(&local_660,&local_5a0,1);
                  if (0xf < (ulonglong)puVar8[3]) {
                    puVar8 = (undefined8 *)*puVar8;
                  }
                  if (0xf < (ulonglong)puVar9[3]) {
                    puVar9 = (undefined8 *)*puVar9;
                  }
                  uVar5 = FUN_18001db50();
                  local_6d8 = (HANDLE *)CONCAT44(local_6d8._4_4_,0x59);
                  local_6d0 = puVar9;
                  local_6c8 = puVar8;
                  FUN_180015b40(uVar5,0);
                  if (0xf < local_648) {
                    operator_delete((void *)CONCAT62(uStack_65e,CONCAT11(uStack_65f,local_660)));
                  }
LAB_1800c3b74:
                  local_648 = 0xf;
                  local_650 = 0;
                  local_660 = 0;
                  if (0xf < local_508) {
                    operator_delete(local_520[0]);
                  }
                }
              }
              else {
                cVar2 = FUN_18001dbc0(4);
                if (cVar2 != '\0') {
                  local_588 = 7;
                  local_590 = 0;
                  local_5a0 = 0;
                  FUN_18003efa0(&local_5a0,local_500,0,0xffffffffffffffff);
                  puVar8 = (undefined8 *)FUN_1800dabb0(local_520,&local_5a0,1);
                  local_668 = 7;
                  local_670 = 0;
                  local_680 = 0;
                  FUN_18003efa0(&local_680,&local_6a0,0,0xffffffffffffffff);
                  puVar9 = (undefined8 *)FUN_1800dabb0(&local_660,&local_680,1);
                  if (0xf < (ulonglong)puVar8[3]) {
                    puVar8 = (undefined8 *)*puVar8;
                  }
                  if (0xf < (ulonglong)puVar9[3]) {
                    puVar9 = (undefined8 *)*puVar9;
                  }
                  uVar5 = FUN_18001db50();
                  local_6d8 = (HANDLE *)CONCAT44(local_6d8._4_4_,0x5d);
                  local_6d0 = puVar9;
                  local_6c8 = puVar8;
                  FUN_180015b40(uVar5,4);
                  if (0xf < local_648) {
                    operator_delete((void *)CONCAT62(uStack_65e,CONCAT11(uStack_65f,local_660)));
                  }
                  goto LAB_1800c3b74;
                }
              }
              if (local_580 != (void *)0x0) {
                std::_Container_base0::_Orphan_all((_Container_base0 *)&local_580);
                FUN_1800c6000();
                operator_delete(local_580);
                local_580 = (void *)0x0;
                uStack_578 = 0;
                local_570 = 0;
              }
              if (7 < local_4e8) {
                operator_delete(local_500[0]);
              }
            }
            BVar4 = FindNextFileW(hFindFile_00,&local_4d8);
          } while (BVar4 != 0);
          FindClose(hFindFile_00);
          hFindFile = local_6b8;
        }
      }
      BVar4 = FindNextFileW(hFindFile,&local_288);
    } while (BVar4 != 0);
    FindClose(hFindFile);
    *(undefined1 *)(param_1 + 0x88) = 1;
    if ((*(HANDLE *)(param_1 + 0x80) != (HANDLE)0x0) &&
       (BVar4 = SetEvent(*(HANDLE *)(param_1 + 0x80)), BVar4 == 0)) {
      GetLastError();
    }
    cVar2 = FUN_18001dbc0(2);
    if (cVar2 != '\0') {
      uVar5 = FUN_18001db50();
      local_6d8 = (HANDLE *)CONCAT44(local_6d8._4_4_,0x70);
      FUN_180015b40(uVar5,2,"[%s@%d] CModulePathResolver Init End","CModulePathResolver::Init");
    }
  }
  if (7 < local_5a8) {
    operator_delete((void *)CONCAT62(uStack_5be,local_5c0));
  }
  local_5c0 = 0;
  local_5b0 = 0;
  local_5a8 = 7;
  if (7 < local_688) {
    operator_delete((void *)CONCAT62(uStack_69e,local_6a0));
  }
  local_6a0 = 0;
  local_690 = 0;
  local_688 = 7;
  if (7 < local_5c8) {
    operator_delete((void *)CONCAT62(uStack_5de,local_5e0));
  }
  local_5e0 = 0;
  local_5d0 = 0;
  local_5c8 = 7;
  if (7 < local_5e8) {
    operator_delete((void *)CONCAT62(uStack_5fe,local_600));
  }
  local_600 = 0;
  local_5f0 = 0;
  local_5e8 = 7;
  if (7 < local_628) {
    operator_delete((void *)CONCAT62(uStack_63e,local_640));
  }
  local_640 = L'\0';
  local_630 = 0;
  local_628 = 7;
  if (7 < local_528) {
    operator_delete(local_540[0]);
  }
  return;
}

