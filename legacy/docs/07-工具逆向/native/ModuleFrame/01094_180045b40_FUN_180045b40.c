
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_180045b40(longlong param_1,undefined4 param_2,undefined8 param_3)

{
  char cVar1;
  BOOL BVar2;
  DWORD DVar3;
  undefined8 uVar4;
  HANDLE pvVar5;
  undefined8 uVar6;
  undefined1 auStack_108 [32];
  undefined8 local_e8;
  DWORD local_e0;
  undefined4 local_d8 [2];
  longlong local_d0;
  undefined1 local_c8 [16];
  undefined8 local_b8;
  undefined8 local_b0;
  undefined1 *local_a8;
  undefined8 local_a0;
  undefined1 local_98 [32];
  undefined1 local_78 [8];
  undefined2 local_70;
  undefined6 uStack_6e;
  undefined8 local_60;
  ulonglong local_58;
  void *local_40 [3];
  ulonglong local_28;
  ulonglong local_20;
  
  local_a0 = 0xfffffffffffffffe;
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_108;
  local_d8[0] = param_2;
  cVar1 = FUN_180057f30();
  if (cVar1 == '\0') {
    if (*(longlong *)(param_1 + 0x400) == 0) {
      pvVar5 = CreateEventW((LPSECURITY_ATTRIBUTES)0x0,1,0,(LPCWSTR)0x0);
      *(HANDLE *)(param_1 + 0x400) = pvVar5;
    }
    if (*(longlong *)(param_1 + 0x408) == 0) {
      pvVar5 = CreateEventW((LPSECURITY_ATTRIBUTES)0x0,1,0,(LPCWSTR)0x0);
      *(HANDLE *)(param_1 + 0x408) = pvVar5;
    }
    if ((*(HANDLE *)(param_1 + 0x400) == (HANDLE)0x0) || (*(longlong *)(param_1 + 0x408) == 0)) {
      cVar1 = FUN_18001dbc0(4);
      if (cVar1 != '\0') {
        DVar3 = GetLastError();
        uVar4 = FUN_18001db50();
        local_e8 = CONCAT44(local_e8._4_4_,0x608);
        local_e0 = DVar3;
        FUN_180015b40(uVar4,4,"[%s@%d] Create event object failed, sys error=%d",
                      "CControlDelegate::ImportGroupData");
      }
      uVar4 = 0xe0000002;
    }
    else {
      BVar2 = ResetEvent(*(HANDLE *)(param_1 + 0x400));
      if (BVar2 == 0) {
        GetLastError();
      }
      BVar2 = ResetEvent(*(HANDLE *)(param_1 + 0x408));
      if (BVar2 == 0) {
        GetLastError();
      }
      local_a8 = local_98;
      local_b0 = 0xf;
      local_b8 = 0;
      local_c8[0] = 0;
      local_d0 = param_1;
      FUN_180006470(local_c8,param_3,0,0xffffffffffffffff);
      local_e8 = FUN_1800daaf0(local_40,local_c8,DAT_1802a66c4 == 1);
      uVar4 = FUN_180070bd0(local_78,FUN_1800588c0,&local_d0,local_d8);
      uVar4 = FUN_180070c40(local_98,uVar4);
      uVar6 = FUN_18008e730();
      FUN_18015aed0(uVar6,uVar4,1);
      if (7 < local_58) {
        operator_delete((void *)CONCAT62(uStack_6e,local_70));
      }
      local_58 = 7;
      local_60 = 0;
      local_70 = 0;
      if (7 < local_28) {
        operator_delete(local_40[0]);
      }
      uVar4 = 0;
    }
  }
  else {
    cVar1 = FUN_18001dbc0(2);
    if (cVar1 != '\0') {
      uVar4 = FUN_18001db50();
      local_e8 = CONCAT44(local_e8._4_4_,0x5f8);
      FUN_180015b40(uVar4,2,"[%s@%d] Procedure is running, should stop it first",
                    "CControlDelegate::ImportGroupData");
    }
    uVar4 = 0xe0000300;
  }
  return uVar4;
}

