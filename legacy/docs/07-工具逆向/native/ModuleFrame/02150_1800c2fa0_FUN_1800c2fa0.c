
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_1800c2fa0(undefined8 param_1)

{
  BOOL BVar1;
  undefined8 local_res8 [4];
  
  local_res8[0] = param_1;
  if (DAT_1802b4060 != (HANDLE)0x0) {
    BVar1 = CloseHandle(DAT_1802b4060);
    if (BVar1 == 0) {
      GetLastError();
    }
  }
  FUN_1800c6380(&DAT_1802b4050,local_res8,*DAT_1802b4050,DAT_1802b4050);
  operator_delete(DAT_1802b4050);
  FUN_1800c6280(&DAT_1802b4040,local_res8,*DAT_1802b4040,DAT_1802b4040);
  operator_delete(DAT_1802b4040);
  FUN_1800c6180(&DAT_1802b4030,local_res8,*DAT_1802b4030,DAT_1802b4030);
  operator_delete(DAT_1802b4030);
  if (DAT_1802b4000 != (void *)0x0) {
    operator_delete(DAT_1802b4000);
    _DAT_1802b4010 = 0;
    DAT_1802b4000 = (void *)0x0;
    uRam00000001802b4008 = 0;
  }
  FUN_1800c5e00(&DAT_1802b3ff0);
  operator_delete(DAT_1802b3ff0);
  _Mtx_destroy(&DAT_1802b3fe8);
                    /* WARNING: Could not recover jumptable at 0x0001800c309f. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  _Mtx_destroy(&DAT_1802b3fe0);
  return;
}

