
void FUN_1800ec000(undefined8 param_1,void *param_2)

{
  undefined8 local_res8;
  
  local_res8 = param_1;
  FUN_180092660((longlong)param_2 + 0x28,&local_res8,**(undefined8 **)((longlong)param_2 + 0x28),
                *(undefined8 **)((longlong)param_2 + 0x28));
  operator_delete(*(void **)((longlong)param_2 + 0x28));
                    /* WARNING: Could not recover jumptable at 0x0001800ec041. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  operator_delete(param_2);
  return;
}

