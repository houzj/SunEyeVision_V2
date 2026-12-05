
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_180047180(longlong *param_1,undefined8 param_2)

{
  char cVar1;
  BOOL BVar2;
  DWORD DVar3;
  undefined8 uVar4;
  HANDLE pvVar5;
  undefined8 uVar6;
  undefined1 auStack_e8 [32];
  undefined4 local_c8;
  DWORD local_c0;
  longlong *local_b8;
  undefined1 local_b0 [16];
  undefined8 local_a0;
  undefined8 local_98;
  undefined8 local_90;
  undefined1 *local_88;
  undefined1 local_80 [32];
  undefined1 local_60 [8];
  undefined2 local_58;
  undefined6 uStack_56;
  undefined8 local_48;
  ulonglong local_40;
  void *local_30 [3];
  ulonglong local_18;
  ulonglong local_10;
  
  local_90 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_e8;
  cVar1 = FUN_180057f30();
  if (cVar1 == '\0') {
    if (*param_1 == 0) {
      pvVar5 = CreateEventW((LPSECURITY_ATTRIBUTES)0x0,1,0,(LPCWSTR)0x0);
      *param_1 = (longlong)pvVar5;
    }
    if (param_1[1] == 0) {
      pvVar5 = CreateEventW((LPSECURITY_ATTRIBUTES)0x0,1,0,(LPCWSTR)0x0);
      param_1[1] = (longlong)pvVar5;
    }
    if (((HANDLE)*param_1 == (HANDLE)0x0) || (param_1[1] == 0)) {
      cVar1 = FUN_18001dbc0(4);
      if (cVar1 != '\0') {
        DVar3 = GetLastError();
        uVar4 = FUN_18001db50();
        local_c8 = 0x6f3;
        local_c0 = DVar3;
        FUN_180015b40(uVar4,4,"[%s@%d] Create event object failed, sys error=%d",
                      "CControlDelegate::LoadSolutionFromFile");
      }
      uVar4 = 0xe0000002;
    }
    else {
      BVar2 = ResetEvent((HANDLE)*param_1);
      if (BVar2 == 0) {
        GetLastError();
      }
      BVar2 = ResetEvent((HANDLE)param_1[1]);
      if (BVar2 == 0) {
        GetLastError();
      }
      local_88 = local_80;
      local_98 = 0xf;
      local_a0 = 0;
      local_b0[0] = 0;
      local_b8 = param_1;
      FUN_180006470(local_b0,param_2,0,0xffffffffffffffff);
      uVar4 = FUN_1800daaf0(local_30,local_b0,DAT_1802a66c4 == 1);
      uVar4 = FUN_180070d10(local_60,FUN_180047a20,&local_b8,uVar4);
      uVar4 = FUN_180070d60(local_80,uVar4);
      uVar6 = FUN_18008e730();
      FUN_18015aed0(uVar6,uVar4,1);
      if (7 < local_40) {
        operator_delete((void *)CONCAT62(uStack_56,local_58));
      }
      local_40 = 7;
      local_48 = 0;
      local_58 = 0;
      if (7 < local_18) {
        operator_delete(local_30[0]);
      }
      uVar4 = 0;
    }
  }
  else {
    cVar1 = FUN_18001dbc0(2);
    if (cVar1 != '\0') {
      uVar4 = FUN_18001db50();
      local_c8 = 0x6e3;
      FUN_180015b40(uVar4,2,"[%s@%d] Procedure is running, should stop it first",
                    "CControlDelegate::LoadSolutionFromFile");
    }
    uVar4 = 0xe0000300;
  }
  return uVar4;
}

