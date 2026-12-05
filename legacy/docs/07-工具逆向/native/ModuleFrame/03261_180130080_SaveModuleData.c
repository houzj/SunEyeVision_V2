
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */
/* public: virtual int __cdecl CAbstractUserModule::SaveModuleData(struct SAVE_MODULE_DATA_PARAM *
   __ptr64) __ptr64 */

int __thiscall
CAbstractUserModule::SaveModuleData(CAbstractUserModule *this,SAVE_MODULE_DATA_PARAM *param_1)

{
  char cVar1;
  int iVar2;
  undefined8 uVar3;
  undefined1 auStack_68 [32];
  undefined4 local_48;
  undefined8 *local_40;
  undefined8 local_38;
  void *local_30 [3];
  ulonglong local_18;
  ulonglong local_10;
  
                    /* 0x130080  9
                       ?SaveModuleData@CAbstractUserModule@@UEAAHPEAUSAVE_MODULE_DATA_PARAM@@@Z */
  local_38 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_68;
  if (param_1 == (SAVE_MODULE_DATA_PARAM *)0x0) {
    iVar2 = -0x1fffffff;
  }
  else {
    iVar2 = (**(code **)(*(longlong *)this + 0x20))();
    if ((iVar2 != 0) && (cVar1 = FUN_18001dbc0(4), cVar1 != '\0')) {
      local_40 = (undefined8 *)FUN_18008f870(local_30,iVar2);
      if (0xf < (ulonglong)local_40[3]) {
        local_40 = (undefined8 *)*local_40;
      }
      uVar3 = FUN_18001db50();
      local_48 = 0x2e;
      FUN_180015b40(uVar3,4,"[%s@%d] GetAllParamList, error code=%s",
                    "CAbstractUserModule::SaveModuleData");
      if (0xf < local_18) {
        operator_delete(local_30[0]);
      }
    }
  }
  return iVar2;
}

