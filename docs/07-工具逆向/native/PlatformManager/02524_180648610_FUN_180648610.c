
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180648610(undefined8 param_1,undefined8 *param_2,longlong *param_3,longlong param_4)

{
  int iVar1;
  longlong lVar2;
  undefined1 auStack_68 [32];
  longlong lStack_48;
  int iStack_40;
  ulonglong uStack_38;
  
  uStack_38 = _DAT_1808559e0 ^ (ulonglong)auStack_68;
  if (*param_3 < 1) {
    lStack_48 = 0;
    iStack_40 = 0;
  }
  else {
    lVar2 = _Xtime_get_ticks();
    lVar2 = lVar2 * 100 + *param_3 * 1000000;
    lStack_48 = lVar2 / 1000000000;
    iStack_40 = (int)lVar2 + (int)lStack_48 * -1000000000;
  }
  do {
    if (*(longlong *)(param_4 + 0x28) != *(longlong *)(param_4 + 0x20)) break;
    iVar1 = _Mtx_current_owns(*param_2);
    if (iVar1 == 0) {
      __Throw_Cpp_error_std__YAXH_Z(4);
    }
    iVar1 = _Cnd_timedwait(param_1,*param_2,&lStack_48);
    if (iVar1 != 0) {
      if (iVar1 == 2) break;
      __Throw_C_error_std__YAXH_Z(iVar1);
    }
  } while (iVar1 != 2);
  FUN_180745b60(uStack_38 ^ (ulonglong)auStack_68);
  return;
}

