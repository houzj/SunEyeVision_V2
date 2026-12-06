
void FUN_18019de30(undefined8 param_1,undefined4 param_2)

{
  undefined8 uVar1;
  undefined1 auStack_78 [32];
  undefined1 local_58 [4];
  undefined4 local_54;
  undefined8 local_50;
  undefined1 local_48 [56];
  ulonglong local_10;
  
  local_50 = 0xfffffffffffffffe;
  local_10 = DAT_1802a6230 ^ (ulonglong)auStack_78;
  local_54 = 0;
  local_58[0] = 0;
  uVar1 = FUN_180193b80(local_48,3,
                        "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\generated_message_util.cc"
                        ,0x4d);
  local_54 = 1;
  uVar1 = FUN_180193d70(uVar1,"CHECK failed: false: ");
  uVar1 = FUN_180193d70(uVar1,param_1);
  uVar1 = FUN_180193d70(uVar1,&DAT_180230714);
  uVar1 = FUN_180193ce0(uVar1,param_2);
  FUN_180193ca0(local_58,uVar1);
  FUN_180193c40(local_48);
                    /* WARNING: Subroutine does not return */
  exit(1);
}

