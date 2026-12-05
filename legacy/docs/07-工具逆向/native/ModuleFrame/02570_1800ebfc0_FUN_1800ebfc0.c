
void FUN_1800ebfc0(undefined8 param_1,void *param_2)

{
  FUN_18001ee90((longlong)param_2 + 0x28);
  operator_delete(*(void **)((longlong)param_2 + 0x28));
                    /* WARNING: Could not recover jumptable at 0x0001800ebfed. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete(param_2);
  return;
}

