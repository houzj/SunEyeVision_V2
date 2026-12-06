
void FUN_180660e20(undefined8 param_1,longlong param_2)

{
  undefined8 uStackX_8;
  
  uStackX_8 = param_1;
  FUN_180596730(param_2 + 0x28,&uStackX_8,**(undefined8 **)(param_2 + 0x28),
                *(undefined8 **)(param_2 + 0x28));
  __3_YAXPEAX_Z(*(undefined8 *)(param_2 + 0x28));
                    /* WARNING: Could not recover jumptable at 0x000180660e61. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  __3_YAXPEAX_Z(param_2);
  return;
}

