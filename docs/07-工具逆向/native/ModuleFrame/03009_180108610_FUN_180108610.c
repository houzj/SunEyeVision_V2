
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180108610(undefined8 param_1)

{
  BOOL BVar1;
  undefined8 local_res8 [4];
  
  local_res8[0] = param_1;
  if (DAT_1802b29d8 != (HANDLE)0x0) {
    BVar1 = CloseHandle(DAT_1802b29d8);
    if (BVar1 == 0) {
      GetLastError();
    }
  }
  _Mtx_destroy(&DAT_1802b29d0);
  _Mtx_destroy(&DAT_1802b29c8);
  FUN_18006f0c0(&DAT_1802b29b8,local_res8,*DAT_1802b29b8,DAT_1802b29b8);
  operator_delete(DAT_1802b29b8);
  _Mtx_destroy(&DAT_1802b29b0);
  _Mtx_destroy(&DAT_1802b29a8);
  if (DAT_1802b2990 != (void *)0x0) {
    operator_delete(DAT_1802b2990);
    _DAT_1802b29a0 = 0;
    DAT_1802b2990 = (void *)0x0;
    DAT_1802b2998 = 0;
  }
  FUN_18006ef40(&DAT_1802b2980,local_res8,*DAT_1802b2980,DAT_1802b2980);
  operator_delete(DAT_1802b2980);
  FUN_18009e920(&DAT_1802b2970,local_res8,*DAT_1802b2970,DAT_1802b2970);
  operator_delete(DAT_1802b2970);
  FUN_18009e920(&DAT_1802b2960,local_res8,*DAT_1802b2960,DAT_1802b2960);
  operator_delete(DAT_1802b2960);
  FUN_18006ef40(&DAT_1802b2950,local_res8,*DAT_1802b2950,DAT_1802b2950);
  operator_delete(DAT_1802b2950);
  FUN_18006ef40(&DAT_1802b2940,local_res8,*DAT_1802b2940,DAT_1802b2940);
  operator_delete(DAT_1802b2940);
  FUN_18006ef40(&DAT_1802b2930,local_res8,*DAT_1802b2930,DAT_1802b2930);
  operator_delete(DAT_1802b2930);
  FUN_1800b34c0(&DAT_1802b2920,local_res8,*DAT_1802b2920,DAT_1802b2920);
  operator_delete(DAT_1802b2920);
  FUN_18006f0c0(&DAT_1802b2910,local_res8,*DAT_1802b2910,DAT_1802b2910);
  operator_delete(DAT_1802b2910);
  FUN_18006f0c0(&DAT_1802b2900,local_res8,*DAT_1802b2900,DAT_1802b2900);
  operator_delete(DAT_1802b2900);
  FUN_18009e920(&DAT_1802b28f0,local_res8,*DAT_1802b28f0,DAT_1802b28f0);
  operator_delete(DAT_1802b28f0);
  FUN_18009e920(&DAT_1802b28e0,local_res8,*DAT_1802b28e0,DAT_1802b28e0);
  operator_delete(DAT_1802b28e0);
  FUN_18006ef40(&DAT_1802b28d0,local_res8,*DAT_1802b28d0,DAT_1802b28d0);
  operator_delete(DAT_1802b28d0);
  FUN_18009e920(&DAT_1802b28c0,local_res8,*DAT_1802b28c0,DAT_1802b28c0);
  operator_delete(DAT_1802b28c0);
  FUN_18009e920(&DAT_1802b28b0,local_res8,*DAT_1802b28b0,DAT_1802b28b0);
  operator_delete(DAT_1802b28b0);
  FUN_18009e920(&DAT_1802b28a0,local_res8,*DAT_1802b28a0,DAT_1802b28a0);
  operator_delete(DAT_1802b28a0);
  FUN_18006ef40(&DAT_1802b2890,local_res8,*DAT_1802b2890,DAT_1802b2890);
                    /* WARNING: Could not recover jumptable at 0x00018010896a. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete(DAT_1802b2890);
  return;
}

