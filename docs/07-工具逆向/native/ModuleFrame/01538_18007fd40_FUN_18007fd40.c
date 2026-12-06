
void FUN_18007fd40(void)

{
  FUN_1800816d0(&DAT_1802b42f0);
  FUN_1800816d0(&DAT_1802b42b0);
  FUN_180081ab0(&DAT_1802b4288);
  operator_delete(DAT_1802b4288);
  DAT_1802b4288 = (void *)0x0;
  FUN_180081950(&DAT_1802b4268);
  _Mtx_destroy(&DAT_1802b4260);
  _Mtx_destroy(&DAT_1802b4258);
  _Mtx_destroy(&DAT_1802b4250);
  _Mtx_destroy(&DAT_1802b4248);
                    /* WARNING: Could not recover jumptable at 0x00018007fdcb. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  _Mtx_destroy(&DAT_1802b4240);
  return;
}

