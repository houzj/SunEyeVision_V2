
void FUN_1806b4f00(undefined8 *param_1)

{
  undefined8 *apuStackX_8 [4];
  undefined8 uVar1;
  
  uVar1 = 0xfffffffffffffffe;
  *param_1 = &UNK_1807edd80;
  *(undefined1 *)(param_1 + 9) = 1;
  apuStackX_8[0] = param_1;
  FUN_1806b6c10();
  DeleteCriticalSection(param_1 + 4);
  FUN_1806b8b20(param_1 + 2,apuStackX_8,*(undefined8 *)param_1[2],(undefined8 *)param_1[2],uVar1);
                    /* WARNING: Could not recover jumptable at 0x0001806b4f56. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  __3_YAXPEAX_Z(param_1[2]);
  return;
}

