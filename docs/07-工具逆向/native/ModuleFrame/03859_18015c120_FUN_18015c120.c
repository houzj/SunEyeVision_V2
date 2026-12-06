
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* WARNING: Removing unreachable block (ram,0x00018015c583) */
/* WARNING: Removing unreachable block (ram,0x00018015c701) */
/* WARNING: Removing unreachable block (ram,0x00018015c705) */
/* WARNING: Removing unreachable block (ram,0x00018015c70f) */
/* WARNING: Removing unreachable block (ram,0x00018015c718) */
/* WARNING: Removing unreachable block (ram,0x00018015c714) */

ulonglong FUN_18015c120(undefined8 param_1,short *param_2,undefined8 param_3,short *param_4)

{
  wchar_t *pwVar1;
  ulonglong uVar2;
  char cVar3;
  int iVar4;
  uint uVar5;
  ulonglong uVar6;
  undefined8 uVar7;
  void *_Str;
  longlong lVar8;
  undefined8 uVar9;
  undefined2 *puVar10;
  wchar_t *pwVar11;
  wchar_t *pwVar12;
  FILE *_File;
  longlong lVar13;
  ulonglong uVar14;
  undefined1 auStack_2d8 [32];
  undefined8 local_2b8;
  undefined4 local_2b0;
  undefined8 local_2a8;
  undefined4 local_2a0;
  undefined4 local_298 [2];
  void *local_290;
  undefined8 local_288;
  undefined2 local_280;
  undefined6 uStack_27e;
  undefined8 local_270;
  ulonglong local_268;
  wchar_t local_260;
  undefined6 uStack_25e;
  longlong local_250;
  ulonglong local_248;
  undefined2 local_240;
  undefined6 uStack_23e;
  undefined8 local_230;
  ulonglong local_228;
  undefined2 local_220;
  undefined6 uStack_21e;
  undefined8 local_210;
  ulonglong local_208;
  void *local_200 [3];
  ulonglong local_1e8;
  undefined2 local_1e0;
  undefined6 uStack_1de;
  undefined8 local_1d0;
  ulonglong local_1c8;
  int local_1c0;
  undefined1 local_1a8 [96];
  undefined1 local_148;
  undefined1 local_147 [271];
  ulonglong local_38;
  
  local_288 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_2d8;
  uVar6 = 0;
  if ((param_2 == (short *)0x0) || (param_4 == (short *)0x0)) {
    uVar6 = 0xe0000001;
  }
  else {
    local_228 = 7;
    local_230 = 0;
    local_240 = 0;
    if (*param_2 != 0) {
      lVar8 = -1;
      do {
        lVar8 = lVar8 + 1;
      } while (param_2[lVar8] != 0);
    }
    FUN_18003f2e0(&local_240);
    cVar3 = FUN_18003d700(&local_240);
    if (cVar3 == '\0') {
      uVar6 = 0xe0000203;
    }
    else {
      local_208 = 7;
      local_210 = 0;
      local_220 = 0;
      uVar14 = uVar6;
      if (*param_4 != 0) {
        uVar14 = 0xffffffffffffffff;
        do {
          uVar14 = uVar14 + 1;
        } while (param_4[uVar14] != 0);
      }
      FUN_18003f2e0(&local_220,param_4,uVar14);
      uVar7 = FUN_18003f430(local_200,param_4);
      cVar3 = FUN_18003d700(uVar7);
      if ((cVar3 == '\0') && (cVar3 = FUN_18015c960(&local_220), cVar3 == '\0')) {
        if (7 < local_208) {
          operator_delete((void *)CONCAT62(uStack_21e,local_220));
        }
        uVar6 = 0xe0000204;
      }
      else {
        _Str = (void *)thunk_FUN_1801e90b0(0x4000,&DAT_1802b1a11);
        local_290 = _Str;
        if (_Str == (void *)0x0) {
          if (7 < local_208) {
            operator_delete((void *)CONCAT62(uStack_21e,local_220));
          }
          uVar6 = 0xe0000002;
        }
        else {
          lVar8 = FUN_180160730(param_2);
          if (lVar8 == 0) {
            local_298[0] = 0x186ad;
                    /* WARNING: Subroutine does not return */
            _CxxThrowException(local_298,(ThrowInfo *)&DAT_1802a0578);
          }
          iVar4 = FUN_1801605d0(lVar8);
          uVar14 = uVar6;
          if (iVar4 == 0) {
            for (; (int)uVar14 < local_1c0; uVar14 = (ulonglong)((int)uVar14 + 1)) {
              local_148 = 0;
              memset(local_147,0,0x103);
              local_2a0 = 0;
              local_2a8 = 0;
              local_2b0 = 0;
              local_2b8 = 0;
              iVar4 = unzGetCurrentFileInfo64(lVar8,local_1a8,&local_148,0x104);
              if (iVar4 != 0) {
                uVar6 = 0xe0000201;
                break;
              }
              local_248 = 7;
              local_250 = 0;
              local_260 = L'\0';
              FUN_18003f2e0(&local_260,&DAT_18021eee0,0);
              local_268 = 7;
              local_270 = 0;
              local_280 = 0;
              FUN_18003f2e0(&local_280,&DAT_18021eee0,0);
              uVar7 = FUN_1800daac0(local_200,&local_148,DAT_1802a66c4 == 1);
              uVar9 = FUN_18003ece0(&local_240,&local_220,&DAT_18021da10);
              puVar10 = (undefined2 *)FUN_18003e750(&local_1e0,uVar9,uVar7);
              if (&local_280 != puVar10) {
                if (7 < local_268) {
                  operator_delete((void *)CONCAT62(uStack_27e,local_280));
                }
                local_268 = 7;
                local_270 = 0;
                local_280 = 0;
                FUN_18003ee10(&local_280,puVar10);
              }
              if (7 < local_1c8) {
                operator_delete((void *)CONCAT62(uStack_1de,local_1e0));
              }
              local_1c8 = 7;
              local_1d0 = 0;
              local_1e0 = 0;
              if (7 < local_228) {
                operator_delete((void *)CONCAT62(uStack_23e,local_240));
              }
              local_228 = 7;
              local_230 = 0;
              local_240 = 0;
              if (7 < local_1e8) {
                operator_delete(local_200[0]);
              }
              local_228 = 7;
              local_230 = 0;
              local_240 = 0;
              FUN_18003efa0(&local_240,&local_280,0,0xffffffffffffffff);
              uVar5 = FUN_18015cdf0(&local_240,&local_260);
              uVar2 = local_248;
              uVar6 = (ulonglong)uVar5;
              if (uVar5 != 0) {
LAB_18015c52a:
                if (7 < local_268) {
                  operator_delete((void *)CONCAT62(uStack_27e,local_280));
                }
                local_268 = 7;
                local_270 = 0;
                local_280 = 0;
                if (7 < local_248) {
                  operator_delete((void *)CONCAT62(uStack_25e,local_260));
                }
                break;
              }
              if (local_250 != 0) {
                pwVar1 = (wchar_t *)CONCAT62(uStack_25e,local_260);
                pwVar11 = &local_260;
                if (7 < local_248) {
                  pwVar11 = pwVar1;
                }
                pwVar11 = pwVar11 + local_250 + -1;
                while( true ) {
                  lVar13 = 1;
                  pwVar12 = L"\\";
                  do {
                    if (*pwVar12 == *pwVar11) {
                      pwVar12 = &local_260;
                      if (7 < uVar2) {
                        pwVar12 = pwVar1;
                      }
                      lVar13 = (longlong)pwVar11 - (longlong)pwVar12 >> 1;
                      goto LAB_18015c5fc;
                    }
                    pwVar12 = pwVar12 + 1;
                    lVar13 = lVar13 + -1;
                  } while (lVar13 != 0);
                  pwVar12 = (wchar_t *)FUN_18003ee00(&local_260);
                  if (pwVar11 == pwVar12) break;
                  pwVar11 = pwVar11 + -1;
                }
              }
              lVar13 = -1;
LAB_18015c5fc:
              puVar10 = (undefined2 *)FUN_18003ee80(&local_260,local_200,0,lVar13);
              if (&local_280 != puVar10) {
                if (7 < local_268) {
                  operator_delete((void *)CONCAT62(uStack_27e,local_280));
                }
                local_268 = 7;
                local_270 = 0;
                local_280 = 0;
                FUN_18003ee10(&local_280,puVar10);
              }
              if (7 < local_1e8) {
                operator_delete(local_200[0]);
              }
              puVar10 = &local_280;
              if (7 < local_268) {
                puVar10 = (undefined2 *)CONCAT62(uStack_27e,local_280);
              }
              uVar7 = FUN_18003f430(local_200,puVar10);
              cVar3 = FUN_18003d700(uVar7);
              if ((cVar3 == '\0') && (cVar3 = FUN_18015c960(&local_280), cVar3 == '\0'))
              goto LAB_18015c52a;
              pwVar11 = &local_260;
              if (7 < local_248) {
                pwVar11 = (wchar_t *)CONCAT62(uStack_25e,local_260);
              }
              uVar7 = FUN_18003f430(local_200,pwVar11);
              cVar3 = FUN_18003d700(uVar7);
              if (cVar3 != '\0') {
                pwVar11 = &local_260;
                if (7 < local_248) {
                  pwVar11 = (wchar_t *)CONCAT62(uStack_25e,local_260);
                }
                FUN_18003d770(pwVar11);
              }
              uVar5 = FUN_180160aa0(lVar8,0);
              uVar6 = (ulonglong)uVar5;
              pwVar11 = &local_260;
              if (7 < local_248) {
                pwVar11 = (wchar_t *)CONCAT62(uStack_25e,local_260);
              }
              _File = _wfopen(pwVar11,L"wb");
              if (_File == (FILE *)0x0) {
                uVar6 = 0xe0000001;
                goto LAB_18015c52a;
              }
              iVar4 = FUN_180160ef0(lVar8,_Str,0x4000);
              while (-1 < iVar4) {
                if (iVar4 == 0) goto LAB_18015c7aa;
                fwrite(_Str,1,(longlong)iVar4,_File);
                iVar4 = ferror(_File);
                if (iVar4 != 0) break;
                iVar4 = FUN_180160ef0(lVar8,_Str,0x4000);
              }
              uVar6 = 0x186ad;
LAB_18015c7aa:
              fclose(_File);
              FUN_1801604c0(lVar8);
              FUN_180160670(lVar8);
              if ((int)uVar6 != 0) goto LAB_18015c52a;
              if (7 < local_268) {
                operator_delete((void *)CONCAT62(uStack_27e,local_280));
              }
              local_268 = 7;
              local_270 = 0;
              local_280 = 0;
              if (7 < local_248) {
                operator_delete((void *)CONCAT62(uStack_25e,local_260));
              }
            }
          }
          else {
            uVar6 = 0x186ad;
          }
          unzClose(lVar8);
          if (_Str != (void *)0x0) {
            operator_delete__(_Str);
          }
          if (7 < local_208) {
            operator_delete((void *)CONCAT62(uStack_21e,local_220));
          }
        }
      }
    }
  }
  return uVar6;
}

