
/* WARNING: Globals starting with '_' overlap smaller symbols at the same address */

void FUN_180001240(undefined8 param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined **local_20;
  code *local_18;
  undefined1 local_10;
  
  if (DAT_1802b15f0 != 2) {
    local_20 = google::protobuf::internal::FunctionClosure0::vftable;
    local_18 = FUN_18019ddf0;
    local_10 = 0;
    FUN_18016e380(&DAT_1802b15f0,&local_20,param_3,param_4,0xfffffffffffffffe);
    FUN_180193c30(&local_20);
  }
  _DAT_1802a6520 = 0;
  _DAT_1802a6528 = DAT_1802b15e8;
  _DAT_1802a6530 = DAT_1802b15e8;
  atexit((_func_5014 *)&LAB_1802037e0);
  return;
}

