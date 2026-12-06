
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_18008f260(void)

{
  _Mtx_destroy(&DAT_1802b44f0);
  _Mtx_destroy(&DAT_1802b44e8);
  FUN_1800816d0(&DAT_1802b44a8);
  if (DAT_1802b4478 != (void *)0x0) {
    operator_delete(DAT_1802b4478);
    DAT_1802b4478 = (void *)0x0;
    _DAT_1802b4480 = 0;
    uRam00000001802b4488 = 0;
  }
  FUN_180091850(&DAT_1802b4468);
  operator_delete(DAT_1802b4468);
  if (DAT_1802b4438 != (void *)0x0) {
    operator_delete(DAT_1802b4438);
    DAT_1802b4438 = (void *)0x0;
    _DAT_1802b4440 = 0;
    uRam00000001802b4448 = 0;
  }
  FUN_180091740(&DAT_1802b4428);
  operator_delete(DAT_1802b4428);
  if (DAT_1802b43f8 != (void *)0x0) {
    operator_delete(DAT_1802b43f8);
    DAT_1802b43f8 = (void *)0x0;
    _DAT_1802b4400 = 0;
    uRam00000001802b4408 = 0;
  }
  FUN_1800917c0(&DAT_1802b43e8);
  operator_delete(DAT_1802b43e8);
  if (DAT_1802b43b8 != (void *)0x0) {
    operator_delete(DAT_1802b43b8);
    DAT_1802b43b8 = (void *)0x0;
    _DAT_1802b43c0 = 0;
    uRam00000001802b43c8 = 0;
  }
  FUN_180091740(&DAT_1802b43a8);
  operator_delete(DAT_1802b43a8);
  if (DAT_1802b4378 != (void *)0x0) {
    operator_delete(DAT_1802b4378);
    DAT_1802b4378 = (void *)0x0;
    _DAT_1802b4380 = 0;
    uRam00000001802b4388 = 0;
  }
  FUN_1800916b0(&DAT_1802b4368);
                    /* WARNING: Could not recover jumptable at 0x00018008f3be. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete(DAT_1802b4368);
  return;
}

