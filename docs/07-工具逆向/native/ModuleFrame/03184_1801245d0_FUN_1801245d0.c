
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8
FUN_1801245d0(undefined8 param_1,int *param_2,undefined4 param_3,longlong param_4,int param_5)

{
  int iVar1;
  double dVar2;
  double dVar3;
  char cVar4;
  undefined8 uVar5;
  undefined8 uVar6;
  undefined1 auStack_128 [32];
  undefined4 local_108;
  int local_100;
  undefined4 local_f8;
  double local_f0;
  int local_e8;
  undefined4 local_e4;
  longlong local_e0;
  int local_d8;
  ulonglong local_48;
  
  local_48 = DAT_1802a6230 ^ (ulonglong)auStack_128;
  if ((param_2 == (int *)0x0) || (param_4 == 0)) {
    cVar4 = FUN_18001dbc0(4);
    if (cVar4 != '\0') {
      uVar5 = FUN_18001db50();
      local_108 = 0x77c;
      FUN_180015b40(uVar5,4,"[%s@%d] Param value is null","CUserModuleDelegate::ReportData");
    }
    return 0xe0000001;
  }
  if (0x800 < param_5) {
    return 0xe000001a;
  }
  FUN_18008e770();
  iVar1 = *param_2;
  if (iVar1 != -1) {
    memset(&local_e8,0,0x98);
    local_d8 = param_5;
    local_e8 = iVar1;
    local_e4 = param_3;
    local_e0 = param_4;
    dVar3 = (double)FUN_18008f940();
    if (DAT_1802b22a0 == 1) {
      if (PTR_FUN_1802a6258 != (undefined *)0x0) {
        (*(code *)PTR_FUN_1802a6258)(7,&local_e8,DAT_1802b2180);
      }
    }
    else if (PTR_FUN_1802a6250 == (undefined *)0x0) {
      cVar4 = FUN_18001dbc0(3);
      if (cVar4 != '\0') {
        uVar5 = FUN_18001db50();
        local_108 = 0x46;
        FUN_180015b40(uVar5,3,"[%s@%d] ReportCustomData m_sFnCustomDataCallback is null",
                      "CCallbackMgr::ReportCustomData");
      }
    }
    else {
      (*(code *)PTR_FUN_1802a6250)(7,&local_e8,DAT_1802b2170);
    }
    dVar2 = (double)FUN_18008f940();
    if (dVar2 - dVar3 <= DAT_18023a6f0) {
      cVar4 = FUN_18001dbc0(1);
      if (cVar4 == '\0') {
        return 0;
      }
      uVar5 = FUN_18001db50();
      uVar6 = 1;
      local_108 = 0x7a6;
    }
    else {
      cVar4 = FUN_18001dbc0(2);
      if (cVar4 == '\0') {
        return 0;
      }
      uVar5 = FUN_18001db50();
      uVar6 = 2;
      local_108 = 0x7a2;
    }
    local_100 = iVar1;
    local_f8 = param_3;
    local_f0 = dVar2 - dVar3;
    FUN_180015b40(uVar5,uVar6,"[%s@%d] Module[%d] report event %d, use time %lfms",
                  "CUserModuleDelegate::ReportData");
    return 0;
  }
  cVar4 = FUN_18001dbc0(4);
  if (cVar4 != '\0') {
    uVar5 = FUN_18001db50();
    local_108 = 0x788;
    FUN_180015b40(uVar5,4,"[%s@%d] Invalid module handle, can not find any module from it",
                  "CUserModuleDelegate::ReportData");
  }
  return 0xe0000006;
}

