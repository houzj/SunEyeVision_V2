
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180193e70(int *param_1)

{
  int iVar1;
  undefined8 uVar2;
  bool bVar3;
  undefined8 *puVar4;
  undefined1 auStack_a8 [32];
  undefined **local_88;
  code *local_80;
  undefined1 local_78;
  undefined8 local_70;
  undefined **local_68 [3];
  undefined8 local_50;
  int local_48;
  undefined1 local_40 [16];
  undefined8 local_30;
  undefined8 local_28;
  ulonglong local_18;
  
  local_70 = 0xfffffffffffffffe;
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  if (*param_1 != 3) {
    if (DAT_1802b15a8 != 2) {
      local_88 = google::protobuf::internal::FunctionClosure0::vftable;
      local_80 = FUN_180193fc0;
      local_78 = 0;
      FUN_18016e380(&DAT_1802b15a8,&local_88);
      local_88 = google::protobuf::Closure::vftable;
    }
    puVar4 = DAT_1802b15a0;
    EnterCriticalSection((LPCRITICAL_SECTION)*DAT_1802b15a0);
    bVar3 = 0 < DAT_1802b1598;
    LeaveCriticalSection((LPCRITICAL_SECTION)*puVar4);
    if (bVar3) goto LAB_180193f29;
  }
  (*(code *)PTR_FUN_1802a6000)(*param_1,*(undefined8 *)(param_1 + 2),param_1[4],param_1 + 6);
LAB_180193f29:
  if (*param_1 == 3) {
    iVar1 = param_1[4];
    uVar2 = *(undefined8 *)(param_1 + 2);
    std::exception::exception((exception *)local_68);
    local_68[0] = google::protobuf::FatalException::vftable;
    local_28 = 0xf;
    local_30 = 0;
    local_40[0] = 0;
    local_50 = uVar2;
    local_48 = iVar1;
    FUN_180006470(local_40,param_1 + 6,0,0xffffffffffffffff);
                    /* WARNING: Subroutine does not return */
    _CxxThrowException(local_68,(ThrowInfo *)&DAT_1802a0248);
  }
  return;
}

