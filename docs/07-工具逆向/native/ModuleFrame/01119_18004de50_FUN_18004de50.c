
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

ulonglong FUN_18004de50(undefined8 param_1,undefined8 param_2)

{
  char cVar1;
  int iVar2;
  undefined8 *puVar3;
  undefined8 *puVar4;
  undefined8 *extraout_RAX;
  undefined8 uVar5;
  undefined8 uVar6;
  wchar_t *_Path;
  LPCWSTR ******lpFileName;
  ulonglong uVar7;
  undefined1 auStack_378 [32];
  undefined4 local_358;
  undefined8 *local_350;
  DWORD local_348;
  undefined2 local_338 [8];
  undefined8 local_328;
  undefined8 local_320;
  undefined8 local_318;
  undefined8 local_310;
  undefined8 local_308;
  LPCWSTR *****local_300 [3];
  ulonglong local_2e8;
  void *local_2e0 [3];
  ulonglong local_2c8;
  undefined2 local_2c0;
  undefined6 uStack_2be;
  undefined8 local_2b0;
  ulonglong local_2a8;
  undefined2 local_2a0;
  undefined6 uStack_29e;
  undefined8 local_290;
  ulonglong local_288;
  undefined1 local_280;
  undefined7 uStack_27f;
  undefined8 local_270;
  ulonglong local_268;
  undefined2 local_260;
  undefined6 uStack_25e;
  undefined8 local_250;
  ulonglong local_248;
  char local_238;
  char local_237;
  char local_236;
  int local_38;
  ulonglong local_28;
  
  local_308 = 0xfffffffffffffffe;
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_378;
  local_318 = param_2;
  local_310 = param_1;
  puVar3 = (undefined8 *)FUN_180058050();
  if ((char)puVar3 != '\0') {
    local_238 = '\0';
    memset(&local_237,0,0x1ff);
    local_38 = 0;
    local_2a8 = 7;
    local_2b0 = 0;
    local_2c0 = 0;
    FUN_18003efa0(&local_2c0,param_2,0,0xffffffffffffffff);
    puVar3 = (undefined8 *)FUN_1800dabb0(&local_280,&local_2c0,1);
    if (0xf < (ulonglong)puVar3[3]) {
      puVar3 = (undefined8 *)*puVar3;
    }
    puVar4 = (undefined8 *)FUN_1800da790(puVar3,&local_238);
    puVar3 = puVar4;
    if (0xf < local_268) {
      operator_delete((void *)CONCAT71(uStack_27f,local_280));
      puVar3 = extraout_RAX;
    }
    local_268 = 0xf;
    local_270 = 0;
    local_280 = 0;
    if (puVar4 != (undefined8 *)0x0) {
      uVar7 = 1;
      do {
        if (((local_238 != DAT_18021dc78) || (local_237 != DAT_18021dc79)) &&
           ((local_238 != DAT_18021dc74 ||
            ((local_237 != DAT_18021dc75 || (local_236 != DAT_18021dc76)))))) {
          uVar5 = FUN_1800daac0(&local_260,&local_238,DAT_1802a66c4 == 1);
          uVar6 = FUN_18003ece0(&local_2a0,local_318,&DAT_18021dc58);
          FUN_18003e750(local_300,uVar6,uVar5);
          if (7 < local_288) {
            operator_delete((void *)CONCAT62(uStack_29e,local_2a0));
          }
          local_288 = 7;
          local_290 = 0;
          local_2a0 = 0;
          if (7 < local_248) {
            operator_delete((void *)CONCAT62(uStack_25e,local_260));
          }
          local_248 = 7;
          local_250 = 0;
          local_260 = 0;
          if (local_38 == 2) {
            cVar1 = FUN_18004de50(local_310,local_300);
            if (cVar1 == '\0') {
              cVar1 = FUN_18001dbc0(4);
              if (cVar1 != '\0') {
                local_320 = 7;
                local_328 = 0;
                local_338[0] = 0;
                FUN_18003efa0(local_338,local_300,0,0xffffffffffffffff);
                puVar3 = (undefined8 *)FUN_1800dabb0(local_2e0,local_338,1);
                local_348 = GetLastError();
                if (0xf < (ulonglong)puVar3[3]) {
                  puVar3 = (undefined8 *)*puVar3;
                }
                uVar5 = FUN_18001db50();
                local_358 = 0xb8b;
                local_350 = puVar3;
                FUN_180015b40(uVar5,4,"[%s@%d] Delete directory failed, path=%s, sys error=%d",
                              "CControlDelegate::DeleteDir");
LAB_18004e205:
                if (0xf < local_2c8) {
                  operator_delete(local_2e0[0]);
                }
              }
LAB_18004e216:
              uVar7 = 0;
              if (7 < local_2e8) {
                operator_delete(local_300[0]);
              }
              break;
            }
          }
          else {
            lpFileName = local_300;
            if (7 < local_2e8) {
              lpFileName = (LPCWSTR ******)local_300[0];
            }
            SetFileAttributesW((LPCWSTR)lpFileName,0x80);
            local_320 = 7;
            local_328 = 0;
            local_338[0] = 0;
            FUN_18003efa0(local_338,local_300,0,0xffffffffffffffff);
            puVar3 = (undefined8 *)FUN_1800dabb0(local_2e0,local_338,1);
            if (0xf < (ulonglong)puVar3[3]) {
              puVar3 = (undefined8 *)*puVar3;
            }
            iVar2 = FUN_1800daa40(puVar3);
            if (0xf < local_2c8) {
              operator_delete(local_2e0[0]);
            }
            if (iVar2 != 0) {
              cVar1 = FUN_18001dbc0(4);
              if (cVar1 != '\0') {
                local_320 = 7;
                local_328 = 0;
                local_338[0] = 0;
                FUN_18003efa0(local_338,local_300,0,0xffffffffffffffff);
                puVar3 = (undefined8 *)FUN_1800dabb0(local_2e0,local_338,1);
                local_348 = GetLastError();
                if (0xf < (ulonglong)puVar3[3]) {
                  puVar3 = (undefined8 *)*puVar3;
                }
                uVar5 = FUN_18001db50();
                local_358 = 0xb98;
                local_350 = puVar3;
                FUN_180015b40(uVar5,4,"[%s@%d] Delete file failed, path=%s, sys error=%d",
                              "CControlDelegate::DeleteDir");
                goto LAB_18004e205;
              }
              goto LAB_18004e216;
            }
          }
          if (7 < local_2e8) {
            operator_delete(local_300[0]);
          }
        }
        cVar1 = FUN_1800da950(puVar4,&local_238);
      } while (cVar1 != '\0');
      FindClose((HANDLE)*puVar4);
      operator_delete(puVar4);
      local_320 = 7;
      local_328 = 0;
      local_338[0] = 0;
      FUN_18003efa0(local_338,local_318,0,0xffffffffffffffff);
      puVar3 = (undefined8 *)FUN_1800dabb0(&local_2c0,local_338,1);
      if (0xf < (ulonglong)puVar3[3]) {
        puVar3 = (undefined8 *)*puVar3;
      }
      _Path = (wchar_t *)FUN_1800daac0(local_2e0,puVar3,DAT_1802a66c4 == 1);
      if (7 < *(ulonglong *)(_Path + 0xc)) {
        _Path = *(wchar_t **)_Path;
      }
      _wrmdir(_Path);
      if (7 < local_2c8) {
        operator_delete(local_2e0[0]);
      }
      if (local_2a8 < 0x10) {
        return uVar7;
      }
      operator_delete((void *)CONCAT62(uStack_2be,local_2c0));
      return uVar7;
    }
  }
  return (ulonglong)puVar3 & 0xffffffffffffff00;
}

