
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* public: virtual int __cdecl CAbstractUserModule::LoadModuleData(struct LOAD_MODULE_DATA_PARAM
   const * __ptr64) __ptr64 */

int __thiscall
CAbstractUserModule::LoadModuleData(CAbstractUserModule *this,LOAD_MODULE_DATA_PARAM *param_1)

{
  LOAD_MODULE_DATA_PARAM *pLVar1;
  undefined4 uVar2;
  char cVar3;
  int iVar4;
  int iVar5;
  undefined8 uVar6;
  undefined8 *puVar7;
  LOAD_MODULE_DATA_PARAM *pLVar8;
  undefined1 auStack_b8 [32];
  undefined4 local_98;
  undefined4 local_90;
  LOAD_MODULE_DATA_PARAM *local_88;
  LOAD_MODULE_DATA_PARAM *local_80;
  undefined8 *local_78;
  undefined4 local_68 [2];
  undefined8 local_60;
  void *local_58 [3];
  ulonglong local_40;
  ulonglong local_38;
  
                    /* 0x130150  8
                       ?LoadModuleData@CAbstractUserModule@@UEAAHPEBULOAD_MODULE_DATA_PARAM@@@Z */
  local_60 = 0xfffffffffffffffe;
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_b8;
  if (param_1 == (LOAD_MODULE_DATA_PARAM *)0x0) {
    iVar4 = -0x1fffffff;
  }
  else {
    if (DAT_1802a66bc < 3) {
      local_68[0] = 0xffffffff;
      iVar4 = VM_M_GetModuleId(*(undefined8 *)(this + 8),local_68);
      if ((iVar4 != 0) && (cVar3 = FUN_18001dbc0(4), cVar3 != '\0')) {
        uVar6 = FUN_18001db50();
        local_98 = 0x42;
        FUN_180015b40(uVar6,4,"[%s@%d] Get module id failed","CAbstractUserModule::LoadModuleData");
      }
      uVar2 = local_68[0];
      iVar4 = 0;
      if (0 < *(int *)param_1) {
        do {
          if (0xff < iVar4) break;
          pLVar8 = param_1 + (longlong)iVar4 * 0x584 + 4;
          pLVar1 = pLVar8 + 0x104;
          iVar5 = (**(code **)(*(longlong *)this + 0x18))(this,pLVar8,pLVar1,0x400);
          if (iVar5 == 0) {
            cVar3 = FUN_18001dbc0(1);
            if (cVar3 != '\0') {
              uVar6 = FUN_18001db50();
              local_90 = uVar2;
              local_98 = 0x51;
              local_88 = pLVar8;
              local_80 = pLVar1;
              FUN_180015b40(uVar6,1,"[%s@%d] [Module %d]: SetParam, key: %s, value=%s",
                            "CAbstractUserModule::LoadModuleData");
            }
          }
          else {
            cVar3 = FUN_18001dbc0(4);
            if (cVar3 != '\0') {
              puVar7 = (undefined8 *)FUN_18008f870(local_58,iVar5);
              if (0xf < (ulonglong)puVar7[3]) {
                puVar7 = (undefined8 *)*puVar7;
              }
              uVar6 = FUN_18001db50();
              local_90 = uVar2;
              local_98 = 0x4d;
              local_88 = pLVar8;
              local_80 = pLVar1;
              local_78 = puVar7;
              FUN_180015b40(uVar6,4,
                            "[%s@%d] [Module %d]: SetParam error, key: %s, value=%s, error code=%s",
                            "CAbstractUserModule::LoadModuleData");
              if (0xf < local_40) {
                operator_delete(local_58[0]);
              }
            }
          }
          iVar4 = iVar4 + 1;
        } while (iVar4 < *(int *)param_1);
      }
    }
    iVar4 = 0;
  }
  return iVar4;
}

