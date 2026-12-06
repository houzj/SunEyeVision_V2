
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_180061970(longlong *param_1,undefined8 param_2,undefined8 param_3)

{
  longlong *plVar1;
  char cVar2;
  BOOL BVar3;
  DWORD DVar4;
  HANDLE pvVar5;
  undefined8 uVar6;
  longlong *plVar7;
  undefined1 auStack_148 [32];
  undefined8 local_128;
  DWORD local_120;
  longlong *local_118;
  undefined1 *local_110;
  undefined1 local_108 [16];
  undefined8 local_f8;
  undefined8 local_f0;
  undefined1 local_e8 [24];
  undefined8 local_d0;
  undefined8 local_c8;
  undefined1 local_c0 [40];
  undefined1 local_98 [8];
  undefined2 local_90;
  undefined6 uStack_8e;
  undefined8 local_80;
  ulonglong local_78;
  undefined8 *local_70 [3];
  void *local_58 [3];
  ulonglong local_40;
  ulonglong local_38;
  
  local_c8 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_148;
  if (param_1[0x90] == 0) {
    pvVar5 = CreateEventW((LPSECURITY_ATTRIBUTES)0x0,1,0,(LPCWSTR)0x0);
    param_1[0x90] = (longlong)pvVar5;
  }
  if (param_1[0x91] == 0) {
    pvVar5 = CreateEventW((LPSECURITY_ATTRIBUTES)0x0,1,0,(LPCWSTR)0x0);
    param_1[0x91] = (longlong)pvVar5;
  }
  if (((HANDLE)param_1[0x90] == (HANDLE)0x0) || (param_1[0x91] == 0)) {
    cVar2 = FUN_18001dbc0(4);
    if (cVar2 != '\0') {
      DVar4 = GetLastError();
      uVar6 = FUN_18001db50();
      local_128 = CONCAT44(local_128._4_4_,0x1840);
      local_120 = DVar4;
      FUN_180015b40(uVar6,4,"[%s@%d] Create event object failed, sys error=%d",
                    "CControlDelegate::ImportProcedureData");
    }
    uVar6 = 0xe0000002;
  }
  else {
    BVar3 = ResetEvent((HANDLE)param_1[0x90]);
    if (BVar3 == 0) {
      GetLastError();
    }
    BVar3 = ResetEvent((HANDLE)param_1[0x91]);
    if (BVar3 == 0) {
      GetLastError();
    }
    local_110 = local_c0;
    local_f0 = 0xf;
    local_f8 = 0;
    local_108[0] = 0;
    local_118 = param_1;
    FUN_180006470(local_108,param_3,0,0xffffffffffffffff);
    local_128 = FUN_1800daaf0(local_58,local_108,DAT_1802a66c4 == 1);
    uVar6 = FUN_180071910(local_98,FUN_180061de0,&local_118,param_2);
    plVar7 = (longlong *)FUN_1800719a0(local_c0,uVar6);
    local_118 = plVar7;
    if ((DAT_1802b3980 & 1) == 0) {
      DAT_1802b3980 = DAT_1802b3980 | 1;
      FUN_18015adb0();
      atexit(FUN_180202e30);
    }
    local_110 = local_e8;
    local_d0 = 0;
    FUN_1800f3f70(local_e8,plVar7);
    FUN_1800fbd60(&DAT_1802b3998,local_e8);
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
    FUN_18006f0c0(local_70,&local_110,*local_70[0],local_70[0]);
    operator_delete(local_70[0]);
    if (7 < local_78) {
      operator_delete((void *)CONCAT62(uStack_8e,local_90));
    }
    local_78 = 7;
    local_80 = 0;
    local_90 = 0;
    if (7 < local_40) {
      operator_delete(local_58[0]);
    }
    uVar6 = 0;
  }
  return uVar6;
}

