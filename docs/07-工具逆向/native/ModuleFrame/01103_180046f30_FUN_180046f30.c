
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_180046f30(longlong *param_1,undefined8 param_2)

{
  longlong *plVar1;
  char cVar2;
  BOOL BVar3;
  DWORD DVar4;
  HANDLE pvVar5;
  undefined8 uVar6;
  longlong *plVar7;
  undefined1 auStack_118 [32];
  undefined4 local_f8;
  DWORD local_f0;
  longlong *local_e8;
  undefined1 *local_e0;
  undefined1 local_d8 [16];
  undefined8 local_c8;
  undefined8 local_c0;
  undefined1 local_b8 [24];
  undefined8 local_a0;
  undefined8 local_98;
  undefined1 local_90 [32];
  undefined1 local_70 [8];
  undefined2 local_68;
  undefined6 uStack_66;
  undefined8 local_58;
  ulonglong local_50;
  void *local_40 [3];
  ulonglong local_28;
  ulonglong local_20;
  
  local_98 = 0xfffffffffffffffe;
  local_20 = DAT_1802a6230 ^ (ulonglong)auStack_118;
  if (param_1[2] == 0) {
    pvVar5 = CreateEventW((LPSECURITY_ATTRIBUTES)0x0,1,0,(LPCWSTR)0x0);
    param_1[2] = (longlong)pvVar5;
  }
  if (param_1[3] == 0) {
    pvVar5 = CreateEventW((LPSECURITY_ATTRIBUTES)0x0,1,0,(LPCWSTR)0x0);
    param_1[3] = (longlong)pvVar5;
  }
  if (((HANDLE)param_1[2] == (HANDLE)0x0) || (param_1[3] == 0)) {
    cVar2 = FUN_18001dbc0(4);
    if (cVar2 != '\0') {
      DVar4 = GetLastError();
      uVar6 = FUN_18001db50();
      local_f8 = 0x6d2;
      local_f0 = DVar4;
      FUN_180015b40(uVar6,4,"[%s@%d] Create event object failed, sys error=%d",
                    "CControlDelegate::SaveSolutionToFile");
    }
    uVar6 = 0xe0000002;
  }
  else {
    BVar3 = ResetEvent((HANDLE)param_1[2]);
    if (BVar3 == 0) {
      GetLastError();
    }
    BVar3 = ResetEvent((HANDLE)param_1[3]);
    if (BVar3 == 0) {
      GetLastError();
    }
    local_e0 = local_90;
    local_c0 = 0xf;
    local_c8 = 0;
    local_d8[0] = 0;
    local_e8 = param_1;
    FUN_180006470(local_d8,param_2,0,0xffffffffffffffff);
    uVar6 = FUN_1800daaf0(local_40,local_d8,DAT_1802a66c4 == 1);
    uVar6 = FUN_180070d10(local_70,FUN_180049430,&local_e8,uVar6);
    plVar7 = (longlong *)FUN_180070d60(local_90,uVar6);
    local_e8 = plVar7;
    if ((DAT_1802b3980 & 1) == 0) {
      DAT_1802b3980 = DAT_1802b3980 | 1;
      FUN_18015adb0();
      atexit(FUN_180202e30);
    }
    local_e0 = local_b8;
    local_a0 = 0;
    FUN_1800f3f70(local_b8,plVar7);
    FUN_1800fbd60(&DAT_1802b3998,local_b8);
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
    if (7 < local_50) {
      operator_delete((void *)CONCAT62(uStack_66,local_68));
    }
    local_50 = 7;
    local_58 = 0;
    local_68 = 0;
    if (7 < local_28) {
      operator_delete(local_40[0]);
    }
    uVar6 = 0;
  }
  return uVar6;
}

