
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180151660(longlong param_1)

{
  longlong lVar1;
  DWORD DVar2;
  int iVar3;
  undefined8 uVar4;
  undefined8 uVar5;
  int *piVar6;
  wchar_t *pwVar7;
  LPCWSTR **pppWVar8;
  longlong lVar9;
  undefined1 auStack_178 [32];
  undefined8 local_158;
  wchar_t local_150;
  undefined6 uStack_14e;
  undefined8 local_140;
  ulonglong local_138;
  LPCWSTR *local_130 [3];
  ulonglong local_118;
  undefined1 local_110 [56];
  undefined1 local_d8 [32];
  undefined1 local_b8 [32];
  undefined1 local_98 [32];
  undefined1 local_78 [32];
  undefined1 local_58 [32];
  ulonglong local_38;
  
  local_158 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_178;
  if (*(FILE **)(param_1 + 0x60) != (FILE *)0x0) {
    fclose(*(FILE **)(param_1 + 0x60));
    *(undefined8 *)(param_1 + 0x60) = 0;
  }
  lVar9 = *(longlong *)(param_1 + 0x48);
  do {
    if (lVar9 == 0) {
      FUN_180151530(param_1 + 0x58);
      return;
    }
    lVar1 = lVar9 + -1;
    FUN_1801502d0(local_130,param_1 + 0x20,lVar1);
    pppWVar8 = local_130;
    if (7 < local_118) {
      pppWVar8 = (LPCWSTR **)local_130[0];
    }
    DVar2 = GetFileAttributesW((LPCWSTR)pppWVar8);
    if ((DVar2 != 0xffffffff) && ((DVar2 & 0x10) == 0)) {
      FUN_1801502d0(&local_150,param_1 + 0x20,lVar9);
      pwVar7 = &local_150;
      if (7 < local_138) {
        pwVar7 = (wchar_t *)CONCAT62(uStack_14e,local_150);
      }
      _wremove(pwVar7);
      pwVar7 = &local_150;
      if (7 < local_138) {
        pwVar7 = (wchar_t *)CONCAT62(uStack_14e,local_150);
      }
      pppWVar8 = local_130;
      if (7 < local_118) {
        pppWVar8 = (LPCWSTR **)local_130[0];
      }
      iVar3 = _wrename((wchar_t *)pppWVar8,pwVar7);
      if (iVar3 != 0) {
        Sleep(100);
        pwVar7 = &local_150;
        if (7 < local_138) {
          pwVar7 = (wchar_t *)CONCAT62(uStack_14e,local_150);
        }
        _wremove(pwVar7);
        pwVar7 = &local_150;
        if (7 < local_138) {
          pwVar7 = (wchar_t *)CONCAT62(uStack_14e,local_150);
        }
        pppWVar8 = local_130;
        if (7 < local_118) {
          pppWVar8 = (LPCWSTR **)local_130[0];
        }
        iVar3 = _wrename((wchar_t *)pppWVar8,pwVar7);
        if (iVar3 != 0) {
          FUN_180151530(param_1 + 0x58);
          *(undefined8 *)(param_1 + 0x50) = 0;
          uVar4 = FUN_180151220(local_58,&local_150);
          uVar5 = FUN_180151220(local_d8,local_130);
          uVar5 = FUN_180150750(local_78,"rotating_file_sink: failed renaming ",uVar5);
          uVar5 = FUN_18001f730(local_b8,uVar5,&DAT_180239998);
          uVar4 = FUN_18001f4b0(local_98,uVar5,uVar4);
          piVar6 = _errno();
          FUN_180157f70(local_110,uVar4,*piVar6);
                    /* WARNING: Subroutine does not return */
          _CxxThrowException(local_110,(ThrowInfo *)&DAT_1802a03d8);
        }
      }
      if (7 < local_138) {
        operator_delete((void *)CONCAT62(uStack_14e,local_150));
      }
      local_138 = 7;
      local_140 = 0;
      local_150 = L'\0';
    }
    lVar9 = lVar1;
    if (7 < local_118) {
      operator_delete(local_130[0]);
    }
  } while( true );
}

