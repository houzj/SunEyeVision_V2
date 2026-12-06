
void FUN_1801c5e10(longlong param_1,undefined8 param_2,undefined8 param_3,undefined8 param_4)

{
  undefined **local_20;
  code *local_18;
  undefined1 local_10;
  
  if (DAT_1802b15f0 != 2) {
    local_20 = google::protobuf::internal::FunctionClosure0::vftable;
    local_18 = FUN_18019ddf0;
    local_10 = 0;
    FUN_18016e380(&DAT_1802b15f0,&local_20,param_3,param_4,0xfffffffffffffffe);
    FUN_180193c30();
  }
  *(undefined4 *)(param_1 + 0x14) = 0;
  *(undefined8 *)(param_1 + 0x18) = DAT_1802b15e8;
  *(undefined4 *)(param_1 + 0x20) = 0;
  *(undefined4 *)(param_1 + 0x24) = 1;
  *(undefined4 *)(param_1 + 0x38) = 1;
  *(undefined8 *)(param_1 + 0x28) = DAT_1802b15e8;
  *(undefined8 *)(param_1 + 0x30) = DAT_1802b15e8;
  *(undefined8 *)(param_1 + 0x40) = DAT_1802b15e8;
  *(undefined4 *)(param_1 + 0x3c) = 0;
  *(undefined8 *)(param_1 + 0x48) = DAT_1802b15e8;
  *(undefined8 *)(param_1 + 0x50) = 0;
  *(undefined4 *)(param_1 + 0x10) = 0;
  return;
}

