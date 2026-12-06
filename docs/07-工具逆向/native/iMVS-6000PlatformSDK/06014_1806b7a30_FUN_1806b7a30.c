
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1806b7a30(undefined8 param_1,int param_2)

{
  longlong lVar1;
  char cVar2;
  int iVar3;
  undefined8 uVar4;
  longlong lVar5;
  undefined1 auStack_458 [32];
  undefined4 local_438;
  int local_430;
  int local_428;
  int local_424 [3];
  char local_418 [1024];
  ulonglong local_18;
  
  local_424[1] = -2;
  local_424[2] = -1;
  local_18 = DAT_180c35580 ^ (ulonglong)auStack_458;
  cVar2 = FUN_1805a2010(2);
  if (cVar2 != '\0') {
    uVar4 = FUN_1805a1d70();
    local_438 = 0x58d3;
    FUN_1805a1f10(uVar4,2,"[%s@%d] start.","CServerManager::SM_SetDefaultParamList");
  }
  local_428 = 0xe00000ff;
  local_418[0] = '\0';
  memset(local_418 + 1,0,0x3ff);
  local_438 = 0x419;
  local_430 = param_2;
  _snprintf_s(local_418,0x400,0x3ff,"%d-%u");
  lVar5 = -1;
  do {
    lVar1 = lVar5 + 1;
    lVar5 = lVar5 + 1;
  } while (local_418[lVar1] != '\0');
  iVar3 = FUN_1806c0160(param_1,local_418);
  local_428 = iVar3;
  if (iVar3 != 0) {
    cVar2 = FUN_1805a2010(4);
    if (cVar2 != '\0') {
      uVar4 = FUN_1805a1d70();
      local_438 = 0x58e1;
      local_430 = iVar3;
      FUN_1805a1f10(uVar4,4,"[%s@%d] SDK: SendCommand fail. nRet = [%x]",
                    "CServerManager::SM_SetDefaultParamList");
    }
    local_424[0] = iVar3;
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(local_424,(ThrowInfo *)&DAT_180c23cc0);
  }
  cVar2 = FUN_1805a2010(2);
  if (cVar2 != '\0') {
    uVar4 = FUN_1805a1d70();
    local_438 = 0x58eb;
    FUN_1805a1f10(uVar4,2,"[%s@%d] end.","CServerManager::SM_SetDefaultParamList");
  }
  return 0;
}

