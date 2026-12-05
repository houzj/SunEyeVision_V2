
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

bool FUN_180152380(undefined8 param_1,undefined8 *param_2,longlong *param_3,longlong param_4)

{
  int iVar1;
  longlong lVar2;
  undefined1 auStack_68 [32];
  longlong local_48;
  int iStack_40;
  ulonglong local_38;
  
  local_38 = DAT_1802a6230 ^ (ulonglong)auStack_68;
  if (*param_3 < 1) {
    local_48 = 0;
    iStack_40 = 0;
  }
  else {
    lVar2 = _Xtime_get_ticks();
    lVar2 = lVar2 * 100 + *param_3 * 1000000;
    local_48 = lVar2 / 1000000000;
    iStack_40 = (int)lVar2 + (int)local_48 * -1000000000;
  }
  do {
    if (*(longlong *)(param_4 + 0x28) != *(longlong *)(param_4 + 0x20)) break;
    iVar1 = _Mtx_current_owns(*param_2);
    if (iVar1 == 0) {
      std::_Throw_Cpp_error(4);
    }
    iVar1 = _Cnd_timedwait(param_1,*param_2,&local_48);
    if (iVar1 != 0) {
      if (iVar1 == 2) break;
      std::_Throw_C_error(iVar1);
    }
  } while (iVar1 != 2);
  return *(longlong *)(param_4 + 0x28) != *(longlong *)(param_4 + 0x20);
}

