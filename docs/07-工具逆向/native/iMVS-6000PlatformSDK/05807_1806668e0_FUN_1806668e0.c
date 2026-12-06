
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_1806668e0(undefined8 param_1,longlong param_2,longlong param_3,void *param_4)

{
  void *pvVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  longlong lVar5;
  undefined1 *puVar7;
  undefined1 *puVar8;
  ulonglong uVar9;
  undefined1 auStack_c8 [32];
  void **local_a8;
  undefined4 *local_a0;
  undefined4 local_98 [2];
  void *local_90;
  undefined8 local_88;
  undefined1 local_80;
  undefined7 uStack_7f;
  size_t local_70;
  ulonglong local_68;
  undefined1 local_60;
  undefined7 uStack_5f;
  size_t local_50;
  ulonglong local_48;
  ulonglong local_40;
  longlong lVar6;
  
  local_88 = 0xfffffffffffffffe;
  local_40 = DAT_180c35580 ^ (ulonglong)auStack_c8;
  cVar2 = FUN_1805a2010(2);
  if (cVar2 != '\0') {
    uVar4 = FUN_1805a1d70();
    local_a8 = (void **)CONCAT44(local_a8._4_4_,0x79f);
    FUN_1805a1f10(uVar4,2,"[%s@%d] start","CServerManager::SM_GetSolutionVersion");
  }
  if (param_2 == 0) {
    cVar2 = FUN_1805a2010(4);
    if (cVar2 != '\0') {
      uVar4 = FUN_1805a1d70();
      local_a8 = (void **)CONCAT44(local_a8._4_4_,0x7a1);
      FUN_1805a1f10(uVar4,4,"[%s@%d] Assertion Failed: nullptr != strPath",
                    "CServerManager::SM_GetSolutionVersion");
    }
    return -0x1fffffff;
  }
  if (param_4 == (void *)0x0) {
    cVar2 = FUN_1805a2010(4);
    if (cVar2 == '\0') {
      return -0x1fffffff;
    }
    uVar4 = FUN_1805a1d70();
    local_a8 = (void **)CONCAT44(local_a8._4_4_,0x7a2);
    FUN_1805a1f10(uVar4,4,"[%s@%d] Assertion Failed: nullptr != pstSolutionVersionInfo",
                  "CServerManager::SM_GetSolutionVersion");
    return -0x1fffffff;
  }
  lVar5 = -1;
  do {
    lVar6 = lVar5;
    lVar5 = lVar6 + 1;
  } while (*(char *)(param_3 + lVar5) != '\0');
  if (0x20 < lVar6 + 2U) {
    cVar2 = FUN_1805a2010(4);
    if (cVar2 == '\0') {
      return -0x1fffffff;
    }
    uVar4 = FUN_1805a1d70();
    local_a8 = (void **)CONCAT44(local_a8._4_4_,0x7a3);
    FUN_1805a1f10(uVar4,4,
                  "[%s@%d] Assertion Failed: (strlen(strPassWord) + 1) <= IMVS_MAX_PASSWORD_LENGTH",
                  "CServerManager::SM_GetSolutionVersion");
    return -0x1fffffff;
  }
  memset(param_4,0,0x50);
  local_90 = (void *)0x0;
  local_98[0] = 0;
  cVar2 = FUN_1805a2010(2);
  if (cVar2 != '\0') {
    uVar4 = FUN_1805a1d70();
    local_a8 = (void **)CONCAT44(local_a8._4_4_,0x7ab);
    FUN_1805a1f10(uVar4,2,"[%s@%d] SDK: UncompressOneFile start.",
                  "CServerManager::SM_GetSolutionVersion");
  }
  FUN_1805aa220();
  local_a0 = local_98;
  local_a8 = &local_90;
  iVar3 = FUN_1805abb60();
  if (iVar3 != 0) {
    cVar2 = FUN_1805a2010(4);
    if (cVar2 != '\0') {
      uVar4 = FUN_1805a1d70();
      local_a0 = (undefined4 *)CONCAT44(local_a0._4_4_,iVar3);
      local_a8 = (void **)CONCAT44(local_a8._4_4_,0x7af);
      FUN_1805a1f10(uVar4,4,"[%s@%d] SDK: UncompressOneFile fail. nRet = [%x]",
                    "CServerManager::SM_GetSolutionVersion");
      return iVar3;
    }
    return iVar3;
  }
  cVar2 = FUN_1805a2010(2);
  if (cVar2 != '\0') {
    uVar4 = FUN_1805a1d70();
    local_a8 = (void **)CONCAT44(local_a8._4_4_,0x7b2);
    FUN_1805a1f10(uVar4,2,"[%s@%d] SDK: UncompressOneFile end.",
                  "CServerManager::SM_GetSolutionVersion");
  }
  pvVar1 = local_90;
  local_48 = 0xf;
  local_50 = 0;
  local_60 = 0;
  local_68 = 0xf;
  local_70 = 0;
  local_80 = 0;
  local_a8 = (void **)&local_80;
  iVar3 = FUN_180666590(param_1,local_90,local_98[0],&local_60);
  uVar9 = local_48;
  if (iVar3 == 0) {
    puVar7 = (undefined1 *)CONCAT71(uStack_5f,local_60);
    puVar8 = &local_60;
    if (0xf < local_48) {
      puVar8 = puVar7;
    }
    memcpy(param_4,puVar8,local_50);
    puVar8 = &local_80;
    if (0xf < local_68) {
      puVar8 = (undefined1 *)CONCAT71(uStack_7f,local_80);
    }
    memcpy((void *)((longlong)param_4 + 0x20),puVar8,local_70);
    if (0xf < local_68) {
      operator_delete((void *)CONCAT71(uStack_7f,local_80));
      puVar7 = (undefined1 *)CONCAT71(uStack_5f,local_60);
      uVar9 = local_48;
    }
    local_68 = 0xf;
    local_70 = 0;
    local_80 = 0;
    if (uVar9 < 0x10) goto LAB_180666c40;
  }
  else {
    cVar2 = FUN_1805a2010(4);
    if (cVar2 != '\0') {
      uVar4 = FUN_1805a1d70();
      local_a8 = (void **)CONCAT44(local_a8._4_4_,0x7bb);
      FUN_1805a1f10(uVar4,4,"[%s@%d] GetVersionFromXml fail.",
                    "CServerManager::SM_GetSolutionVersion");
    }
    if (0xf < local_68) {
      operator_delete((void *)CONCAT71(uStack_7f,local_80));
    }
    local_68 = 0xf;
    local_70 = 0;
    local_80 = 0;
    if (local_48 < 0x10) goto LAB_180666c40;
    puVar7 = (undefined1 *)CONCAT71(uStack_5f,local_60);
  }
  local_68 = 0xf;
  local_70 = 0;
  local_80 = 0;
  operator_delete(puVar7);
LAB_180666c40:
  if (pvVar1 != (void *)0x0) {
    operator_delete__(pvVar1);
  }
  cVar2 = FUN_1805a2010(2);
  if (cVar2 != '\0') {
    uVar4 = FUN_1805a1d70();
    local_a8 = (void **)CONCAT44(local_a8._4_4_,0x7eb);
    FUN_1805a1f10(uVar4,2,"[%s@%d] end","CServerManager::SM_GetSolutionVersion");
    return iVar3;
  }
  return iVar3;
}

