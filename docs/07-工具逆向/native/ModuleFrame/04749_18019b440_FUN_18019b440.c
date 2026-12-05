
/* WARNING: Function: __security_check_cookie replaced with injection: security_check_cookie */

void FUN_18019b440(longlong param_1,longlong param_2,longlong param_3,int param_4,undefined4 param_5
                  )

{
  longlong lVar1;
  undefined8 uVar2;
  undefined8 uVar3;
  undefined1 auStack_a8 [32];
  undefined1 local_88 [4];
  undefined4 local_84;
  undefined8 local_80;
  undefined1 local_78 [56];
  ulonglong local_40;
  
  local_80 = 0xfffffffffffffffe;
  local_40 = DAT_1802a6230 ^ (ulonglong)auStack_a8;
  local_84 = 0;
  if (*(longlong *)(param_3 + 0x50) != *(longlong *)(param_1 + 8)) {
    FUN_18019a780(*(longlong *)(param_1 + 8),param_3,"SetRepeatedEnum",
                  "Field does not match message type.");
  }
  if (*(int *)(param_3 + 0x40) != 3) {
    FUN_18019a780(*(undefined8 *)(param_1 + 8),param_3,"SetRepeatedEnum",
                  "Field is singular; the method requires a repeated field.");
  }
  if (*(int *)(&DAT_18020a030 + (longlong)*(int *)(param_3 + 0x3c) * 4) != 8) {
    FUN_18019a870(*(undefined8 *)(param_1 + 8),param_3,"SetRepeatedEnum",8);
  }
  if (*(int *)(*(longlong *)(*(longlong *)(param_1 + 8) + 0x10) + 0x7c) != 3) {
    lVar1 = FUN_180183f40(*(undefined8 *)(param_3 + 0x70),param_5);
    if (lVar1 == 0) {
      local_88[0] = 0;
      uVar2 = FUN_180193b80(local_78,2,
                            "D:\\PB\\protobuf_3.0.0-beta-4\\src\\google\\protobuf\\generated_message_reflection.cc"
                            ,0x56e);
      uVar3 = *(undefined8 *)(param_3 + 8);
      uVar2 = FUN_180193d70(uVar2,"SetRepeatedEnumValue accepts only valid integer values: ");
      uVar2 = FUN_180193d70(uVar2,"value ");
      uVar2 = FUN_180193ce0(uVar2,param_5);
      uVar2 = FUN_180193d70(uVar2," unexpected for field ");
      uVar3 = FUN_180193cb0(uVar2,uVar3);
      FUN_180193ca0(local_88,uVar3);
      FUN_180193c40(local_78);
      param_5 = *(undefined4 *)(*(longlong *)(param_3 + 0x88) + 0x10);
    }
  }
  if (*(char *)(param_3 + 0x44) == '\0') {
    lVar1 = FUN_180194e30(param_1,param_2,param_3);
    *(undefined4 *)(*(longlong *)(lVar1 + 8) + 8 + (longlong)param_4 * 4) = param_5;
  }
  else {
    FUN_1801e22d0(*(int *)(param_1 + 0x34) + param_2,*(undefined4 *)(param_3 + 0x38),param_4,param_5
                 );
  }
  return;
}

