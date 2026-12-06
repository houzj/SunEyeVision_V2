
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_1800db450(longlong param_1,char param_2,undefined8 *param_3)

{
  undefined8 *puVar1;
  code *pcVar2;
  char cVar3;
  int iVar4;
  undefined8 uVar5;
  HANDLE pvVar6;
  undefined8 *puVar7;
  ulonglong uVar8;
  undefined1 auStack_68 [32];
  undefined4 local_48;
  int local_40;
  undefined1 local_38 [8];
  void *local_30 [3];
  ulonglong local_18;
  ulonglong local_10;
  
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_68;
  *(char *)(param_1 + 0x68) = param_2;
  if (param_2 != '\0') {
    if (param_3[2] == 0) {
      cVar3 = FUN_18001dbc0(4);
      if (cVar3 != '\0') {
        uVar5 = FUN_18001db50();
        local_48 = 0x39;
        FUN_180015b40(uVar5,4,"[%s@%d] Module path is empty","CPreLoadResource::Start");
      }
      return 0xe0000001;
    }
    pvVar6 = CreateEventW((LPSECURITY_ATTRIBUTES)0x0,1,0,(LPCWSTR)0x0);
    *(HANDLE *)(param_1 + 0x10) = pvVar6;
    if (pvVar6 == (HANDLE)0x0) {
      cVar3 = FUN_18001dbc0(4);
      if (cVar3 != '\0') {
        uVar5 = FUN_18001db50();
        local_48 = 0x40;
        FUN_180015b40(uVar5,4,"[%s@%d] Create event failed","CPreLoadResource::Start");
      }
      return 0xe0000002;
    }
    puVar1 = (undefined8 *)(param_1 + 0x18);
    if (puVar1 != param_3) {
      FUN_18003efa0(puVar1,param_3,0,0xffffffffffffffff);
    }
    uVar8 = *(longlong *)(param_1 + 0x28) - 1;
    if (*(ulonglong *)(param_1 + 0x28) <= uVar8) {
      std::_Xout_of_range("invalid string position");
      pcVar2 = (code *)swi(3);
      uVar5 = (*pcVar2)();
      return uVar5;
    }
    puVar7 = puVar1;
    if (7 < *(ulonglong *)(param_1 + 0x30)) {
      puVar7 = (undefined8 *)*puVar1;
    }
    if (*(short *)((longlong)puVar7 + uVar8 * 2) != 0x5c) {
      if (*(ulonglong *)(param_1 + 0x28) <= uVar8) {
        std::_Xout_of_range("invalid string position");
        pcVar2 = (code *)swi(3);
        uVar5 = (*pcVar2)();
        return uVar5;
      }
      puVar7 = puVar1;
      if (7 < *(ulonglong *)(param_1 + 0x30)) {
        puVar7 = (undefined8 *)*puVar1;
      }
      if (*(short *)((longlong)puVar7 + uVar8 * 2) != 0x2f) goto LAB_1800db5ca;
    }
    puVar7 = (undefined8 *)FUN_18003ee80(puVar1,local_30,0);
    if (puVar1 != puVar7) {
      FUN_1800790d0(puVar1,puVar7);
    }
    if (7 < local_18) {
      operator_delete(local_30[0]);
    }
  }
LAB_1800db5ca:
  FUN_1801e3930(local_38);
  FUN_1801e3990(local_38,0);
  iVar4 = FUN_1801e3f50(param_1,local_38,FUN_1800dad80,param_1);
  FUN_1801e38e0(local_38);
  if (iVar4 == 0) {
    uVar5 = 0;
  }
  else {
    cVar3 = FUN_18001dbc0(4);
    if (cVar3 != '\0') {
      uVar5 = FUN_18001db50();
      local_48 = 0x51;
      local_40 = iVar4;
      FUN_180015b40(uVar5,4,"[%s@%d] Create thread failed, return code:%d","CPreLoadResource::Start"
                   );
    }
    uVar5 = 0xe0000016;
  }
  return uVar5;
}

