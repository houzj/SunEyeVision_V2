
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_180045890(longlong *param_1,undefined4 param_2,undefined8 param_3)

{
  longlong *plVar1;
  char cVar2;
  BOOL BVar3;
  DWORD DVar4;
  HANDLE pvVar5;
  undefined8 uVar6;
  longlong *plVar7;
  undefined1 auStack_128 [32];
  undefined8 local_108;
  DWORD local_100;
  undefined4 local_f8 [2];
  longlong *local_f0;
  undefined1 *local_e8;
  undefined1 local_e0 [16];
  undefined8 local_d0;
  undefined8 local_c8;
  undefined1 local_c0 [24];
  undefined8 local_a8;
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
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_128;
  local_f8[0] = param_2;
  if (param_1[0x82] == 0) {
    pvVar5 = CreateEventW((LPSECURITY_ATTRIBUTES)0x0,1,0,(LPCWSTR)0x0);
    param_1[0x82] = (longlong)pvVar5;
  }
  if (param_1[0x83] == 0) {
    pvVar5 = CreateEventW((LPSECURITY_ATTRIBUTES)0x0,1,0,(LPCWSTR)0x0);
    param_1[0x83] = (longlong)pvVar5;
  }
  if (((HANDLE)param_1[0x82] == (HANDLE)0x0) || (param_1[0x83] == 0)) {
    cVar2 = FUN_18001dbc0(4);
    if (cVar2 != '\0') {
      DVar4 = GetLastError();
      uVar6 = FUN_18001db50();
      local_108 = CONCAT44(local_108._4_4_,0x5e6);
      local_100 = DVar4;
      FUN_180015b40(uVar6,4,"[%s@%d] Create event object failed, sys error=%d",
                    "CControlDelegate::ExportGroupData");
    }
    uVar6 = 0xe0000002;
  }
  else {
    BVar3 = ResetEvent((HANDLE)param_1[0x82]);
    if (BVar3 == 0) {
      GetLastError();
    }
    BVar3 = ResetEvent((HANDLE)param_1[0x83]);
    if (BVar3 == 0) {
      GetLastError();
    }
    local_e8 = local_98;
    local_c8 = 0xf;
    local_d0 = 0;
    local_e0[0] = 0;
    local_f0 = param_1;
    FUN_180006470(local_e0,param_3,0,0xffffffffffffffff);
    local_108 = FUN_1800daaf0(local_40,local_e0,DAT_1802a66c4 == 1);
    uVar6 = FUN_180070bd0(local_78,FUN_18005a140,&local_f0,local_f8);
    plVar7 = (longlong *)FUN_180070c40(local_98,uVar6);
    local_f0 = plVar7;
    if ((DAT_1802b3980 & 1) == 0) {
      DAT_1802b3980 = DAT_1802b3980 | 1;
      FUN_18015adb0();
      atexit(FUN_180202e30);
    }
    local_e8 = local_c0;
    local_a8 = 0;
    FUN_1800f3f70(local_c0,plVar7);
    FUN_1800fbd60(&DAT_1802b3998,local_c0);
    plVar1 = (longlong *)plVar7[3];
    if (plVar1 != (longlong *)0x0) {
      (**(code **)(*plVar1 + 0x20))(plVar1,plVar1 != plVar7);
      plVar7[3] = 0;
    }
    plVar1 = (longlong *)plVar7[3];
    if (plVar1 != (longlong *)0x0) {
      (**(code **)(*plVar1 + 0x20))(plVar1,plVar1 != plVar7);
      plVar7[3] = 0;
    }
    if (7 < local_58) {
      operator_delete((void *)CONCAT62(uStack_6e,local_70));
    }
    local_58 = 7;
    local_60 = 0;
    local_70 = 0;
    if (7 < local_28) {
      operator_delete(local_40[0]);
    }
    uVar6 = 0;
  }
  return uVar6;
}

