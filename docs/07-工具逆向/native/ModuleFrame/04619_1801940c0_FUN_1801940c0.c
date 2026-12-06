
void FUN_1801940c0(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined8 *puVar1;
  undefined8 local_res8;
  undefined8 *local_res10;
  undefined **local_20;
  code *local_18;
  undefined1 local_10;
  
  local_res8 = param_1;
  if (DAT_1802b15c0 != 2) {
    local_20 = google::protobuf::internal::FunctionClosure0::vftable;
    local_18 = FUN_180194020;
    local_10 = 0;
    FUN_18016e380(&DAT_1802b15c0,&local_20,param_3,param_4,0xfffffffffffffffe);
  }
  puVar1 = DAT_1802b15b8;
  local_res10 = DAT_1802b15b8;
  EnterCriticalSection((LPCRITICAL_SECTION)*DAT_1802b15b8);
  FUN_180194760(DAT_1802b15b0,&local_res8);
                    /* WARNING: Could not recover jumptable at 0x00018019413f. Too many branches */
                    /* WARNING: Treating indirect jump as call */
  LeaveCriticalSection((LPCRITICAL_SECTION)*puVar1);
  return;
}

