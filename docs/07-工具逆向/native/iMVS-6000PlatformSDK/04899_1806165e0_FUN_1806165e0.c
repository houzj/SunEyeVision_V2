
int FUN_1806165e0(longlong param_1,int param_2,int param_3)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  longlong lVar4;
  undefined4 uVar5;
  undefined8 uVar6;
  undefined4 local_88;
  undefined2 local_84 [44];
  undefined4 local_2c;
  int local_24;
  
  uVar6 = 0xfffffffffffffffe;
  cVar1 = FUN_1805a2010(2);
  if (cVar1 != '\0') {
    uVar3 = FUN_1805a1d70();
    FUN_1805a1f10(uVar3,2,"[%s@%d] [Init] begin. nHandleType:[%d]","CClientManager::PF_CreateHandle"
                  ,0x75e,param_3,uVar6);
  }
  FUN_180613270(param_1);
  *(int *)(param_1 + 0x90) = param_3;
  memset(local_84,0,0x78);
  local_88 = 0x7f000001;
  if (param_2 == 0) {
    if ((DAT_180ca02c8 & 1) == 0) {
      DAT_180ca02c8 = DAT_180ca02c8 | 1;
      FUN_180660740();
      atexit((_func_5014 *)&LAB_180a2a970);
    }
    iVar2 = FUN_1806bd9f0();
    if ((iVar2 != 0) && (cVar1 = FUN_1805a2010(4), cVar1 != '\0')) {
      uVar6 = FUN_1805a1d70();
      FUN_1805a1f10(uVar6,4,"[%s@%d] [Init] SDK: SM_SP_InitGLobalScript fail. nRet = [%x]",
                    "CClientManager::PF_CreateHandle",0x7a7,iVar2);
    }
    local_84[0] = *(undefined2 *)(param_1 + 0x8c);
    local_24 = 1;
    local_2c = 1;
    if ((DAT_180ca02c8 & 1) == 0) {
      DAT_180ca02c8 = DAT_180ca02c8 | 1;
      FUN_180660740();
      atexit((_func_5014 *)&LAB_180a2a970);
    }
    iVar2 = FUN_180662c50(&DAT_180ca02d0,&local_88,*(undefined4 *)(param_1 + 0x88),0);
    if (iVar2 == 0) goto LAB_1806169c1;
    if ((DAT_180ca02c8 & 1) == 0) {
      DAT_180ca02c8 = DAT_180ca02c8 | 1;
      FUN_180660740();
      atexit((_func_5014 *)&LAB_180a2a970);
    }
    DAT_180cacc38 = iVar2;
    cVar1 = FUN_1805a2010(4);
    if (cVar1 == '\0') {
      return iVar2;
    }
    uVar6 = FUN_1805a1d70();
    uVar5 = 0x7b5;
    goto LAB_180616876;
  }
  if (param_3 == 2) {
    if ((DAT_180ca02c8 & 1) == 0) {
      DAT_180ca02c8 = DAT_180ca02c8 | 1;
      FUN_180660740();
      atexit((_func_5014 *)&LAB_180a2a970);
    }
    if (DAT_180cacc3c == 0) goto LAB_1806166b6;
    lVar4 = FUN_180661110();
    local_84[0] = *(undefined2 *)(lVar4 + 0xc96c);
  }
  else {
LAB_1806166b6:
    cVar1 = FUN_1805a2010(2);
    local_84[0] = (short)param_2;
    if (cVar1 != '\0') {
      uVar6 = FUN_1805a1d70();
      FUN_1805a1f10(uVar6,2,"[%s@%d] [Init] SDK: Third software start server by exe.",
                    "CClientManager::PF_CreateHandle",0x780);
    }
  }
  if ((DAT_180ca02c8 & 1) == 0) {
    DAT_180ca02c8 = DAT_180ca02c8 | 1;
    FUN_180660740();
    atexit((_func_5014 *)&LAB_180a2a970);
  }
  iVar2 = FUN_1806bd9f0();
  if ((iVar2 != 0) && (cVar1 = FUN_1805a2010(4), cVar1 != '\0')) {
    uVar6 = FUN_1805a1d70();
    FUN_1805a1f10(uVar6,4,"[%s@%d] [Init] SDK: SM_SP_InitGLobalScript fail. nRet = [%x]",
                  "CClientManager::PF_CreateHandle",0x787,iVar2);
  }
  local_2c = 1;
  local_24 = param_3;
  if (param_2 == 0x15b4) {
    if ((DAT_180ca02c8 & 1) == 0) {
      DAT_180ca02c8 = DAT_180ca02c8 | 1;
      FUN_180660740();
      atexit((_func_5014 *)&LAB_180a2a970);
    }
    uVar5 = 0;
  }
  else {
    cVar1 = FUN_1805a2010(2);
    if (cVar1 != '\0') {
      uVar6 = FUN_1805a1d70();
      FUN_1805a1f10(uVar6,2,"[%s@%d] [Init] SDK: Init server by exe. Server proc id:[%u]",
                    "CClientManager::PF_CreateHandle",0x78f,*(undefined4 *)(param_1 + 0x318));
    }
    if ((DAT_180ca02c8 & 1) == 0) {
      DAT_180ca02c8 = DAT_180ca02c8 | 1;
      FUN_180660740();
      atexit((_func_5014 *)&LAB_180a2a970);
    }
    uVar5 = *(undefined4 *)(param_1 + 0x318);
  }
  iVar2 = FUN_180662c50(&DAT_180ca02d0,&local_88,uVar5,0);
  if (iVar2 == 0) {
LAB_1806169c1:
    if (param_3 != 2) {
      if ((DAT_180ca02c8 & 1) == 0) {
        DAT_180ca02c8 = DAT_180ca02c8 | 1;
        FUN_180660740();
        atexit((_func_5014 *)&LAB_180a2a970);
      }
      iVar2 = FUN_18069ca80(&DAT_180ca02d0,2,0);
      if ((iVar2 != 0) && (cVar1 = FUN_1805a2010(3), cVar1 != '\0')) {
        uVar6 = FUN_1805a1d70();
        FUN_1805a1f10(uVar6,3,"[%s@%d] [Init] SDK: SetAllReportModuleResult fail. nRet = [%x]",
                      "CClientManager::PF_CreateHandle",0x7c0,iVar2);
      }
    }
    if ((DAT_180ca02c8 & 1) == 0) {
      DAT_180ca02c8 = DAT_180ca02c8 | 1;
      FUN_180660740();
      atexit((_func_5014 *)&LAB_180a2a970);
    }
    iVar2 = FUN_1806b6d10(&DAT_180ca02d0);
    if ((iVar2 != 0) && (cVar1 = FUN_1805a2010(3), cVar1 != '\0')) {
      uVar6 = FUN_1805a1d70();
      FUN_1805a1f10(uVar6,3,"[%s@%d] [Init] SDK: SM_InitProcedureReentrant fail. nRet = [%x]",
                    "CClientManager::PF_CreateHandle",0x7c8,iVar2);
    }
    cVar1 = FUN_1805a2010(2);
    if (cVar1 != '\0') {
      uVar6 = FUN_1805a1d70();
      FUN_1805a1f10(uVar6,2,"[%s@%d] [Init] [End] end.","CClientManager::PF_CreateHandle",0x7cb);
    }
    return 0;
  }
  if ((DAT_180ca02c8 & 1) == 0) {
    DAT_180ca02c8 = DAT_180ca02c8 | 1;
    FUN_180660740();
    atexit((_func_5014 *)&LAB_180a2a970);
  }
  DAT_180cacc38 = iVar2;
  cVar1 = FUN_1805a2010(4);
  if (cVar1 == '\0') {
    return iVar2;
  }
  uVar6 = FUN_1805a1d70();
  uVar5 = 0x79e;
LAB_180616876:
  FUN_1805a1f10(uVar6,4,"[%s@%d] [Init] SDK: PF_CreateHandle SM_Init fail. nRet = [%x]",
                "CClientManager::PF_CreateHandle",uVar5,iVar2);
  return iVar2;
}

