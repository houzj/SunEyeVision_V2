
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Type propagation algorithm not settling */

int FUN_180666cb0(longlong param_1,char *param_2,char *param_3,char param_4,byte param_5)

{
  byte bVar1;
  char cVar2;
  int iVar3;
  int iVar4;
  undefined8 uVar5;
  longlong lVar6;
  ulonglong uVar8;
  longlong lVar9;
  ulonglong uVar10;
  ulonglong uVar11;
  undefined1 auStack_988 [32];
  undefined4 local_968;
  char *local_960;
  char *local_958;
  char *local_950;
  undefined1 *local_948;
  uint local_940;
  int local_938;
  int local_934;
  int local_930;
  int local_92c;
  int local_928 [10];
  undefined8 local_900;
  undefined1 local_8f8;
  undefined7 uStack_8f7;
  undefined8 local_8e8;
  ulonglong local_8e0;
  undefined1 local_8d8;
  undefined7 uStack_8d7;
  undefined8 local_8c8;
  ulonglong local_8c0;
  undefined2 local_8b8;
  undefined6 uStack_8b6;
  int local_8a8;
  ulonglong local_8a0;
  char local_898 [2128];
  ulonglong local_48;
  longlong lVar7;
  
  local_900 = 0xfffffffffffffffe;
  local_48 = DAT_180c35580 ^ (ulonglong)auStack_988;
  cVar2 = FUN_1805a2010(2);
  if (cVar2 != '\0') {
    uVar5 = FUN_1805a1d70();
    local_968 = 0x88f;
    FUN_1805a1f10(uVar5,2,"[%s@%d] [Load Solution] begin","CServerManager::SM_LoadSolution");
  }
  if (param_2 == (char *)0x0) {
    cVar2 = FUN_1805a2010(4);
    if (cVar2 != '\0') {
      uVar5 = FUN_1805a1d70();
      local_968 = 0x891;
      FUN_1805a1f10(uVar5,4,"[%s@%d] Assertion Failed: nullptr != strPath",
                    "CServerManager::SM_LoadSolution");
    }
  }
  else if (param_3 == (char *)0x0) {
    cVar2 = FUN_1805a2010(4);
    if (cVar2 != '\0') {
      uVar5 = FUN_1805a1d70();
      local_968 = 0x892;
      FUN_1805a1f10(uVar5,4,"[%s@%d] Assertion Failed: nullptr != strPassWord",
                    "CServerManager::SM_LoadSolution");
      return -0x1fffffff;
    }
  }
  else {
    lVar6 = -1;
    do {
      lVar7 = lVar6;
      lVar6 = lVar7 + 1;
    } while (param_3[lVar6] != '\0');
    if (lVar7 + 2U < 0x21) {
      cVar2 = FUN_1805a2010(1);
      if (cVar2 != '\0') {
        uVar5 = FUN_1805a1d70();
        local_968 = 0x895;
        local_960 = param_2;
        FUN_1805a1f10(uVar5,1,"[%s@%d] [Load Solution] SDK: Path:[%s]",
                      "CServerManager::SM_LoadSolution");
      }
      FUN_18063e2b0(&local_8b8,param_2);
      if (0x104 < local_8a8) {
        cVar2 = FUN_1805a2010(4);
        if (cVar2 != '\0') {
          uVar5 = FUN_1805a1d70();
          local_960 = (char *)CONCAT44(local_960._4_4_,local_8a8);
          local_968 = 0x8a2;
          FUN_1805a1f10(uVar5,4,
                        "[%s@%d] [Load Solution] SDK: The length of solution path is more than MAX_PATH. nLen = [%d]"
                        ,"CServerManager::SM_LoadSolution");
        }
        if (7 < local_8a0) {
          operator_delete((void *)CONCAT62(uStack_8b6,local_8b8));
        }
        return -0x1ffffdf7;
      }
      local_938 = 0xe00000ff;
      local_8c0 = 0xf;
      uVar11 = 0;
      local_8c8 = 0;
      local_8d8 = 0;
      iVar4 = 0;
      uVar8 = uVar11;
      if (*param_2 != '\0') {
        uVar8 = 0xffffffffffffffff;
        do {
          uVar8 = uVar8 + 1;
        } while (param_2[uVar8] != '\0');
      }
      FUN_1805911d0(&local_8d8,param_2,uVar8);
      cVar2 = FUN_1806e4350(param_1,&local_8d8,0);
      if (0xf < local_8c0) {
        operator_delete((void *)CONCAT71(uStack_8d7,local_8d8));
      }
      if (cVar2 != '\0') {
        uVar8 = 0xffffffffffffffff;
        do {
          uVar8 = uVar8 + 1;
        } while (param_3[uVar8] != '\0');
        if (0x20 < uVar8) {
          cVar2 = FUN_1805a2010(4);
          if (cVar2 != '\0') {
            uVar5 = FUN_1805a1d70();
            local_968 = 0x8b6;
            FUN_1805a1f10(uVar5,4,
                          "[%s@%d] [Load Solution] SDK: SM_LoadSolution password length is more than IMVS_PF_PASSWORD_LENGTH."
                          ,"CServerManager::SM_LoadSolution");
          }
          local_938 = 0xe0000001;
          local_928[1] = 0xe0000001;
                    /* WARNING: Subroutine does not return */
          _CxxThrowException(local_928 + 1,(ThrowInfo *)&DAT_180c23cc0);
        }
        if (param_4 != '\0') {
          local_930 = 0;
          local_934 = 0;
          iVar3 = FUN_180661290();
          local_938 = iVar3;
          if (iVar3 != 0) {
            cVar2 = FUN_1805a2010(4);
            if (cVar2 != '\0') {
              uVar5 = FUN_1805a1d70();
              local_960 = (char *)CONCAT44(local_960._4_4_,iVar3);
              local_968 = 0x8c5;
              FUN_1805a1f10(uVar5,4,
                            "[%s@%d] [Load Solution] SDK: SM_LoadSolution SM_CheckSolution fail. nRet = [%x]"
                            ,"CServerManager::SM_LoadSolution");
            }
            local_928[7] = iVar3;
                    /* WARNING: Subroutine does not return */
            _CxxThrowException(local_928 + 7,(ThrowInfo *)&DAT_180c23cc0);
          }
          if (local_934 == 1) {
            iVar3 = FUN_1806614a0();
            local_938 = iVar3;
            if (iVar3 != 0) {
              cVar2 = FUN_1805a2010(4);
              if (cVar2 != '\0') {
                uVar5 = FUN_1805a1d70();
                local_960 = (char *)CONCAT44(local_960._4_4_,iVar3);
                local_968 = 0x8ce;
                FUN_1805a1f10(uVar5,4,
                              "[%s@%d] [Load Solution] SDK: SM_LoadSolution SM_CheckPassword fail. iRet = [%x]"
                              ,"CServerManager::SM_LoadSolution");
              }
              local_938 = 0xe0000800;
              local_928[6] = 0xe0000800;
                    /* WARNING: Subroutine does not return */
              _CxxThrowException(local_928 + 6,(ThrowInfo *)&DAT_180c23cc0);
            }
            if (local_930 != 1) {
              cVar2 = FUN_1805a2010(4);
              if (cVar2 != '\0') {
                uVar5 = FUN_1805a1d70();
                local_968 = 0x8d5;
                FUN_1805a1f10(uVar5,4,
                              "[%s@%d] [Load Solution] SDK: SM_LoadSolution password is not correct."
                              ,"CServerManager::SM_LoadSolution");
              }
              local_938 = 0xe0000800;
              local_928[4] = 0xe0000800;
                    /* WARNING: Subroutine does not return */
              _CxxThrowException(local_928 + 4,(ThrowInfo *)&DAT_180c23cc0);
            }
          }
          else if ((local_934 == 0) && (*param_3 != DAT_180aab591)) {
            cVar2 = FUN_1805a2010(4);
            if (cVar2 != '\0') {
              uVar5 = FUN_1805a1d70();
              local_968 = 0x8df;
              FUN_1805a1f10(uVar5,4,
                            "[%s@%d] [Load Solution] SDK: SM_LoadSolution password is not correct.",
                            "CServerManager::SM_LoadSolution");
            }
            local_938 = 0xe0000800;
            local_928[2] = 0xe0000800;
                    /* WARNING: Subroutine does not return */
            _CxxThrowException(local_928 + 2,(ThrowInfo *)&DAT_180c23cc0);
          }
          local_938 = 0;
          cVar2 = FUN_1805a2010(2);
          if (cVar2 != '\0') {
            bVar1 = *(byte *)(param_1 + 0x13a08);
            uVar5 = FUN_1805a1d70();
            local_960 = (char *)CONCAT44(local_960._4_4_,(uint)bVar1);
            local_968 = 0x8e4;
            FUN_1805a1f10(uVar5,2,"[%s@%d] [Load Solution] m_bIsTool:[%d]",
                          "CServerManager::SM_LoadSolution");
          }
          if (*(char *)(param_1 + 0x13a08) == '\0') {
            cVar2 = FUN_1805a2010(2);
            if (cVar2 != '\0') {
              uVar5 = FUN_1805a1d70();
              local_968 = 0x8e7;
              FUN_1805a1f10(uVar5,2,"[%s@%d] [Load Solution] Judge start.",
                            "CServerManager::SM_LoadSolution");
            }
            local_898[0] = '\0';
            local_898[1] = '\0';
            local_898[2] = '\0';
            local_898[3] = '\0';
            local_898[4] = '\0';
            local_898[5] = '\0';
            local_898[6] = '\0';
            local_898[7] = '\0';
            local_898[8] = '\0';
            local_898[9] = '\0';
            local_898[10] = '\0';
            local_898[0xb] = '\0';
            local_898[0xc] = '\0';
            local_898[0xd] = '\0';
            local_898[0xe] = '\0';
            local_898[0xf] = '\0';
            local_898[0x10] = '\0';
            local_898[0x11] = '\0';
            local_898[0x12] = '\0';
            local_898[0x13] = '\0';
            local_898[0x14] = '\0';
            local_898[0x15] = '\0';
            local_898[0x16] = '\0';
            local_898[0x17] = '\0';
            local_898[0x18] = '\0';
            local_898[0x19] = '\0';
            local_898[0x1a] = '\0';
            local_898[0x1b] = '\0';
            local_898[0x1c] = '\0';
            local_898[0x1d] = '\0';
            local_898[0x1e] = '\0';
            local_898[0x1f] = 0;
            local_898[0x20] = '\0';
            local_898[0x21] = '\0';
            local_898[0x22] = '\0';
            local_898[0x23] = '\0';
            local_898[0x24] = '\0';
            local_898[0x25] = '\0';
            local_898[0x26] = '\0';
            local_898[0x27] = '\0';
            local_898[0x28] = '\0';
            local_898[0x29] = '\0';
            local_898[0x2a] = '\0';
            local_898[0x2b] = '\0';
            local_898[0x2c] = '\0';
            local_898[0x2d] = '\0';
            local_898[0x2e] = '\0';
            local_898[0x2f] = '\0';
            local_898[0x30] = '\0';
            local_898[0x31] = '\0';
            local_898[0x32] = '\0';
            local_898[0x33] = '\0';
            local_898[0x34] = '\0';
            local_898[0x35] = '\0';
            local_898[0x36] = '\0';
            local_898[0x37] = '\0';
            local_898[0x38] = '\0';
            local_898[0x39] = '\0';
            local_898[0x3a] = '\0';
            local_898[0x3b] = '\0';
            local_898[0x3c] = '\0';
            local_898[0x3d] = '\0';
            local_898[0x3e] = '\0';
            local_898[0x3f] = '\0';
            local_898[0x40] = '\0';
            local_898[0x41] = '\0';
            local_898[0x42] = '\0';
            local_898[0x43] = '\0';
            local_898[0x44] = '\0';
            local_898[0x45] = '\0';
            local_898[0x46] = '\0';
            local_898[0x47] = '\0';
            local_898[0x48] = '\0';
            local_898[0x49] = '\0';
            local_898[0x4a] = '\0';
            local_898[0x4b] = '\0';
            local_898[0x4c] = '\0';
            local_898[0x4d] = '\0';
            local_898[0x4e] = '\0';
            local_898[0x4f] = '\0';
            uVar5 = FUN_180661110();
            iVar3 = FUN_1806668e0(uVar5,param_2,param_3,local_898);
            local_938 = iVar3;
            if (iVar3 != 0) {
              cVar2 = FUN_1805a2010(4);
              if (cVar2 != '\0') {
                uVar5 = FUN_1805a1d70();
                local_960 = (char *)CONCAT44(local_960._4_4_,iVar3);
                local_968 = 0x8ee;
                FUN_1805a1f10(uVar5,4,
                              "[%s@%d] [Load Solution] SDK: SM_LoadSolution SM_GetSolutionVersion fail. nRet = [%x]"
                              ,"CServerManager::SM_LoadSolution");
              }
              local_92c = iVar3;
                    /* WARNING: Subroutine does not return */
              _CxxThrowException(&local_92c,(ThrowInfo *)&DAT_180c23cc0);
            }
            cVar2 = FUN_1805a2010(2);
            if (cVar2 != '\0') {
              uVar5 = FUN_1805a1d70();
              local_960 = local_898;
              local_968 = 0x8f1;
              FUN_1805a1f10(uVar5,2,"[%s@%d] [Load Solution] SM_GetSolutionVersion:[%s]",
                            "CServerManager::SM_LoadSolution");
            }
            lVar6 = -1;
            do {
              lVar9 = lVar6 + 1;
              lVar7 = lVar6 + 1;
              lVar6 = lVar9;
            } while (local_898[lVar7] != '\0');
            iVar3 = (int)lVar9;
            uVar8 = uVar11;
            uVar10 = uVar11;
            if (0 < iVar3) {
              do {
                if ((byte)(local_898[uVar8] - 0x30U) < 10) {
                  uVar10 = (ulonglong)(uint)((int)local_898[uVar8] + ((int)uVar10 * 5 + -0x18) * 2);
                }
                iVar4 = (int)uVar10;
                uVar8 = uVar8 + 1;
              } while ((longlong)uVar8 < (longlong)iVar3);
            }
            local_938 = 0;
            if (iVar4 < 0x1b8) {
              cVar2 = FUN_1805a2010(4);
              if (cVar2 != '\0') {
                uVar5 = FUN_1805a1d70();
                local_960 = (char *)CONCAT44(local_960._4_4_,iVar4);
                local_968 = 0x8f6;
                FUN_1805a1f10(uVar5,4,
                              "[%s@%d] [Load Solution] SDK: Current solution version [%d] is less than V4.4.0"
                              ,"CServerManager::SM_LoadSolution");
              }
              local_938 = 0xe0000000;
              local_928[5] = 0xe0000000;
                    /* WARNING: Subroutine does not return */
              _CxxThrowException(local_928 + 5,(ThrowInfo *)&DAT_180c23cc0);
            }
            cVar2 = FUN_1805a2010(2);
            if (cVar2 != '\0') {
              uVar5 = FUN_1805a1d70();
              local_968 = 0x8fa;
              FUN_1805a1f10(uVar5,2,"[%s@%d] [Load Solution] Judge end.",
                            "CServerManager::SM_LoadSolution");
            }
          }
          *(undefined1 *)(param_1 + 0x13a08) = 0;
        }
        local_898[0x50] = 0;
        memset(local_898 + 0x51,0,0x7ff);
        _snprintf((char *)(param_1 + 0xcc88),0x30b,"%s");
        _snprintf((char *)(param_1 + 0xcf94),0x1f,"%s");
        local_8e0 = 0xf;
        local_8e8 = 0;
        local_8f8 = 0;
        local_8c0 = 0xf;
        local_8c8 = 0;
        local_8d8 = 0;
        if (*param_2 != '\0') {
          uVar11 = 0xffffffffffffffff;
          do {
            uVar11 = uVar11 + 1;
          } while (param_2[uVar11] != '\0');
        }
        FUN_1805911d0(&local_8d8,param_2,uVar11);
        iVar4 = FUN_1806e4000(param_1,&local_8d8,&local_8f8);
        local_938 = iVar4;
        if (0xf < local_8c0) {
          operator_delete((void *)CONCAT71(uStack_8d7,local_8d8));
        }
        if (iVar4 != 0) {
          if (0xf < local_8e0) {
            operator_delete((void *)CONCAT71(uStack_8f7,local_8f8));
          }
          local_8e0 = 0xf;
          local_8e8 = 0;
          local_8f8 = 0;
          if (local_8a0 < 8) {
            return iVar4;
          }
          operator_delete((void *)CONCAT62(uStack_8b6,local_8b8));
          return iVar4;
        }
        local_948 = &local_8f8;
        if (0xf < local_8e0) {
          local_948 = (undefined1 *)CONCAT71(uStack_8f7,local_8f8);
        }
        local_940 = (uint)param_5;
        local_968 = 0x43e;
        local_958 = param_2;
        local_950 = param_3;
        local_960._0_4_ = *(int *)(param_1 + 0x1ac);
        _snprintf_s(local_898 + 0x50,0x800,0x7ff,"%d-%d\t%s\t%s\t%s\t%d");
        lVar6 = -1;
        do {
          lVar9 = lVar6 + 1;
          lVar7 = lVar6 + 0x51;
          lVar6 = lVar9;
        } while (local_898[lVar7] != '\0');
        iVar4 = FUN_1806c0160(param_1,local_898 + 0x50,lVar9);
        local_938 = iVar4;
        if (iVar4 == 0) {
          if (0xf < local_8e0) {
            operator_delete((void *)CONCAT71(uStack_8f7,local_8f8));
          }
          cVar2 = FUN_1805a2010(2);
          if (cVar2 != '\0') {
            uVar5 = FUN_1805a1d70();
            local_968 = 0x91a;
            FUN_1805a1f10(uVar5,2,"[%s@%d] [Load Solution] end","CServerManager::SM_LoadSolution");
          }
          if (7 < local_8a0) {
            operator_delete((void *)CONCAT62(uStack_8b6,local_8b8));
          }
          return 0;
        }
        cVar2 = FUN_1805a2010(4);
        if (cVar2 != '\0') {
          uVar5 = FUN_1805a1d70();
          local_968 = 0x910;
          local_960._0_4_ = iVar4;
          FUN_1805a1f10(uVar5,4,
                        "[%s@%d] [Load Solution] SDK: SendCommand local third failed. nRet = [%x]",
                        "CServerManager::SM_LoadSolution");
        }
        local_928[0] = iVar4;
                    /* WARNING: Subroutine does not return */
        _CxxThrowException(local_928,(ThrowInfo *)&DAT_180c23cc0);
      }
      cVar2 = FUN_1805a2010(4);
      if (cVar2 != '\0') {
        uVar5 = FUN_1805a1d70();
        local_968 = 0x8ad;
        local_960 = param_2;
        FUN_1805a1f10(uVar5,4,
                      "[%s@%d] [Load Solution] SDK: SM_LoadSolution file is illegal. File:[%s]",
                      "CServerManager::SM_LoadSolution");
      }
      local_938 = 0xe0000204;
      local_928[3] = 0xe0000204;
                    /* WARNING: Subroutine does not return */
      _CxxThrowException(local_928 + 3,(ThrowInfo *)&DAT_180c23cc0);
    }
    cVar2 = FUN_1805a2010(4);
    if (cVar2 != '\0') {
      uVar5 = FUN_1805a1d70();
      local_968 = 0x893;
      FUN_1805a1f10(uVar5,4,
                    "[%s@%d] Assertion Failed: (strlen(strPassWord) + 1) <= IMVS_MAX_PASSWORD_LENGTH"
                    ,"CServerManager::SM_LoadSolution");
      return -0x1fffffff;
    }
  }
  return -0x1fffffff;
}

