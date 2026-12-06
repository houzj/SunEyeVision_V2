
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined8 FUN_180184f70(longlong param_1,undefined8 param_2,undefined8 param_3)

{
  undefined8 uVar1;
  undefined1 auStack_98 [32];
  longlong local_78;
  undefined **local_70;
  code *local_68;
  undefined1 local_60;
  longlong *local_58;
  longlong local_50;
  undefined8 local_48;
  undefined8 local_40;
  void *local_38 [3];
  ulonglong local_20;
  ulonglong local_18;
  
  local_40 = 0xfffffffffffffffe;
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  local_50 = param_1;
  local_48 = param_3;
  if (*(longlong *)(param_1 + 0x180) != 2) {
    local_70 = google::protobuf::internal::
               FunctionClosure1<std::pair<google::protobuf::FileDescriptorTables_const*___ptr64,google::protobuf::SourceCodeInfo_const*___ptr64>*___ptr64>
               ::vftable;
    local_68 = FUN_18017a960;
    local_60 = 0;
    local_58 = &local_50;
    FUN_18016e380((longlong *)(param_1 + 0x180),&local_70);
    local_70 = google::protobuf::internal::
               FunctionClosure1<std::pair<google::protobuf::FileDescriptorTables_const*___ptr64,google::protobuf::SourceCodeInfo_const*___ptr64>*___ptr64>
               ::vftable;
    FUN_180193c30(&local_70);
  }
  uVar1 = FUN_180170460(local_38,param_2,&DAT_18022549c);
  FUN_1801920f0(param_1 + 0x188,&local_78,uVar1);
  if (local_78 == *(longlong *)(param_1 + 0x188)) {
    uVar1 = 0;
  }
  else {
    uVar1 = *(undefined8 *)(local_78 + 0x30);
  }
  if (0xf < local_20) {
    operator_delete(local_38[0]);
  }
  return uVar1;
}

