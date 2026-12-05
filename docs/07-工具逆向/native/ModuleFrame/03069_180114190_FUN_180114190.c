
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

int FUN_180114190(longlong param_1,undefined4 param_2,undefined4 param_3,undefined8 *param_4,
                 undefined8 *param_5,undefined8 *param_6)

{
  longlong lVar1;
  undefined4 uVar2;
  char cVar3;
  int iVar4;
  int iVar5;
  undefined8 uVar6;
  undefined8 *puVar7;
  undefined8 *puVar8;
  undefined1 auStack_508 [32];
  undefined1 *local_4e8;
  undefined4 local_4e0;
  undefined8 *local_4d8;
  undefined8 *local_4d0;
  undefined8 *local_4c8;
  undefined4 local_4c0;
  undefined8 *local_4b8;
  undefined8 *local_4b0;
  undefined4 local_4a8;
  undefined4 local_4a4;
  undefined8 *local_4a0;
  undefined1 *local_498;
  undefined4 local_490;
  undefined1 local_488 [16];
  undefined8 local_478;
  undefined8 local_470;
  undefined1 local_468 [16];
  undefined8 local_458;
  undefined8 local_450;
  undefined8 local_448;
  longlong local_440;
  undefined8 *local_438;
  undefined8 *local_430;
  undefined8 *local_428;
  undefined1 local_420;
  undefined7 uStack_41f;
  undefined8 local_410;
  ulonglong local_408;
  undefined1 local_400;
  undefined7 uStack_3ff;
  undefined8 local_3f0;
  ulonglong local_3e8;
  undefined4 local_3d8;
  undefined4 local_3d4;
  char local_3d0 [64];
  undefined4 local_390;
  char local_38c [40];
  char local_364 [20];
  char local_350 [236];
  int local_264;
  undefined4 local_250;
  int local_24c;
  ulonglong local_58;
  
  local_448 = 0xfffffffffffffffe;
  local_58 = DAT_1802a6230 ^ (ulonglong)auStack_508;
  local_438 = param_5;
  local_428 = param_6;
  lVar1 = param_1 + 0x140;
  local_4a4 = param_3;
  local_490 = param_2;
  local_440 = lVar1;
  local_430 = param_4;
  iVar4 = _Mtx_lock(lVar1);
  if (iVar4 != 0) {
    std::_Throw_C_error(iVar4);
  }
  local_4a0 = (undefined8 *)local_468;
  local_498 = local_488;
  local_450 = 0xf;
  local_458 = 0;
  local_468[0] = 0;
  FUN_180006470(local_468,param_6,0,0xffffffffffffffff);
  local_470 = 0xf;
  local_478 = 0;
  local_488[0] = 0;
  FUN_180006470(local_488,param_5,0,0xffffffffffffffff);
  local_3e8 = 0xf;
  local_3f0 = 0;
  local_400 = 0;
  FUN_180006470(&local_400,param_4,0,0xffffffffffffffff);
  local_4d8 = (undefined8 *)local_468;
  local_4e0 = 1;
  local_4e8 = local_488;
  iVar4 = FUN_180113340(param_1,param_2,param_3,&local_400);
  local_498 = (undefined1 *)CONCAT44(local_498._4_4_,iVar4);
  local_408 = 0xf;
  local_410 = 0;
  local_420 = 0;
  FUN_180006300(&local_420,&DAT_18021cf35,0);
  local_4a8 = 0;
  if (iVar4 != -0x1ffffff0) {
    if ((DAT_1802b22c0 & 1) == 0) {
      DAT_1802b22c0 = DAT_1802b22c0 | 1;
      FUN_18003fe10();
      atexit(thunk_FUN_180040190);
    }
    FUN_1800e5890();
  }
  uVar2 = local_4a8;
  local_3d8 = param_2;
  if (DAT_1802a66bc < 5) {
    memset(&local_3d4,0,0x20c);
    local_3d4 = local_4a4;
    local_250 = uVar2;
    local_24c = iVar4;
    sprintf_s(local_3d0,0x40,"%s");
    sprintf_s((char *)&local_390,0x40,"%s");
    sprintf_s(local_350,0x28,"%s");
  }
  else {
    memset(&local_3d4,0,0x374);
    local_3d4 = local_4a4;
    local_390 = uVar2;
    local_264 = iVar4;
    sprintf_s(local_3d0,0x40,"%s");
    sprintf_s(local_364,0x100,"%s");
    sprintf_s(local_38c,0x28,"%s");
  }
  if ((code *)PTR_FUN_1802a6258 != (code *)0x0) {
    (*(code *)PTR_FUN_1802a6258)(1,&local_3d8,DAT_1802b2180);
  }
  cVar3 = FUN_18001dbc0(2);
  if (cVar3 != '\0') {
    local_4b0 = (undefined8 *)FUN_18008f870(&local_400,iVar4);
    if (0xf < (ulonglong)local_4b0[3]) {
      local_4b0 = (undefined8 *)*local_4b0;
    }
    if ((ulonglong)param_6[3] < 0x10) {
      local_4a0 = param_6;
    }
    else {
      local_4a0 = (undefined8 *)*param_6;
    }
    puVar8 = param_5;
    if (0xf < (ulonglong)param_5[3]) {
      puVar8 = (undefined8 *)*param_5;
    }
    puVar7 = param_4;
    if (0xf < (ulonglong)param_4[3]) {
      puVar7 = (undefined8 *)*param_4;
    }
    uVar6 = FUN_18001db50();
    local_4b8 = local_4a0;
    local_4c0 = local_4a8;
    local_4d8 = (undefined8 *)CONCAT44(local_4d8._4_4_,local_4a4);
    local_4e0 = local_490;
    local_4e8 = (undefined1 *)CONCAT44(local_4e8._4_4_,0x8cd);
    local_4d0 = puVar7;
    local_4c8 = puVar8;
    FUN_180015b40(uVar6,2,
                  "[%s@%d] Event callback, adding module finished, procedureId=%d, moduleId=%d, moduleName=%s, displayName=%s, moduleType=%d, guid=%s, error code: %s"
                  ,"CTopoDataMgr::AsyncAddModule");
    if (0xf < local_3e8) {
      operator_delete((void *)CONCAT71(uStack_3ff,local_400));
    }
    iVar4 = (int)local_498;
  }
  if (0xf < local_408) {
    operator_delete((void *)CONCAT71(uStack_41f,local_420));
  }
  local_408 = 0xf;
  local_410 = 0;
  local_420 = 0;
  iVar5 = _Mtx_unlock(lVar1);
  if (iVar5 != 0) {
    std::_Throw_C_error(iVar5);
  }
  if (0xf < (ulonglong)param_4[3]) {
    operator_delete((void *)*param_4);
  }
  param_4[3] = 0xf;
  param_4[2] = 0;
  *(undefined1 *)param_4 = 0;
  if (0xf < (ulonglong)param_5[3]) {
    operator_delete((void *)*param_5);
  }
  param_5[3] = 0xf;
  param_5[2] = 0;
  *(undefined1 *)param_5 = 0;
  if (0xf < (ulonglong)param_6[3]) {
    operator_delete((void *)*param_6);
  }
  param_6[3] = 0xf;
  param_6[2] = 0;
  *(undefined1 *)param_6 = 0;
  return iVar4;
}

