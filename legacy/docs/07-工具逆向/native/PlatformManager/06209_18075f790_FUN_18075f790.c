
void FUN_18075f790(void)

{
  undefined8 *puVar1;
  undefined1 auStackX_8 [32];
  
  FUN_1806a93a0();
  FUN_1806a9810(0x180976930,auStackX_8,*puRam0000000180976930,puRam0000000180976930);
  puVar1 = puRam0000000180976930;
  func_0x000180578340(auStackX_8);
  func_0x000180571040();
  func_0x000180578340(auStackX_8);
  func_0x000180571040();
  func_0x000180578340(auStackX_8);
  func_0x000180571040();
  func_0x000180578340(auStackX_8);
  __3_YAXPEAX_Z(puVar1);
                    /* WARNING: Could not recover jumptable at 0x00018075f80c. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  DeleteCriticalSection(0x180976908);
  return;
}

