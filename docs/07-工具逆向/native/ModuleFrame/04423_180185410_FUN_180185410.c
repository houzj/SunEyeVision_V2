
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_180185410(undefined8 param_1,undefined4 param_2)

{
  char cVar1;
  undefined8 uVar2;
  uint uVar3;
  undefined1 auStack_98 [32];
  undefined1 local_78 [4];
  uint local_74;
  undefined **local_70;
  code *local_68;
  undefined1 local_60;
  undefined8 local_58;
  undefined1 local_50 [56];
  ulonglong local_18;
  
  local_58 = 0xfffffffffffffffe;
  local_18 = DAT_1802a6230 ^ (ulonglong)auStack_98;
  local_74 = 0;
  if (DAT_1802b1568 != 2) {
    local_70 = google::protobuf::internal::FunctionClosure0::vftable;
    local_68 = FUN_180185390;
    local_60 = 0;
    FUN_18016e380(&DAT_1802b1568,&local_70);
    FUN_180193c30(&local_70);
  }
  cVar1 = FUN_1801b2220(DAT_1802b1558,param_1,param_2);
  uVar3 = local_74;
  if (cVar1 == '\0') {
    local_78[0] = 0;
    uVar2 = FUN_180193b80(local_50,3,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\descriptor.cc",
                          0x48c);
    local_74 = 1;
    uVar2 = FUN_180193d70(uVar2,
                          "CHECK failed: generated_database_->Add(encoded_file_descriptor, size): ")
    ;
    FUN_180193ca0(local_78,uVar2);
    uVar3 = 1;
  }
  if ((uVar3 & 1) != 0) {
    FUN_180193c40(local_50);
  }
  return;
}

