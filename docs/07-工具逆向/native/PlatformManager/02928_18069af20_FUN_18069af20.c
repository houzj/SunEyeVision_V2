
void FUN_18069af20(undefined8 *param_1)

{
  undefined1 auStackX_8 [8];
  
  *param_1 = &UNK_1807e9900;
  FUN_18059fb00(param_1 + 6,auStackX_8,*(undefined8 *)param_1[6],(undefined8 *)param_1[6]);
  __3_YAXPEAX_Z(param_1[6]);
                    /* WARNING: Could not recover jumptable at 0x00018069af67. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  DeleteCriticalSection(param_1 + 1);
  return;
}

