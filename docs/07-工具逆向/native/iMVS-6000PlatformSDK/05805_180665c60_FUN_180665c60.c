
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8
FUN_180665c60(longlong param_1,char *param_2,longlong param_3,undefined8 param_4,undefined4 param_5)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  longlong lVar4;
  void *pvVar5;
  char *pcVar6;
  char *pcVar7;
  longlong lVar8;
  undefined4 uVar9;
  longlong lVar10;
  undefined1 auStack_938 [32];
  undefined4 local_918;
  char *local_910;
  longlong local_908;
  char *local_900;
  longlong local_8f8;
  undefined4 local_8f0;
  int local_8e8;
  undefined4 local_8e4;
  int local_8e0 [2];
  longlong local_8d8;
  undefined8 local_8d0;
  char local_8c8;
  undefined7 uStack_8c7;
  longlong local_8b8;
  ulonglong local_8b0;
  undefined1 local_8a8;
  undefined7 uStack_8a7;
  undefined8 local_898;
  ulonglong local_890;
  void *local_888 [2];
  int local_878;
  ulonglong local_870;
  undefined1 local_868;
  undefined7 uStack_867;
  undefined8 local_858;
  ulonglong local_850;
  char local_848 [2048];
  ulonglong local_48;
  
  local_8d0 = 0xfffffffffffffffe;
  local_48 = DAT_180c35580 ^ (ulonglong)auStack_938;
  local_8d8 = param_1;
  cVar1 = FUN_1805a2010(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_1805a1d70();
    local_918 = 0x706;
    FUN_1805a1f10(uVar3,2,"[%s@%d] [Save Solution] begin","CServerManager::SM_SaveSolution");
  }
  if (param_2 == (char *)0x0) {
    cVar1 = FUN_1805a2010(4);
    if (cVar1 == '\0') {
      return 0xe0000001;
    }
    uVar3 = FUN_1805a1d70();
    local_918 = 0x708;
    FUN_1805a1f10(uVar3,4,"[%s@%d] Assertion Failed: nullptr != strPath",
                  "CServerManager::SM_SaveSolution");
    return 0xe0000001;
  }
  if (param_3 == 0) {
    cVar1 = FUN_1805a2010(4);
    if (cVar1 == '\0') {
      return 0xe0000001;
    }
    uVar3 = FUN_1805a1d70();
    local_918 = 0x709;
    FUN_1805a1f10(uVar3,4,"[%s@%d] Assertion Failed: nullptr != strPassWord",
                  "CServerManager::SM_SaveSolution");
    return 0xe0000001;
  }
  lVar4 = -1;
  do {
    lVar10 = lVar4;
    lVar4 = lVar10 + 1;
  } while (*(char *)(param_3 + lVar4) != '\0');
  if (0x20 < lVar10 + 2U) {
    cVar1 = FUN_1805a2010(4);
    if (cVar1 == '\0') {
      return 0xe0000001;
    }
    uVar3 = FUN_1805a1d70();
    local_918 = 0x70a;
    FUN_1805a1f10(uVar3,4,
                  "[%s@%d] Assertion Failed: (strlen(strPassWord) + 1) <= IMVS_MAX_PASSWORD_LENGTH",
                  "CServerManager::SM_SaveSolution");
    return 0xe0000001;
  }
  cVar1 = FUN_1805a2010(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_1805a1d70();
    local_918 = 0x70c;
    local_910 = param_2;
    FUN_1805a1f10(uVar3,2,"[%s@%d] [Save Solution] SDK: Path:[%s]","CServerManager::SM_SaveSolution"
                 );
  }
  cVar1 = FUN_1805a2010(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_1805a1d70();
    local_910 = (char *)CONCAT44(local_910._4_4_,param_5);
    local_918 = 0x70e;
    FUN_1805a1f10(uVar3,2,"[%s@%d] [Save Solution] SDK: Save solution data len:[%u]",
                  "CServerManager::SM_SaveSolution");
  }
  local_8e8 = 0xe00000ff;
  FUN_18063e2b0(local_888,param_2);
  local_8b0 = 0xf;
  lVar10 = 0;
  local_8b8 = 0;
  local_8c8 = '\0';
  uVar9 = 0;
  lVar4 = lVar10;
  if (*param_2 != '\0') {
    lVar4 = -1;
    do {
      lVar4 = lVar4 + 1;
    } while (param_2[lVar4] != '\0');
  }
  FUN_1805911d0(&local_8c8,param_2,lVar4);
  if (local_8b8 != 0) {
    pcVar7 = &local_8c8;
    if (0xf < local_8b0) {
      pcVar7 = (char *)CONCAT71(uStack_8c7,local_8c8);
    }
    pcVar7 = pcVar7 + local_8b8 + -1;
    while (pvVar5 = memchr(&DAT_180aac20c,(int)*pcVar7,2), pvVar5 == (void *)0x0) {
      pcVar6 = (char *)FUN_180591320(&local_8c8);
      if (pcVar7 == pcVar6) goto LAB_1806664ce;
      pcVar7 = pcVar7 + -1;
    }
    pcVar6 = &local_8c8;
    if (0xf < local_8b0) {
      pcVar6 = (char *)CONCAT71(uStack_8c7,local_8c8);
    }
    if ((longlong)pcVar7 - (longlong)pcVar6 != -1) {
      FUN_1805b17f0(&local_8c8,&local_8a8,0,(longlong)pcVar7 - (longlong)pcVar6);
      local_850 = 0xf;
      local_858 = 0;
      local_868 = 0;
      FUN_180591340(&local_868,&local_8a8,0,0xffffffffffffffff);
      cVar1 = FUN_1806d89d0();
      if (cVar1 == '\0') {
        cVar1 = FUN_1805a2010(4);
        if (cVar1 != '\0') {
          uVar3 = FUN_1805a1d70();
          local_918 = 0x725;
          FUN_1805a1f10(uVar3,4,
                        "[%s@%d] [Save Solution] SDK: SaveSolution solution file is not exist.",
                        "CServerManager::SM_SaveSolution");
        }
        if (0xf < local_890) {
          operator_delete((void *)CONCAT71(uStack_8a7,local_8a8));
        }
        local_890 = 0xf;
        local_898 = 0;
        local_8a8 = 0;
        if (0xf < local_8b0) {
          operator_delete((void *)CONCAT71(uStack_8c7,local_8c8));
        }
        local_8b0 = 0xf;
        local_8b8 = 0;
        local_8c8 = '\0';
        if (7 < local_870) {
          operator_delete(local_888[0]);
        }
        return 0xe0000200;
      }
      if (0x104 < local_878) {
        cVar1 = FUN_1805a2010(4);
        if (cVar1 != '\0') {
          uVar3 = FUN_1805a1d70();
          local_910 = (char *)CONCAT44(local_910._4_4_,local_878);
          local_918 = 0x72b;
          FUN_1805a1f10(uVar3,4,
                        "[%s@%d] [Save Solution] SDK: The length of solution path is more than MAX_PATH. nLen = [%d]"
                        ,"CServerManager::SM_SaveSolution");
        }
        if (0xf < local_890) {
          operator_delete((void *)CONCAT71(uStack_8a7,local_8a8));
        }
        local_890 = 0xf;
        local_898 = 0;
        local_8a8 = 0;
        if (0xf < local_8b0) {
          operator_delete((void *)CONCAT71(uStack_8c7,local_8c8));
        }
        local_8b0 = 0xf;
        local_8b8 = 0;
        local_8c8 = '\0';
        if (7 < local_870) {
          operator_delete(local_888[0]);
        }
        return 0xe0000209;
      }
      if (*(ulonglong *)(param_1 + 0x1d0) < 0x101) {
        local_850 = 0xf;
        local_858 = 0;
        local_868 = 0;
        if (*param_2 != '\0') {
          lVar10 = -1;
          do {
            lVar10 = lVar10 + 1;
          } while (param_2[lVar10] != '\0');
        }
        FUN_1805911d0(&local_868,param_2,lVar10);
        cVar1 = FUN_1806e4350(param_1,&local_868,0);
        if (0xf < local_850) {
          operator_delete((void *)CONCAT71(uStack_867,local_868));
        }
        if (cVar1 == '\0') {
          cVar1 = FUN_1805a2010(4);
          if (cVar1 != '\0') {
            uVar3 = FUN_1805a1d70();
            local_918 = 0x73b;
            local_910 = param_2;
            FUN_1805a1f10(uVar3,4,
                          "[%s@%d] [Save Solution] SDK: SM_SaveSolution file is illegal. File:[%s]",
                          "CServerManager::SM_SaveSolution");
          }
          local_8e8 = 0xe0000204;
          local_8e4 = 0xe0000204;
                    /* WARNING: Subroutine does not return */
          _CxxThrowException(&local_8e4,(ThrowInfo *)&DAT_180c23cc0);
        }
        local_848[0] = '\0';
        memset(local_848 + 1,0,0x7ff);
        if ((*(int *)(param_1 + 0xc978) == 1) &&
           (lVar4 = FUN_1805b2040(&local_8c8,"/root",0,5), lVar4 != 0)) {
          uVar9 = 1;
        }
        local_908 = param_1 + 0x1c0;
        if (0xf < *(ulonglong *)(param_1 + 0x1d8)) {
          local_908 = *(longlong *)local_908;
        }
        local_918 = 0x43d;
        local_900 = param_2;
        local_8f8 = param_3;
        local_8f0 = uVar9;
        local_910._0_4_ = *(int *)(param_1 + 0x1ac);
        _snprintf_s(local_848,0x800,0x7ff,"%d-%d\t%s\t%s\t%s\t%d");
        lVar4 = -1;
        do {
          lVar8 = lVar4 + 1;
          lVar10 = lVar4 + 1;
          lVar4 = lVar8;
        } while (local_848[lVar10] != '\0');
        iVar2 = FUN_1806c0160(param_1,local_848,lVar8);
        local_8e8 = iVar2;
        if (iVar2 != 0) {
          cVar1 = FUN_1805a2010(4);
          if (cVar1 != '\0') {
            uVar3 = FUN_1805a1d70();
            local_918 = 0x749;
            local_910._0_4_ = iVar2;
            FUN_1805a1f10(uVar3,4,
                          "[%s@%d] [Save Solution] SDK: SendCommand local third failed. nRet = [%x]"
                          ,"CServerManager::SM_SaveSolution");
          }
          local_8e0[0] = iVar2;
                    /* WARNING: Subroutine does not return */
          _CxxThrowException(local_8e0,(ThrowInfo *)&DAT_180c23cc0);
        }
        cVar1 = FUN_1805a2010(2);
        if (cVar1 != '\0') {
          uVar3 = FUN_1805a1d70();
          local_918 = 0x755;
          FUN_1805a1f10(uVar3,2,"[%s@%d] [Save Solution] end","CServerManager::SM_SaveSolution");
        }
        if (0xf < local_890) {
          operator_delete((void *)CONCAT71(uStack_8a7,local_8a8));
        }
        local_890 = 0xf;
        local_898 = 0;
        local_8a8 = 0;
        if (0xf < local_8b0) {
          operator_delete((void *)CONCAT71(uStack_8c7,local_8c8));
        }
        local_8b0 = 0xf;
        local_8b8 = 0;
        local_8c8 = '\0';
        if (7 < local_870) {
          operator_delete(local_888[0]);
        }
        return 0;
      }
      cVar1 = FUN_1805a2010(4);
      if (cVar1 != '\0') {
        uVar3 = FUN_1805a1d70();
        local_918 = 0x731;
        FUN_1805a1f10(uVar3,4,
                      "[%s@%d] [Save Solution] SDK: The size of GUID is more than IMVS_DEFAULT_GUID_LEN."
                      ,"CServerManager::SM_SaveSolution");
      }
      if (0xf < local_890) {
        operator_delete((void *)CONCAT71(uStack_8a7,local_8a8));
      }
      local_890 = 0xf;
      local_898 = 0;
      local_8a8 = 0;
      goto LAB_18066651e;
    }
  }
LAB_1806664ce:
  cVar1 = FUN_1805a2010(4);
  if (cVar1 != '\0') {
    pcVar7 = &local_8c8;
    if (0xf < local_8b0) {
      pcVar7 = (char *)CONCAT71(uStack_8c7,local_8c8);
    }
    uVar3 = FUN_1805a1d70();
    local_918 = 0x71e;
    local_910 = pcVar7;
    FUN_1805a1f10(uVar3,4,"[%s@%d] [Save Solution] SDK: PF_SaveSolution path is illegal. Path:[%s]",
                  "CServerManager::SM_SaveSolution");
  }
LAB_18066651e:
  if (0xf < local_8b0) {
    operator_delete((void *)CONCAT71(uStack_8c7,local_8c8));
  }
  local_8c8 = '\0';
  local_8b8 = 0;
  local_8b0 = 0xf;
  if (7 < local_870) {
    operator_delete(local_888[0]);
  }
  return 0xe0000001;
}

