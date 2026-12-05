
undefined8 FUN_18012db30(undefined8 param_1,int *param_2,int param_3)

{
  char cVar1;
  int iVar2;
  int iVar3;
  undefined8 uVar4;
  undefined8 uVar5;
  undefined8 local_res8;
  undefined8 local_res10;
  
  local_res8 = param_1;
  if ((param_2 == (int *)0x0) || (param_3 != 1)) {
    cVar1 = FUN_18001dbc0(4);
    if (cVar1 != '\0') {
      uVar4 = FUN_18001db50();
      FUN_180015b40(uVar4,4,"[%s@%d] Param value is null",
                    "CUserModuleDelegate::NotifyDecGlobalCameraNum",0xf79);
    }
    uVar4 = 0xe0000001;
  }
  else {
    if ((DAT_1802b3ac8 & 1) == 0) {
      DAT_1802b3ac8 = DAT_1802b3ac8 | 1;
      FUN_1800b5450();
      atexit((_func_5014 *)&LAB_180202e80);
    }
    iVar3 = *param_2;
    local_res8 = CONCAT44(local_res8._4_4_,iVar3);
    if (iVar3 == -1) {
      cVar1 = FUN_18001dbc0(4);
      if (cVar1 != '\0') {
        uVar4 = FUN_18001db50();
        FUN_180015b40(uVar4,4,"[%s@%d] Invalid module handle, can not find any module from it",
                      "CUserModuleDelegate::NotifyDecGlobalCameraNum",0xf80);
      }
      uVar4 = 0xe0000006;
    }
    else {
      if ((DAT_1802b4550 & 1) == 0) {
        DAT_1802b4550 = DAT_1802b4550 | 1;
        LOCK();
        DAT_1802b4554 = 0;
        UNLOCK();
      }
      LOCK();
      DAT_1802b4554 = DAT_1802b4554 + -1;
      UNLOCK();
      if ((DAT_1802b4550 & 1) == 0) {
        DAT_1802b4550 = DAT_1802b4550 | 1;
        LOCK();
        DAT_1802b4554 = 0;
        UNLOCK();
      }
      if (DAT_1802b4554 < 0) {
        if ((DAT_1802b4550 & 1) == 0) {
          DAT_1802b4550 = DAT_1802b4550 | 1;
          LOCK();
          UNLOCK();
        }
        LOCK();
        DAT_1802b4554 = 0;
        UNLOCK();
      }
      uVar4 = FUN_18008fbd0();
      local_res10 = uVar4;
      iVar2 = _Mtx_lock(uVar4);
      if (iVar2 != 0) {
        std::_Throw_C_error(iVar2);
      }
      uVar5 = FUN_18008fb60();
      FUN_18006ded0(uVar5,&local_res8);
      cVar1 = FUN_18001dbc0(2);
      if (cVar1 != '\0') {
        if ((DAT_1802b4550 & 1) == 0) {
          DAT_1802b4550 = DAT_1802b4550 | 1;
          LOCK();
          DAT_1802b4554 = 0;
          UNLOCK();
        }
        iVar2 = DAT_1802b4554;
        uVar4 = FUN_18001db50();
        FUN_180015b40(uVar4,2,"[%s@%d] Global camera[%d] deleted, current global camera num=%d",
                      "CUserModuleDelegate::NotifyDecGlobalCameraNum",0xf8d,iVar3,iVar2);
        uVar4 = local_res10;
      }
      iVar3 = _Mtx_unlock(uVar4);
      if (iVar3 != 0) {
        std::_Throw_C_error(iVar3);
      }
      uVar4 = 0;
    }
  }
  return uVar4;
}

