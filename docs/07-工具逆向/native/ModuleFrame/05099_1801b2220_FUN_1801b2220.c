
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

undefined1 FUN_1801b2220(longlong param_1,undefined8 param_2,undefined4 param_3)

{
  char cVar1;
  undefined1 uVar2;
  undefined8 uVar3;
  undefined1 auStack_188 [32];
  undefined1 local_168 [16];
  undefined8 local_158;
  undefined4 uStack_150;
  undefined8 local_148;
  undefined1 local_140 [56];
  undefined1 local_108 [224];
  ulonglong local_28;
  
  local_148 = 0xfffffffffffffffe;
  local_28 = DAT_1802a6230 ^ (ulonglong)auStack_188;
  FUN_1801b5240(local_108);
  cVar1 = FUN_1801a47e0(local_108,param_2,param_3);
  if (cVar1 == '\0') {
    local_168[0] = 0;
    uVar3 = FUN_180193b80(local_140,2,
                          "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\descriptor_database.cc"
                          ,0x13a);
    uVar3 = FUN_180193d70(uVar3,
                          "Invalid file descriptor data passed to EncodedDescriptorDatabase::Add()."
                         );
    FUN_180193ca0(local_168,uVar3);
    FUN_180193c40(local_140);
    uVar2 = 0;
  }
  else {
    local_158 = param_2;
    uStack_150 = param_3;
    uVar2 = FUN_1801b24c0(param_1 + 8,local_108,&local_158);
  }
  FUN_1801b5680(local_108);
  return uVar2;
}

